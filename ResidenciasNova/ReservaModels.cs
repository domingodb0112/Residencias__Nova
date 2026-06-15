#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ResidenciasNova
{
    public enum AlojamientoTipo
    {
        Hotel,
        Departamento,
        Casa
    }

    public sealed class AlojamientoOption
    {
        public string Id { get; }
        public string Nombre { get; }
        public string Ubicacion { get; }
        public AlojamientoTipo Tipo { get; }
        public decimal PrecioNoche { get; }
        public int MaxPersonas { get; }
        public string Caracteristicas { get; }
        public string[] TiposHabitacion { get; }

        public string DisplayText => $"{Nombre} ({Tipo}) - {Ubicacion}";

        public AlojamientoOption(
            string id,
            string nombre,
            string ubicacion,
            AlojamientoTipo tipo,
            decimal precioNoche,
            int maxPersonas,
            string caracteristicas,
            string[] tiposHabitacion)
        {
            Id = id;
            Nombre = nombre;
            Ubicacion = ubicacion;
            Tipo = tipo;
            PrecioNoche = precioNoche;
            MaxPersonas = maxPersonas;
            Caracteristicas = caracteristicas;
            TiposHabitacion = tiposHabitacion ?? Array.Empty<string>();
        }

        public override string ToString() => DisplayText;
    }

    public sealed class ReservaDraft
    {
        public AlojamientoOption Alojamiento { get; set; } = null!;
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public int Noches { get; set; }
        public int Personas { get; set; }
        public string? TipoHabitacion { get; set; }
        public decimal Total => Noches * Alojamiento.PrecioNoche;
    }

    public static class ReservaIdGenerator
    {
        public static string NewId()
        {
            string fecha = DateTime.Now.ToString("yyyyMMdd");
            string rand = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
            return $"RN-{fecha}-{rand}";
        }
    }
}
