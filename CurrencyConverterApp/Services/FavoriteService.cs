using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CurrencyConverterApp.Interfaces;
using Newtonsoft.Json;

namespace CurrencyConverterApp.Services
{
    public class FavoriteService : IFavoriteService
    {
        private readonly string _storageFilePath;
        private Dictionary<string, List<string>> _userFavorites;

        public FavoriteService(string storageFilePath = null)
        {
            _storageFilePath = string.IsNullOrWhiteSpace(storageFilePath)
                ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "favorites.json")
                : storageFilePath;

            _userFavorites = LoadFavorites();
        }

        private string NormalizeUser(string username)
        {
            return string.IsNullOrWhiteSpace(username)
                ? "guest"
                : username.Trim().ToLowerInvariant();
        }

        private string NormalizeCurrency(string currencyCode)
        {
            return string.IsNullOrWhiteSpace(currencyCode)
                ? string.Empty
                : currencyCode.Trim().ToUpperInvariant();
        }

        private Dictionary<string, List<string>> LoadFavorites()
        {
            try
            {
                if (!File.Exists(_storageFilePath))
                    return new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

                string json = File.ReadAllText(_storageFilePath);
                var data = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(json);
                return data != null
                    ? new Dictionary<string, List<string>>(data, StringComparer.OrdinalIgnoreCase)
                    : new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            }
            catch
            {
                return new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            }
        }

        private void SaveFavorites()
        {
            try
            {
                string directory = Path.GetDirectoryName(_storageFilePath);
                if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                string json = JsonConvert.SerializeObject(_userFavorites, Formatting.Indented);
                File.WriteAllText(_storageFilePath, json);
            }
            catch
            {
               
            }
        }

        public IReadOnlyList<string> GetFavorites(string username)
        {
            string user = NormalizeUser(username);
            if (!_userFavorites.TryGetValue(user, out var list) || list == null)
                return new List<string>().AsReadOnly();

            return list
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Select(c => c.Trim().ToUpperInvariant())
                .Distinct()
                .ToList()
                .AsReadOnly();
        }

        public bool AddFavorite(string username, string currencyCode)
        {
            string user = NormalizeUser(username);
            string code = NormalizeCurrency(currencyCode);

            if (string.IsNullOrWhiteSpace(code))
                return false;

            if (!_userFavorites.TryGetValue(user, out var list) || list == null)
            {
                list = new List<string>();
                _userFavorites[user] = list;
            }

            if (list.Any(c => c.Equals(code, StringComparison.OrdinalIgnoreCase)))
                return false;

            list.Add(code);
            SaveFavorites();
            return true;
        }

        public bool RemoveFavorite(string username, string currencyCode)
        {
            string user = NormalizeUser(username);
            string code = NormalizeCurrency(currencyCode);

            if (string.IsNullOrWhiteSpace(code))
                return false;

            if (!_userFavorites.TryGetValue(user, out var list) || list == null)
                return false;

            int removed = list.RemoveAll(c => c.Equals(code, StringComparison.OrdinalIgnoreCase));
            if (removed > 0)
            {
                SaveFavorites();
                return true;
            }

            return false;
        }

        public bool IsFavorite(string username, string currencyCode)
        {
            string user = NormalizeUser(username);
            string code = NormalizeCurrency(currencyCode);

            if (string.IsNullOrWhiteSpace(code))
                return false;

            if (!_userFavorites.TryGetValue(user, out var list) || list == null)
                return false;

            return list.Any(c => c.Equals(code, StringComparison.OrdinalIgnoreCase));
        }
    }
}