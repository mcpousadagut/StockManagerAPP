using StockManagerAPP.Services;
using System.IdentityModel.Tokens.Jwt;
namespace StockManagerAPP.Pages;

public partial class UsuarioPage : ContentPage
{
    private readonly ApiService _apiService;
    public UsuarioPage()
    {
        InitializeComponent();

        //Conexión con API
        _apiService = new ApiService();
        CargarDatosUsuario();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarDatosUsuario(); // ? recarga datos tras modificar
    }
    private async void CargarDatosUsuario()
    {
        try
        {
            var token = await SecureStorage.GetAsync("jwt_token");
            var rol = Preferences.Get("rol", "");

            if (string.IsNullOrEmpty(token))
                return;

            // Obtener ID desde el token
            var idUsuario = ObtenerIdUsuarioDesdeToken(token);

            // Llamada a la API
            var usuario = await _apiService.ObtenerUsuarioAsync(idUsuario, token);

            // Mostrar datos en la UI
            lblNombre.Text = usuario.Nombre;
            lblApellido.Text = usuario.Apellido;
            lblRol.Text = rol;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
    private int ObtenerIdUsuarioDesdeToken(string token)
    {
        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(token);

        var idClaim = jwt.Claims.FirstOrDefault(c => c.Type == "idUsuario");

        return int.Parse(idClaim.Value);
    }

    private async void BtnModificarDatos_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ModificarUsuarioPage));
    }

    private async void BtnCambiarPassword_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(RestablecerContraseñaPage));
    }
}