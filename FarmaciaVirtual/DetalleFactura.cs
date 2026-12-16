using SQLite;

namespace FarmaciaVirtual
{
    [Table("DetalleFacturas")]
    public class DetalleFactura
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int FacturaId { get; set; }
        public int MedicinaId { get; set; }
        public string NombreMedicina { get; set; }
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }
        public decimal Subtotal { get; set; }
    }
}