using StockManagerAPP.Services;

namespace StockManagerAPP.Pages;

public partial class RegistroPage : ContentPage
{
    private readonly ApiService _apiService;
    public RegistroPage()
    {
        InitializeComponent();
        _apiService = new ApiService();
    }

    private async void BtnRegistro_Clicked(object sender, EventArgs e)
    {
        bool exito = await _apiService.InsertarUsuarioAsync(
            NombreEntry.Text,
            ApellidoEntry.Text,
            PasswordEntry.Text
        );

        if (exito)
        {
            await DisplayAlert("Registro", "Usuario registrado correctamente", "Aceptar");
            await Navigation.PopAsync();
        }
        else
        {
            await DisplayAlert("Error", "No se pudo registrar el usuario", "Aceptar");
        }
    }
}