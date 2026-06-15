namespace ResidenciasNova.Domain
{
    public class Usuario : Persona
    {
        public string NombreUsuario { get; set; } = string.Empty;
        public string ContrasenaHash { get; set; } = string.Empty;
        public Rol Rol { get; set; } = Rol.Arrendador;
    }

    public enum Rol
    {
        Arrendador = 1,
        Casero = 2,
        Limpieza = 3,
        AdminDios = 4
    }
}
