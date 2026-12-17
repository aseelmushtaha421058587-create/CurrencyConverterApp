using System.Collections.Generic;

namespace CurrencyConverterApp.Interfaces
{
    public interface IFavoriteService
    {
        IReadOnlyList<string> GetFavorites(string username);
        bool AddFavorite(string username, string currencyCode);
        bool RemoveFavorite(string username, string currencyCode);
        bool IsFavorite(string username, string currencyCode);
    }
}