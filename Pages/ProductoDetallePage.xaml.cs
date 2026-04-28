using StockManagerAPP.Services;

namespace StockManagerAPP.Pages;

[QueryProperty(nameof(IdProducto), "id")]
public partial class ProductoDetallePage : ContentPage
{
    private readonly ApiService _apiService;
    public int IdProducto { get; set; }
    public ProductoDetallePage()
    {
        InitializeComponent();
        _apiService = new ApiService();

    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var token = await SecureStorage.GetAsync("jwt_token");
        var p = await _apiService.ObtenerProductoAsync(IdProducto, token);

        lblNombre.Text = p.Nombre;
        lblDescripcion.Text = $"Descripción: {p.Descripcion}";
        lblCategoria.Text = $"Categoría: {p.NombreCategoria}";
        lblPrecio.Text = $"Precio: {p.Precio} €";
        lblStock.Text = $"Stock: {p.Stock}";
        lblActivo.Text = p.Activo ? "Estado: Activo" : "Estado: Desactivado";

    }
}