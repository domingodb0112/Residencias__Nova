using System;

namespace ResidenciasNova.Domain
{
    public class Inquilino : BaseEntity
    {
        public string Nombre { get; set; } = string.Empty;
        public string ApellidoPaterno { get; set; } = string.Empty;
        public string? ApellidoMaterno { get; set; }
        public string? Telefono { get; set; }
        public string? Email { get; set; }

        // <- ESTA ES LA PROPIEDAD QUE FALTABA
        public string NombreCompleto =>
            $"{Nombre} {ApellidoPaterno} {(ApellidoMaterno ?? string.Empty)}".Trim();
    }
}
