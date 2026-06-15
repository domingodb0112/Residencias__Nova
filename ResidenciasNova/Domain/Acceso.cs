using System;

namespace ResidenciasNova.Domain
{
    public class Acceso : BaseEntity
    {
        public DateTime FechaHora { get; set; }
        public int? HuellaIdSensor { get; set; }
        public string Resultado { get; set; } = string.Empty;   // "PERMITIDO" / "DENEGADO"
        public string? Motivo { get; set; }

        // Solo para mostrar en la interfaz (no se guarda en la tabla):
        public string? NombreHuesped { get; set; }
    }
}
