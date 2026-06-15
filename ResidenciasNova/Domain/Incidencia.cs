using System;

namespace ResidenciasNova.Domain
{
    public class Incidencia : BaseEntity
    {
        public int? IdHabitacion { get; set; }
        public int? IdUsuarioReporta { get; set; }  // normalmente limpieza o casero
        public DateTime Fecha { get; set; }
        public string Tipo { get; set; } = string.Empty; // Robo, Daño, Manchas, etc.
        public string Descripcion { get; set; } = string.Empty;
    }
}
