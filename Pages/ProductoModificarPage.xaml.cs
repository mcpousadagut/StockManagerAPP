using StockManagerAPP.Models;
using StockManagerAPP.Services;

namespace StockManagerAPP.Pages;

[QueryProperty(nameof(IdProducto), "id")]
public partial class ProductoModificarPage : ContentPage
{
    private readonly ApiService _apiService;
    public int IdProducto { get; set; }
    public ProductoModificarPage()
    {
        InitializeComponent();
        _apiService = new ApiService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var token = await SecureStorage.GetAsync("jwt_token");
        var producto = await _apiService.ObtenerProductoAsync(IdProducto, token);

        entryNombre.Text = producto.Nombre;
        entryDescripcion.Text = producto.Descripcion;
    }

    private async void BtnGuardar_Clicked(object sender, EventArgs e)
    {
        var token = await SecureStorage.GetAsync("jwt_token");

        var producto = new Producto
        {
            id_Producto = IdProducto,
            Nombre = entryNombre.Text,
            Descripcion = entryDescripcion.Text
        };

        bool ok = await _apiService.ActualizarProductoAsync(producto, token);

        if (ok)
        {
            await DisplayAlert("Éxito", "Producto modificado", "OK");
            await Shell.Current.GoToAsync("..");
        }
        else
        {
            await DisplayAlert("Error", "No se pudo modificar", "OK");
        }
    }
}