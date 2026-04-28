using StockManagerAPP.Models;
using StockManagerAPP.Services;

namespace StockManagerAPP.Pages;

public partial class AdminCategoriaPage : ContentPage
{
    private readonly ApiService _apiService;
    private List<Categoria> _categorias;
    public AdminCategoriaPage()
    {
        InitializeComponent();
        _apiService = new ApiService();
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarCategorias();
    }

    private async Task CargarCategorias()
    {
        var token = await SecureStorage.GetAsync("jwt_token");
        _categorias = await _apiService.ListarCategoriasAsync(token) ?? new List<Categoria>();
        cvCategorias.ItemsSource = _categorias;
    }

    private async void BtnInsertar_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AdminInsertarCategoriaPage));
    }

    private async void cvCategorias_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Categoria categoria)
            return;

        string accion = await DisplayActionSheet(
            $"Acciones para {categoria.Nombre}",
            "Cancelar",
            null,
            "Modificar",
            "Eliminar"
        );

        switch (accion)
        {
            case "Modificar":
                await Shell.Current.GoToAsync($"{nameof(AdminModificarCategoriaPage)}?id={categoria.id_Categoria}");
                break;

            case "Eliminar":
                await EliminarCategoria(categoria);
                break;
        }

        cvCategorias.SelectedItem = null;
    }

    private async Task EliminarCategoria(Categoria categoria)
    {
        // Bloqueo: no permitir borrar la categoría crítica
        if (categoria.id_Categoria == 4)
        {
            await DisplayAlert(
                "Acción no permitida",
                "La categoría 'Producto nuevo' es necesaria para el sistema y no puede eliminarse.",
                "Aceptar"
            );
            return;
        }

        bool confirmar = await DisplayAlert(
            "Confirmar",
            $"¿Eliminar la categoría {categoria.Nombre}?",
            "Sí",
            "No"
        );

        if (!confirmar) return;

        var token = await SecureStorage.GetAsync("jwt_token");

        bool ok = await _apiService.EliminarCategoriaAsync(categoria.id_Categoria, token);

        // Recargar lista
        await CargarCategorias();

        // Verificar si sigue existiendo
        bool sigueExistiendo = _categorias.Any(c => c.id_Categoria == categoria.id_Categoria);

        if (ok && !sigueExistiendo)
        {
            await DisplayAlert("Éxito", "Categoría eliminada", "OK");
        }
        else
        {
            await DisplayAlert(
                "Error",
                "No se pudo eliminar la categoría porque tiene productos asociados.",
                "Aceptar"
            );
        }
    }
}