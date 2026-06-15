using System;

namespace ResidenciasNova.Domain
{
    public class TareaLimpieza : BaseEntity
    {
        public int IdHabitacion { get; set; }
        public int IdUsuarioLimpieza { get; set; }
        public DateTime FechaProgramada { get; set; }
        public string Estado { get; set; } = "Pendiente"; // Pendiente / Hecha
        public string? Observaciones { get; set; }
    }
}
