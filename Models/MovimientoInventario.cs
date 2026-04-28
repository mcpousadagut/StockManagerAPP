namespace StockManagerAPP.Models
{
    public class MovimientoInventario
    {
        public int id_Movimiento { get; set; }
        public string Producto { get; set; }
        public string Usuario { get; set; }
        public int Cantidad { get; set; }
        public DateTime Fecha_Movimiento { get; set; }
        public string TipoMovimiento { get; set; }
    }
}
