using StockManagerAPP.Pages;

namespace StockManagerAPP
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Siempre LoginPage al iniciar con navigation para RestablecerPage y RegistroPage
            MainPage = new NavigationPage(new LoginPage())
            {
                BarBackgroundColor = Color.FromArgb("#2929EB"),
                BarTextColor = Colors.White
            };

        }
    }
}