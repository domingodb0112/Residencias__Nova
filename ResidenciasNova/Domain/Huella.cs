using ResidenciasNova.Domain;

namespace ResidenciasNova.Domain
{
    public class Huella : BaseEntity
    {
        public int InquilinoId { get; set; }       // FK a Inquilino.Id
        public int HuellaIdSensor { get; set; }    // ID que usa el AS608
    }
}
