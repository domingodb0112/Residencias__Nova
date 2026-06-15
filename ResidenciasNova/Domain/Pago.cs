using System;

namespace ResidenciasNova.Domain
{
    public class Pago : BaseEntity
    {
        public int IdInquilino { get; set; }
        public DateTime FechaPago { get; set; }
        public decimal Monto { get; set; }
        public string? Metodo { get; set; }  // Efectivo, Transferencia simulada, etc.
        public string? Referencia { get; set; }
    }
}
