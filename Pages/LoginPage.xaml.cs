using StockManagerAPP.Models;
using StockManagerAPP.Services;

namespace StockManagerAPP.Pages;

public partial class LoginPage : ContentPage
{
    private ApiService _apiService;

    public LoginPage()
    {
        InitializeComponent();
        _apiService = new ApiService();
        NavigationPage.SetHasNavigationBar(this, false);
    }

    private async void BtnLogin_Clicked(object sender, EventArgs e)
    {
        var loginRequest = new LoginRequest
        {
            Nombre = entryUsuario.Text,
            Contraseña = entryPassword.Text
        };

        try
        {
            var loginResponse = await _apiService.LoginAsync(loginRequest);

            if (loginResponse != null && !string.IsNullOrEmpty(loginResponse.token))
            {
                // Guardar token
                await SecureStorage.SetAsync("jwt_token", loginResponse.token);

                // Guardar rol y username
                Preferences.Set("rol", loginResponse.rol);
                Preferences.Set("username", loginResponse.username);

                // EXTRAER idUsuario DEL TOKEN
                var auth = new AuthService();
                int idUsuario = auth.ObtenerIdUsuarioDesdeToken(loginResponse.token);
                await SecureStorage.SetAsync("id_usuario", idUsuario.ToString());

                // Cambiar MainPage
                App.Current.MainPage = new AppShell();

                // Navegar según rol
                if (loginResponse.rol == "Administrador")
                    await Shell.Current.GoToAsync("//AdminHomePage");
                else
                    await Shell.Current.GoToAsync("//HomePage");
            }
            else
            {
                await DisplayAlert("Error", "Usuario o contraseña incorrectos", "Aceptar");
            }
        }
        catch (Exception ex)
        {
            if (ex.Message == "CONNECTION_ERROR")
            {
                await DisplayAlert("Error", "No se pudo conectar con el servidor. Revisa la IP.", "Aceptar");
            }
            else
            {
                await DisplayAlert("Error", "Ocurrió un error inesperado.", "Aceptar");
            }
        }
    }

    private async void BtnRegister_Clicked(object sender, EventArgs e)
    { await Navigation.PushAsync(new RegistroPage()); }

    private async void BtnForgotPassword_Clicked(object sender, EventArgs e)
    { await Navigation.PushAsync(new RestablecerContraseñaPage()); }

    private async void ConfigurarServidor_Clicked(object sender, EventArgs e)
    {
        string current = Preferences.Get("ApiBaseUrl", "");

        string result = await DisplayPromptAsync(
            "Configurar servidor",
            "Introduce la dirección del servidor API:",
            initialValue: current,
            placeholder: "http://IpServidorAPI:5000/"
        );

        if (!string.IsNullOrWhiteSpace(result))
        {
            Preferences.Set("ApiBaseUrl", result.Trim());
            _apiService = new ApiService();
            await DisplayAlert("Guardado", "Dirección del servidor actualizada.", "OK");
        }
    }
}