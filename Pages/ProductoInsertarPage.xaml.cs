using StockManagerAPP.Models;
using StockManagerAPP.Services;

namespace StockManagerAPP.Pages;

public partial class ProductoInsertarPage : ContentPage
{
    private readonly ApiService _apiService;
    public ProductoInsertarPage()
    {
        InitializeComponent();
        _apiService = new ApiService();

    }

    private async void BtnGuardar_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(entryNombre.Text) ||
            string.IsNullOrWhiteSpace(entryDescripcion.Text) ||
            string.IsNullOrWhiteSpace(entryPrecio.Text) ||
            string.IsNullOrWhiteSpace(entryStock.Text))
        {
            await DisplayAlert("Error", "Todos los campos son obligatorios", "OK");
            return;
        }

        var token = await SecureStorage.GetAsync("jwt_token");

        var producto = new Producto
        {
            Nombre = entryNombre.Text,
            Descripcion = entryDescripcion.Text,
            Precio = decimal.Parse(entryPrecio.Text),
            Stock = int.Parse(entryStock.Text)
        };

        bool ok = await _apiService.InsertarProductoAsync(producto, token);

        if (ok)
        {
            await DisplayAlert("Éxito", "Producto insertado correctamente", "OK");
            await Shell.Current.GoToAsync("..");
        }
        else
        {
            await DisplayAlert("Error", "No se pudo insertar el producto", "OK");
        }
    }
}