using StockManagerAPP.Models;
using StockManagerAPP.Services;

namespace StockManagerAPP.Pages;

public partial class RestablecerContraseñaPage : ContentPage
{
    private readonly ApiService _apiService;
    public RestablecerContraseñaPage()
    {
        InitializeComponent();
        _apiService = new ApiService();
    }

    private async void BtnResetPassword_Clicked(object sender, EventArgs e)
    {
        // Tomamos id_Usuario desde SecureStorage
        var request = new RestablecerContraseñaRequest
        {
            Nombre = NombreEntry.Text,
            Apellido = ApellidoEntry.Text,
            Contraseña = NuevaContraseñaEntry.Text
        };

        bool exito = await _apiService.RestablecerContraseñaAsync(request);

        if (exito)
            await DisplayAlert("Éxito", "Contraseña actualizada correctamente", "Aceptar");
        else
            await DisplayAlert("Error", "Usuario no encontrado", "Aceptar");
    }

}