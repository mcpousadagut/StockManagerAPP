using StockManagerAPP.Services;

namespace StockManagerAPP.Pages;

[QueryProperty(nameof(IdUsuario), "id")]
public partial class AdminModificarUsuarioPage : ContentPage
{
    private readonly ApiService _apiService;
    public int IdUsuario { get; set; }
    public AdminModificarUsuarioPage()
    {
        InitializeComponent();
        _apiService = new ApiService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarDatos();
    }

    private async Task CargarDatos()
    {
        var token = await SecureStorage.GetAsync("jwt_token");
        var usuario = await _apiService.ObtenerUsuarioAsync(IdUsuario, token);

        entryNombre.Text = usuario.Nombre;
        entryApellido.Text = usuario.Apellido;
    }

    private async void BtnGuardar_Clicked(object sender, EventArgs e)
    {
        var token = await SecureStorage.GetAsync("jwt_token");

        var modelo = new
        {
            id_Usuario = IdUsuario,
            Nombre = entryNombre.Text,
            Apellido = entryApellido.Text
        };

        bool ok = await _apiService.ActualizarUsuarioAsync(modelo, token);

        if (ok)
        {
            await DisplayAlert("Éxito", "Datos actualizados correctamente", "OK");
            await Shell.Current.GoToAsync("..");
        }
        else
        {
            await DisplayAlert("Error", "No se pudo actualizar el usuario", "OK");
        }
    }
}