#nullable enable
using System;
using Microsoft.Data.Sqlite;
using ResidenciasNova.Domain;

namespace ResidenciasNova.Data
{
    public class AccesoRepository
    {
        private readonly string _connectionString;

        public AccesoRepository(string? connectionString = null)
        {
            _connectionString = string.IsNullOrWhiteSpace(connectionString)
                ? ResidenciasNova.Database.ConnectionString
                : connectionString;
        }

        public void RegistrarAcceso(DateTime fechaHora, int huellaIdSensor, string resultado, string? motivo)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Acceso (FechaHora, HuellaIdSensor, Resultado, Motivo)
                VALUES (@fh, @hid, @res, @mot);";

            cmd.Parameters.AddWithValue("@fh", fechaHora.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.Parameters.AddWithValue("@hid", huellaIdSensor);
            cmd.Parameters.AddWithValue("@res", resultado);
            cmd.Parameters.AddWithValue("@mot", string.IsNullOrWhiteSpace(motivo) ? DBNull.Value : motivo);

            cmd.ExecuteNonQuery();
        }

        public Inquilino? GetInquilinoByHuellaId(int huellaIdSensor)
        {
            var huellaRepo = new HuellaRepository(_connectionString);
            return huellaRepo.ObtenerInquilinoPorHuella(huellaIdSensor);
        }
    }
}
