using StockManagerAPP.Models;
using StockManagerAPP.Services;

namespace StockManagerAPP.Pages;

public partial class HistorialInventarioPage : ContentPage
{
    private readonly ApiService _apiService;
    private List<MovimientoInventario> _movimientosOriginales;
    public HistorialInventarioPage()
    {
        InitializeComponent();
        _apiService = new ApiService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var token = await SecureStorage.GetAsync("jwt_token");

        // Cargar movimientos
        _movimientosOriginales = await _apiService.ListarMovimientosAsync(token);
        cvMovimientos.ItemsSource = _movimientosOriginales;

        // Cargar productos para el filtro
        var productos = await _apiService.ListarProductosActivosAsync(token);
        pickerProducto.ItemsSource = productos;
        pickerProducto.ItemDisplayBinding = new Binding("Nombre");
    }

    // ---------------- FILTRO POR PRODUCTO ----------------

    private void pickerProducto_SelectedIndexChanged(object sender, EventArgs e)
    {
        AplicarFiltros();
    }

    // ---------------- FILTRO POR TIPO ----------------

    private void BtnTodos_Clicked(object sender, EventArgs e)
    {
        SetTipoButtons("Todos");
        AplicarFiltros();
    }

    private void BtnEntradas_Clicked(object sender, EventArgs e)
    {
        SetTipoButtons("Entrada");
        AplicarFiltros();
    }

    private void BtnSalidas_Clicked(object sender, EventArgs e)
    {
        SetTipoButtons("Salida");
        AplicarFiltros();
    }

    private string _tipoSeleccionado = "Todos";

    private void SetTipoButtons(string tipo)
    {
        _tipoSeleccionado = tipo;

        btnTodos.BackgroundColor = tipo == "Todos" ? Color.FromArgb("#2929EB") : Colors.LightGray;
        btnTodos.TextColor = tipo == "Todos" ? Colors.White : Colors.Black;

        btnEntradas.BackgroundColor = tipo == "Entrada" ? Color.FromArgb("#2929EB") : Colors.LightGray;
        btnEntradas.TextColor = tipo == "Entrada" ? Colors.White : Colors.Black;

        btnSalidas.BackgroundColor = tipo == "Salida" ? Color.FromArgb("#2929EB") : Colors.LightGray;
        btnSalidas.TextColor = tipo == "Salida" ? Colors.White : Colors.Black;
    }

    // ---------------- APLICAR FILTROS ----------------

    private void AplicarFiltros()
    {
        IEnumerable<MovimientoInventario> filtrados = _movimientosOriginales;

        // Filtro por producto
        if (pickerProducto.SelectedItem is Producto producto)
        {
            filtrados = filtrados.Where(m => m.Producto == producto.Nombre);
        }

        // Filtro por tipo
        if (_tipoSeleccionado == "Entrada")
            filtrados = filtrados.Where(m => m.TipoMovimiento == "Entrada");

        if (_tipoSeleccionado == "Salida")
            filtrados = filtrados.Where(m => m.TipoMovimiento == "Salida");

        cvMovimientos.ItemsSource = filtrados.ToList();
    }
}