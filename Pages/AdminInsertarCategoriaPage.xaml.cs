using StockManagerAPP.Models;
using StockManagerAPP.Services;

namespace StockManagerAPP.Pages;

public partial class AdminInsertarCategoriaPage : ContentPage
{
    private readonly ApiService _apiService;
    public AdminInsertarCategoriaPage()
    {
        InitializeComponent();
        _apiService = new ApiService();
    }
    private async void BtnGuardar_Clicked(object sender, EventArgs e)
    {
        var token = await SecureStorage.GetAsync("jwt_token");

        var categoria = new Categoria
        {
            Nombre = entryNombre.Text,
            Descripcion = entryDescripcion.Text
        };

        bool ok = await _apiService.InsertarCategoriaAsync(categoria, token);

        if (ok)
        {
            await DisplayAlert("Éxito", "Categoría insertada", "OK");
            await Shell.Current.GoToAsync("..");
        }
        else
        {
            await DisplayAlert("Error", "No se pudo insertar", "OK");
        }
    }
}