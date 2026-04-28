using StockManagerAPP.Pages;

namespace StockManagerAPP
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            //Rutas navegación
            //Usuario
            Routing.RegisterRoute(nameof(ModificarUsuarioPage), typeof(ModificarUsuarioPage));
            Routing.RegisterRoute(nameof(RestablecerContraseñaPage), typeof(RestablecerContraseñaPage));
            Routing.RegisterRoute(nameof(AdminModificarUsuarioPage), typeof(AdminModificarUsuarioPage));
            Routing.RegisterRoute(nameof(AdminRestablecerContraseñaPage), typeof(AdminRestablecerContraseñaPage));

            // Categorías
            Routing.RegisterRoute(nameof(CategoriaPage), typeof(CategoriaPage));
            Routing.RegisterRoute(nameof(AdminCategoriaPage), typeof(AdminCategoriaPage));
            Routing.RegisterRoute(nameof(AdminInsertarCategoriaPage), typeof(AdminInsertarCategoriaPage));
            Routing.RegisterRoute(nameof(AdminModificarCategoriaPage), typeof(AdminModificarCategoriaPage));

            //Productos
            Routing.RegisterRoute(nameof(ProductoInsertarPage), typeof(ProductoInsertarPage));
            Routing.RegisterRoute(nameof(ProductoModificarPage), typeof(ProductoModificarPage));
            Routing.RegisterRoute(nameof(ProductoDetallePage), typeof(ProductoDetallePage));

            //Movimientos
            Routing.RegisterRoute(nameof(RegistrarMovimientoPage), typeof(RegistrarMovimientoPage));
            Routing.RegisterRoute(nameof(HistorialInventarioPage), typeof(HistorialInventarioPage));



            var rol = Preferences.Get("rol", string.Empty);

            bool esAdmin = rol == "Administrador";
            bool esUsuario = rol == "UsuarioAPP";

            // HOME
            flyoutHome.IsVisible = esUsuario;
            flyoutAdminHome.IsVisible = esAdmin;

            // Usuario
            flyoutUsuario.IsVisible = esUsuario;
            flyoutInventario.IsVisible = esUsuario;
            flyoutProducto.IsVisible = esUsuario;
            flyoutCategoria.IsVisible = esUsuario;

            // Admin
            flyoutAdminUsuario.IsVisible = esAdmin;
            flyoutAdminInventario.IsVisible = esAdmin;
            flyoutAdminProducto.IsVisible = esAdmin;
            flyoutAdminCategoria.IsVisible = esAdmin;
        }

        private async void BtnLogoutClicked(object sender, EventArgs e)
        {
            // Limpiar token y rol
            SecureStorage.Remove("jwt_token");
            Preferences.Remove("rol");
            Preferences.Remove("username");

            // Volver a login
            App.Current.MainPage = new NavigationPage(new LoginPage())
            {
                BarBackgroundColor = Color.FromArgb("#2929EB"),
                BarTextColor = Colors.White
            };
        }


    }
}
