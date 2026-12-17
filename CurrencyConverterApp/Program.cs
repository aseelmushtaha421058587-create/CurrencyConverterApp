using System;
using System.Windows.Forms;
using CurrencyConverterApp.Forms;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (var loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() != DialogResult.OK)
                    return;

                IRateRepository rateRepository = new JsonRateRepository();
                IConversionService conversionService = new ConversionService(rateRepository);
                IFavoriteService favoriteService = new FavoriteService();

                Application.Run(new MainForm(
                    loginForm.LoggedInUsername,
                    rateRepository,
                    conversionService,
                    favoriteService));
            }
        }
    }
}