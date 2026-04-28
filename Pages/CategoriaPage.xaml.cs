using StockManagerAPP.Services;

namespace StockManagerAPP.Pages;

public partial class CategoriaPage : ContentPage
{
    private readonly ApiService _apiService;
    public CategoriaPage()
    {
        InitializeComponent();
        //Conexión con API
        _apiService = new ApiService();
    }


    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var token = await SecureStorage.GetAsync("jwt_token");
        cvCategorias.ItemsSource = await _apiService.ListarCategoriasAsync(token);
    }
}