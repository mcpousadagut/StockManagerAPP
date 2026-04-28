using StockManagerAPP.Models;
using StockManagerAPP.Services;

namespace StockManagerAPP.Pages;

public partial class ProductoPage : ContentPage
{
    private readonly ApiService _apiService;
    public ProductoPage()
    {
        InitializeComponent();
        _apiService = new ApiService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarActivos();
    }

    private async Task CargarActivos()
    {
        var token = await SecureStorage.GetAsync("jwt_token");
        cvProductos.ItemsSource = await _apiService.ListarProductosActivosAsync(token);

        btnActivos.BackgroundColor = Color.FromArgb("#2929EB");
        btnActivos.TextColor = Colors.White;

        btnDesactivados.BackgroundColor = Colors.LightGray;
        btnDesactivados.TextColor = Colors.Black;
    }

    private async Task CargarDesactivados()
    {
        var token = await SecureStorage.GetAsync("jwt_token");
        cvProductos.ItemsSource = await _apiService.ListarProductosDesactivadosAsync(token);

        btnDesactivados.BackgroundColor = Color.FromArgb("#2929EB");
        btnDesactivados.TextColor = Colors.White;

        btnActivos.BackgroundColor = Colors.LightGray;
        btnActivos.TextColor = Colors.Black;
    }

    private async void BtnActivos_Clicked(object sender, EventArgs e)
    {
        await CargarActivos();
    }

    private async void BtnDesactivados_Clicked(object sender, EventArgs e)
    {
        await CargarDesactivados();
    }

    private async void BtnInsertar_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ProductoInsertarPage));
    }

    private async void cvProductos_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Producto producto)
            return;

        string accion = await DisplayActionSheet(
            $"Acciones para {producto.Nombre}",
            "Cancelar",
            null,
            "Modificar datos",
            "Ver detalles"
        );

        switch (accion)
        {
            case "Modificar datos":
                await Shell.Current.GoToAsync($"{nameof(ProductoModificarPage)}?id={producto.id_Producto}");
                break;

            case "Ver detalles":
                await Shell.Current.GoToAsync($"{nameof(ProductoDetallePage)}?id={producto.id_Producto}");
                break;
        }

        cvProductos.SelectedItem = null;
    }

}