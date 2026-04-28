namespace StockManagerAPP.Models
{
    public class InsertarMovimientoRequest
    {
        public int id_Producto { get; set; }
        public int id_Usuario { get; set; }
        public int Cantidad { get; set; }
        public int id_TipoMovimiento { get; set; }
    }
}
