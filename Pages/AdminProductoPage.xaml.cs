using StockManagerAPP.Models;
using StockManagerAPP.Services;

namespace StockManagerAPP.Pages;

public partial class AdminProductoPage : ContentPage
{
    private readonly ApiService _apiService;
    public AdminProductoPage()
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
            "Modificar precio",
            "Categorizar",
            producto.Activo ? "Desactivar" : "Activar",
            "Ver detalles"
        );

        var token = await SecureStorage.GetAsync("jwt_token");

        switch (accion)
        {
            case "Modificar datos":
                await Shell.Current.GoToAsync($"{nameof(ProductoModificarPage)}?id={producto.id_Producto}");
                break;

            case "Modificar precio":
                await ModificarPrecio(producto);
                break;

            case "Categorizar":
                await CategorizarProducto(producto);
                break;

            case "Desactivar":
                await _apiService.DesactivarProductoAsync(producto.id_Producto, token);
                await CargarActivos();
                break;

            case "Activar":
                await _apiService.ActivarProductoAsync(producto.id_Producto, token);
                await CargarDesactivados();
                break;

            case "Ver detalles":
                await Shell.Current.GoToAsync($"{nameof(ProductoDetallePage)}?id={producto.id_Producto}");
                break;
        }

        cvProductos.SelectedItem = null;
    }

    private async Task ModificarPrecio(Producto producto)
    {
        string input = await DisplayPromptAsync(
            "Modificar precio",
            $"Nuevo precio para {producto.Nombre}:",
            keyboard: Keyboard.Numeric
        );

        if (decimal.TryParse(input, out decimal nuevoPrecio))
        {
            var token = await SecureStorage.GetAsync("jwt_token");
            await _apiService.ModificarPrecioProductoAsync(producto.id_Producto, nuevoPrecio, token);
            await CargarActivos();
        }
    }

    private async Task CategorizarProducto(Producto producto)
    {
        var token = await SecureStorage.GetAsync("jwt_token");
        var categorias = await _apiService.ListarCategoriasAsync(token);

        string[] nombres = categorias.Select(c => c.Nombre).ToArray();

        string seleccion = await DisplayActionSheet(
            "Seleccionar categoría",
            "Cancelar",
            null,
            nombres
        );

        var categoria = categorias.FirstOrDefault(c => c.Nombre == seleccion);
        if (categoria == null) return;

        await _apiService.CategorizarProductoAsync(producto.id_Producto, categoria.id_Categoria, token);

        await CargarActivos();
    }
}