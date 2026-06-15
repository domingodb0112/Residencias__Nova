namespace ResidenciasNova.Domain
{
    /// <summary>
    /// Clase base con campos comunes para todas las entidades.
    /// </summary>
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public bool Activo { get; set; } = true;
    }
}
