using StockManagerAPP.Services;
using System.IdentityModel.Tokens.Jwt;

namespace StockManagerAPP.Pages;

public partial class ModificarUsuarioPage : ContentPage
{
    private readonly ApiService _apiService;
    public ModificarUsuarioPage()
    {
        InitializeComponent();
        _apiService = new ApiService();
        CargarDatosActuales();
    }
    private async void CargarDatosActuales()
    {
        var token = await SecureStorage.GetAsync("jwt_token");
        var idUsuario = ObtenerIdUsuarioDesdeToken(token);

        var usuario = await _apiService.ObtenerUsuarioAsync(idUsuario, token);

        entryNombre.Text = usuario.Nombre;
        entryApellido.Text = usuario.Apellido;
    }

    private async void BtnGuardar_Clicked(object sender, EventArgs e)
    {
        var token = await SecureStorage.GetAsync("jwt_token");
        var idUsuario = ObtenerIdUsuarioDesdeToken(token);

        var modelo = new
        {
            id_Usuario = idUsuario,
            Nombre = entryNombre.Text,
            Apellido = entryApellido.Text
        };

        var ok = await _apiService.ActualizarUsuarioAsync(modelo, token);

        if (ok)
        {
            await DisplayAlert("Éxito", "Datos actualizados correctamente", "OK");
            await Shell.Current.GoToAsync(".."); // volver a UsuarioPage
        }
        else
        {
            await DisplayAlert("Error", "No se pudieron actualizar los datos", "OK");
        }
    }

    private int ObtenerIdUsuarioDesdeToken(string token)
    {
        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(token);
        return int.Parse(jwt.Claims.First(c => c.Type == "idUsuario").Value);
    }
}