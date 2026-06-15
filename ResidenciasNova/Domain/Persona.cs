namespace ResidenciasNova.Domain
{
    /// <summary>
    /// Persona genérica (base para Inquilino y Usuario del sistema).
    /// </summary>
    public abstract class Persona : BaseEntity
    {
        public string Nombre { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
    }
}
