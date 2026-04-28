namespace StockManagerAPP.Pages;

public partial class InventarioPage : ContentPage
{
    public InventarioPage()
    {
        InitializeComponent();
    }
    private async void BtnRegistrar_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(RegistrarMovimientoPage));
    }

    private async void BtnHistorial_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(HistorialInventarioPage));
    }
}