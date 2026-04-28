using StockManagerAPP.Models;
using StockManagerAPP.Services;

namespace StockManagerAPP.Pages;

public partial class RegistrarMovimientoPage : ContentPage
{
    private readonly ApiService _apiService;
    public RegistrarMovimientoPage()
    {
        InitializeComponent();
        _apiService = new ApiService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var token = await SecureStorage.GetAsync("jwt_token");
        var productos = await _apiService.ListarProductosActivosAsync(token);

        pickerProducto.ItemsSource = productos;
        pickerProducto.ItemDisplayBinding = new Binding("Nombre");
    }

    private async void BtnRegistrar_Clicked(object sender, EventArgs e)
    {
        if (pickerProducto.SelectedItem is not Producto producto)
        {
            await DisplayAlert("Error", "Selecciona un producto", "OK");
            return;
        }

        if (pickerTipo.SelectedIndex == -1)
        {
            await DisplayAlert("Error", "Selecciona un tipo de movimiento", "OK");
            return;
        }

        if (!int.TryParse(entryCantidad.Text, out int cantidad) || cantidad <= 0)
        {
            await DisplayAlert("Error", "Cantidad inválida", "OK");
            return;
        }

        int tipo = pickerTipo.SelectedItem.ToString() == "Entrada" ? 1 : 2;

        var token = await SecureStorage.GetAsync("jwt_token");
        var idUsuario = int.Parse(await SecureStorage.GetAsync("id_usuario"));

        var req = new InsertarMovimientoRequest
        {
            id_Producto = producto.id_Producto,
            id_Usuario = idUsuario,
            Cantidad = cantidad,
            id_TipoMovimiento = tipo
        };

        bool ok = await _apiService.InsertarMovimientoAsync(req, token);

        if (ok)
        {
            await DisplayAlert("Éxito", "Movimiento registrado", "OK");
            await Shell.Current.GoToAsync("..");
        }
        else
        {
            await DisplayAlert("Error", "No se pudo registrar el movimiento", "OK");
        }
    }
}