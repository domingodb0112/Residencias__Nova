using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using ResidenciasNova.Domain;

namespace ResidenciasNova.Data
{
    public class InquilinoRepository
    {
        private readonly string _connectionString;

        public InquilinoRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Asegura que la tabla Inquilino exista en la base de datos.
        /// </summary>
        private void EnsureTable()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            string sql = @"
                CREATE TABLE IF NOT EXISTS Inquilino (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nombre TEXT NOT NULL,
                    ApellidoPaterno TEXT NOT NULL,
                    ApellidoMaterno TEXT,
                    Telefono TEXT,
                    Email TEXT
                );";

            using var cmd = connection.CreateCommand();
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
        }

        public int Agregar(Inquilino inq)
        {
            EnsureTable();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Inquilino
                    (Nombre, ApellidoPaterno, ApellidoMaterno, Telefono, Email)
                VALUES
                    (@nombre, @apPat, @apMat, @tel, @em);
                SELECT last_insert_rowid();
            ";

            cmd.Parameters.AddWithValue("@nombre", inq.Nombre);
            cmd.Parameters.AddWithValue("@apPat", inq.ApellidoPaterno);
            cmd.Parameters.AddWithValue("@apMat", (object?)inq.ApellidoMaterno ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@tel", (object?)inq.Telefono ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@em", (object?)inq.Email ?? DBNull.Value);

            long id = (long)cmd.ExecuteScalar();
            return (int)id;
        }

        public List<Inquilino> ObtenerTodos()
        {
            EnsureTable();

            var lista = new List<Inquilino>();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, Nombre, ApellidoPaterno, ApellidoMaterno, Telefono, Email
                FROM Inquilino
                ORDER BY Id DESC;
            ";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var inq = new Inquilino
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    ApellidoPaterno = reader.GetString(2),
                    ApellidoMaterno = reader.IsDBNull(3) ? null : reader.GetString(3),
                    Telefono = reader.IsDBNull(4) ? null : reader.GetString(4),
                    Email = reader.IsDBNull(5) ? null : reader.GetString(5)
                };

                lista.Add(inq);
            }

            return lista;
        }
    }
}
