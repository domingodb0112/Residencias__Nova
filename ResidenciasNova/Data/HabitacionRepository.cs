using System;
using Microsoft.Data.Sqlite;
using ResidenciasNova.Domain;

namespace ResidenciasNova.Data
{
    public class HabitacionRepository
    {
        private readonly string _connectionString;

        public HabitacionRepository(string? connectionString = null)
        {
            _connectionString = string.IsNullOrWhiteSpace(connectionString)
                ? ResidenciasNova.Database.ConnectionString
                : connectionString!;
        }

        public void EnsureTable()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Habitacion (
                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    Numero      TEXT NOT NULL UNIQUE,
                    Descripcion TEXT,
                    CostoNoche  REAL NOT NULL DEFAULT 0,
                    Estado      TEXT NOT NULL DEFAULT 'Libre' -- Libre, Ocupada, Mantenimiento
                );";
            cmd.ExecuteNonQuery();
        }

        public Habitacion? ObtenerPrimeraLibre()
        {
            EnsureTable();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, Numero, Descripcion, CostoNoche, Estado
                FROM Habitacion
                WHERE Estado = 'Libre'
                ORDER BY Numero ASC
                LIMIT 1;";
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var hab = new Habitacion
                {
                    Id = reader.GetInt32(0),
                    Numero = reader.GetString(1),
                    Descripcion = reader.IsDBNull(2) ? null : reader.GetString(2),
                    // Sqlite REAL -> double, convertimos a decimal
                    CostoNoche = reader.IsDBNull(3) ? 0m : Convert.ToDecimal(reader.GetDouble(3)),
                    Estado = reader.GetString(4)
                };
                return hab;
            }
            return null;
        }

        public void MarcarOcupadaPorNumero(string numero)
        {
            EnsureTable();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"UPDATE Habitacion SET Estado = 'Ocupada' WHERE Numero = @num;";
            cmd.Parameters.AddWithValue("@num", numero);
            cmd.ExecuteNonQuery();
        }

        public int? ObtenerIdPorNumero(string numero)
        {
            EnsureTable();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"SELECT Id FROM Habitacion WHERE Numero = @num LIMIT 1;";
            cmd.Parameters.AddWithValue("@num", numero);
            var scalar = cmd.ExecuteScalar();
            if (scalar != null && scalar != DBNull.Value)
                return Convert.ToInt32((long)scalar);
            return null;
        }
    }
}