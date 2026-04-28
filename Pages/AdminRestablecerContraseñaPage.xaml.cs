using StockManagerAPP.Models;
using StockManagerAPP.Services;

namespace StockManagerAPP.Pages;

[QueryProperty(nameof(IdUsuario), "id")]
public partial class AdminRestablecerContraseñaPage : ContentPage
{
    private readonly ApiService _apiService;
    public int IdUsuario { get; set; }
    public AdminRestablecerContraseñaPage()
    {
        InitializeComponent();
        _apiService = new ApiService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var token = await SecureStorage.GetAsync("jwt_token");
        var usuario = await _apiService.ObtenerUsuarioAsync(IdUsuario, token);

        entryNombre.Text = usuario.Nombre;
        entryApellido.Text = usuario.Apellido;
    }
    private async void BtnRestablecer_Clicked(object sender, EventArgs e)
    {
        if (entryNueva.Text != entryConfirmar.Text)
        {
            await DisplayAlert("Error", "Las contraseñas no coinciden", "OK");
            return;
        }

        var request = new RestablecerContraseñaRequest
        {
            Nombre = entryNombre.Text,
            Apellido = entryApellido.Text,
            Contraseña = entryNueva.Text
        };

        bool ok = await _apiService.RestablecerContraseñaAsync(request);

        if (ok)
        {
            await DisplayAlert("Éxito", "Contraseña restablecida correctamente", "OK");
            await Shell.Current.GoToAsync("..");
        }
        else
        {
            await DisplayAlert("Error", "No se pudo restablecer la contraseña", "OK");
        }
    }
}