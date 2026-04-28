using StockManagerAPP.Models;
using StockManagerAPP.Services;
namespace StockManagerAPP.Pages;

[QueryProperty(nameof(IdCategoria), "id")]
public partial class AdminModificarCategoriaPage : ContentPage
{
    private readonly ApiService _apiService;
    public int IdCategoria { get; set; }
    public AdminModificarCategoriaPage()
    {
        InitializeComponent();
        _apiService = new ApiService();
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var token = await SecureStorage.GetAsync("jwt_token");
        var categoria = await _apiService.ObtenerCategoriaAsync(IdCategoria, token);

        entryNombre.Text = categoria.Nombre;
        entryDescripcion.Text = categoria.Descripcion;
    }

    private async void BtnGuardar_Clicked(object sender, EventArgs e)
    {
        var token = await SecureStorage.GetAsync("jwt_token");

        var categoria = new Categoria
        {
            id_Categoria = IdCategoria,
            Nombre = entryNombre.Text,
            Descripcion = entryDescripcion.Text
        };

        bool ok = await _apiService.ModificarCategoriaAsync(categoria, token);

        if (ok)
        {
            await DisplayAlert("Éxito", "Categoría modificada", "OK");
            await Shell.Current.GoToAsync("..");
        }
        else
        {
            await DisplayAlert("Error", "No se pudo modificar", "OK");
        }
    }
}