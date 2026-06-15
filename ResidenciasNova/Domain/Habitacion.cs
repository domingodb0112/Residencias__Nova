namespace ResidenciasNova.Domain
{
    public class Habitacion : BaseEntity
    {
        public string Numero { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public decimal CostoNoche { get; set; }
        public string Estado { get; set; } = "Libre"; // Libre, Ocupada, Mantenimiento
    }
}
