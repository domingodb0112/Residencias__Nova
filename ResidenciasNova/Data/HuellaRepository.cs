using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using ResidenciasNova.Domain;

namespace ResidenciasNova.Data
{
    public class HuellaRepository
    {
        private readonly string _connectionString;

        public HuellaRepository(string connectionString)
        {
            // Forzar el uso centralizado de la cadena del sistema
            _connectionString = Database.ConnectionString;
        }

        /// <summary>
        /// Asegura que exista la tabla Huella en la BD.
        /// </summary>
        private void EnsureTable()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            string sql = @"
                CREATE TABLE IF NOT EXISTS Huella (
                    Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                    InquilinoId     INTEGER NOT NULL,
                    HuellaIdSensor  INTEGER NOT NULL,
                    FOREIGN KEY (InquilinoId) REFERENCES Inquilino(Id)
                );";

            using var cmd = connection.CreateCommand();
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Inserta una huella nueva (simple helper por si lo usas en otros lados).
        /// </summary>
        public int Agregar(Huella huella)
        {
            EnsureTable();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Huella (InquilinoId, HuellaIdSensor)
                VALUES (@inquilinoId, @huellaId);
                SELECT last_insert_rowid();
            ";

            cmd.Parameters.AddWithValue("@inquilinoId", huella.InquilinoId);
            cmd.Parameters.AddWithValue("@huellaId", huella.HuellaIdSensor);

            var result = cmd.ExecuteScalar();
            long id = (result != null && result != DBNull.Value) ? Convert.ToInt64(result) : 0;
            return (int)id;
        }

        /// <summary>
        /// Devuelve la lista de inquilinos que NO tienen huella asociada.
        /// (Usado por FormHuella para llenar el grid).
        /// </summary>
        public List<Inquilino> ObtenerInquilinoSinHuella()
        {
            EnsureTable();

            var lista = new List<Inquilino>();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            string sql = @"
                SELECT  i.Id,
                        i.Nombre,
                        i.ApellidoPaterno,
                        i.ApellidoMaterno,
                        i.Telefono,
                        i.Email
                FROM Inquilino i
                LEFT JOIN Huella h ON h.InquilinoId = i.Id
                WHERE h.Id IS NULL
                ORDER BY i.Nombre;
            ";

            using var cmd = connection.CreateCommand();
            cmd.CommandText = sql;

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

        /// <summary>
        /// Asocia un ID de huella del sensor a un inquilino.
        /// Si ese inquilino ya tenía huella, o ese ID de sensor ya estaba ocupado,
        /// se reemplaza para mantener la relación 1 a 1.
        /// </summary>
        public void AsociarHuellaAInquilino(int inquilinoId, int huellaIdSensor)
        {
            EnsureTable();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var tx = connection.BeginTransaction();

            // Borramos cualquier registro anterior con ese inquilino o ese ID de huella
            using (var cmdDel = connection.CreateCommand())
            {
                cmdDel.Transaction = tx;
                cmdDel.CommandText = @"
                    DELETE FROM Huella
                    WHERE InquilinoId = @inq
                       OR HuellaIdSensor = @huella;
                ";
                cmdDel.Parameters.AddWithValue("@inq", inquilinoId);
                cmdDel.Parameters.AddWithValue("@huella", huellaIdSensor);
                cmdDel.ExecuteNonQuery();
            }

            // Insertamos la nueva asociación
            using (var cmdIns = connection.CreateCommand())
            {
                cmdIns.Transaction = tx;
                cmdIns.CommandText = @"
                    INSERT INTO Huella (InquilinoId, HuellaIdSensor)
                    VALUES (@inq2, @huella2);
                ";
                cmdIns.Parameters.AddWithValue("@inq2", inquilinoId);
                cmdIns.Parameters.AddWithValue("@huella2", huellaIdSensor);
                cmdIns.ExecuteNonQuery();
            }

            tx.Commit();
        }

        /// <summary>
        /// Dado un ID de huella del sensor, devuelve el inquilino asociado.
        /// Si no existe, devuelve null.
        /// (Usado por FormLectorAcceso cuando llega FINGER:ID por el puerto serie).
        /// </summary>
        public Inquilino? ObtenerInquilinoPorHuella(int huellaIdSensor)
        {
            EnsureTable();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT  i.Id,
                        i.Nombre,
                        i.ApellidoPaterno,
                        i.ApellidoMaterno,
                        i.Telefono,
                        i.Email
                FROM Inquilino i
                INNER JOIN Huella h ON h.InquilinoId = i.Id
                WHERE h.HuellaIdSensor = @huella
                LIMIT 1;
            ";

            cmd.Parameters.AddWithValue("@huella", huellaIdSensor);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                return null;

            return new Inquilino
            {
                Id = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                ApellidoPaterno = reader.GetString(2),
                ApellidoMaterno = reader.IsDBNull(3) ? null : reader.GetString(3),
                Telefono = reader.IsDBNull(4) ? null : reader.GetString(4),
                Email = reader.IsDBNull(5) ? null : reader.GetString(5)
            };
        }
        public int ObtenerOCrearInquilino(string nombreCompleto)
        {
            EnsureTable();

            // Lógica simple de flitrado de nombre
            // Asumimos que viene "Nombre Apellido" o "Nombre"
            string nombre = nombreCompleto;
            string apellido = ".";

            var partes = nombreCompleto.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (partes.Length > 1)
            {
                nombre = partes[0];
                apellido = string.Join(" ", partes[1..]);
            }
            else if (partes.Length == 1)
            {
                nombre = partes[0];
            }

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            // 1. Buscar si existe
            using (var cmdSearch = connection.CreateCommand())
            {
                cmdSearch.CommandText = @"
                    SELECT Id FROM Inquilino 
                    WHERE Nombre = @n AND ApellidoPaterno = @p 
                    LIMIT 1;
                ";
                cmdSearch.Parameters.AddWithValue("@n", nombre);
                cmdSearch.Parameters.AddWithValue("@p", apellido);

                var result = cmdSearch.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    return Convert.ToInt32(result);
                }
            }

            // 2. Si no existe, crear
            using (var cmdInsert = connection.CreateCommand())
            {
                cmdInsert.CommandText = @"
                    INSERT INTO Inquilino (Nombre, ApellidoPaterno)
                    VALUES (@n, @p);
                    SELECT last_insert_rowid();
                ";
                cmdInsert.Parameters.AddWithValue("@n", nombre);
                cmdInsert.Parameters.AddWithValue("@p", apellido);

                var resultInsert = cmdInsert.ExecuteScalar();
                long newId = (resultInsert != null && resultInsert != DBNull.Value) ? Convert.ToInt64(resultInsert) : 0;
                return (int)newId;
            }
        }
    }
}
