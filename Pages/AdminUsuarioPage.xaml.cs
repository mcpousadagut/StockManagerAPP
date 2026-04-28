using StockManagerAPP.Models;
using StockManagerAPP.Services;

namespace StockManagerAPP.Pages;

public partial class AdminUsuarioPage : ContentPage
{
    private readonly ApiService _apiService;
    private List<Usuario> _usuarios;
    public AdminUsuarioPage()
    {
        InitializeComponent();
        _apiService = new ApiService();
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarUsuarios();
    }

    private async Task CargarUsuarios()
    {
        var token = await SecureStorage.GetAsync("jwt_token");
        _usuarios = await _apiService.ListarUsuariosAsync(token) ?? new List<Usuario>();
        cvUsuarios.ItemsSource = _usuarios;
    }

    private async void cvUsuarios_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Usuario usuario)
        {
            string accion = await DisplayActionSheet(
                $"Acciones para {usuario.Nombre}",
                "Cancelar",
                null,
                "Modificar datos",
                "Cambiar rol",
                "Restablecer contraseña",
                "Eliminar usuario"
            );

            switch (accion)
            {
                case "Modificar datos":
                    await Shell.Current.GoToAsync($"{nameof(AdminModificarUsuarioPage)}?id={usuario.id_Usuario}");
                    break;

                case "Cambiar rol":
                    await CambiarRol(usuario);
                    break;

                case "Restablecer contraseña":
                    await Shell.Current.GoToAsync($"{nameof(AdminRestablecerContraseñaPage)}?id={usuario.id_Usuario}");
                    break;

                case "Eliminar usuario":
                    await EliminarUsuario(usuario);
                    break;
            }

            cvUsuarios.SelectedItem = null;
        }
    }

    private async Task CambiarRol(Usuario usuario)
    {
        // Bloqueo: no permitir borrar al admin original
        if (usuario.id_Usuario == 1)
        {
            await DisplayAlert("Acción no permitida",
                "No se permite modificar administrador original.",
                "Aceptar");
            return;
        }

        var token = await SecureStorage.GetAsync("jwt_token");

        int nuevoRol = usuario.id_Rol == 1 ? 2 : 1;

        var modelo = new
        {
            id_Usuario = usuario.id_Usuario,
            id_Rol = nuevoRol
        };

        bool ok = await _apiService.CambiarRolAsync(modelo, token);

        if (ok)
        {
            await DisplayAlert("Éxito", "Rol actualizado", "OK");
            CargarUsuarios();
        }
    }

    private async Task EliminarUsuario(Usuario usuario)
    {
        // Bloqueo: no permitir borrar al admin original
        if (usuario.id_Usuario == 1)
        {
            await DisplayAlert("Acción no permitida",
                "El usuario administrador original no puede eliminarse.",
                "Aceptar");
            return;
        }

        bool confirmar = await DisplayAlert(
            "Confirmar",
            $"¿Eliminar a {usuario.Nombre}?",
            "Sí",
            "No"
        );

        if (!confirmar) return;

        var token = await SecureStorage.GetAsync("jwt_token");

        bool ok = await _apiService.EliminarUsuarioAsync(usuario.id_Usuario, token);

        // Recargar lista
        await CargarUsuarios();

        // Verificar si sigue existiendo
        bool sigueExistiendo = _usuarios.Any(u => u.id_Usuario == usuario.id_Usuario);

        if (ok && !sigueExistiendo)
        {
            await DisplayAlert("Éxito", "Usuario eliminado", "OK");
        }
        else
        {
            await DisplayAlert("Error",
                "No se pudo eliminar el usuario porque tiene datos asociados (movimientos, productos, etc.).",
                "Aceptar");
        }
    }
}