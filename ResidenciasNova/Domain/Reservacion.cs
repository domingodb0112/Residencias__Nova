using System;

namespace ResidenciasNova.Domain
{
    public class Reservacion : BaseEntity
    {
        public int IdInquilino { get; set; }
        public int IdHabitacion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }

        /// <summary>
        /// Clave enviada al cliente para que pueda registrar su huella.
        /// </summary>
        public string CodigoAcceso { get; set; } = string.Empty;

        public string Estado { get; set; } = "Pendiente";
        // Pendiente, Activa, Finalizada, Cancelada
    }
}
