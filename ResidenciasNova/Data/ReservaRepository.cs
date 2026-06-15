using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace ResidenciasNova.Data
{
    public class ReservaRepository
    {
        private readonly string _connectionString;

        public ReservaRepository(string? connectionString = null)
        {
            _connectionString = connectionString ?? ResidenciasNova.Database.ConnectionString;
        }

        public void EnsureTable()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Reservacion (
                    Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                    InquilinoId     INTEGER NOT NULL,
                    HabitacionId    INTEGER NOT NULL,
                    FechaInicio     TEXT NOT NULL,
                    FechaFin        TEXT NOT NULL,
                    Estado          TEXT NOT NULL DEFAULT 'Activa',
                    CodigoAcceso    TEXT,
                    FOREIGN KEY (InquilinoId)  REFERENCES Inquilino(Id),
                    FOREIGN KEY (HabitacionId) REFERENCES Habitacion(Id)
                );
            ";
            cmd.ExecuteNonQuery();
        }

        public record AgregarResult(int IdReserva, string CodigoAcceso);

        // Firma esperada por FormReservaUsuario: (draft, inquilinoId, habitacionId)
        public AgregarResult Agregar(ReservaDraft draft, int inquilinoId, int habitacionId)
        {
            EnsureTable();

            string codigo = $"RN-{DateTime.Now:yyyyMMdd}-{Random.Shared.Next(10000, 99999)}";

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Reservacion (InquilinoId, HabitacionId, FechaInicio, FechaFin, Estado, CodigoAcceso)
                VALUES (@inq, @hab, @ini, @fin, @estado, @cod);
                SELECT last_insert_rowid();
            ";

            // Enviar NULL cuando no hay IDs reales
            cmd.Parameters.AddWithValue("@inq", inquilinoId > 0 ? inquilinoId : (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@hab", habitacionId > 0 ? habitacionId : (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@ini", draft.FechaInicio.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@fin", draft.FechaFin.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@estado", "Activa");
            cmd.Parameters.AddWithValue("@cod", codigo);

            var scalar = cmd.ExecuteScalar();
            int id = (scalar != null && scalar != DBNull.Value) ? Convert.ToInt32((long)scalar) : 0;

            return new AgregarResult(id, codigo);
        }

        // Mantén la versión sin IDs por si la usas en otros flujos; delega en la nueva firma con IDs=0.
        public AgregarResult Agregar(ReservaDraft draft)
        {
            return Agregar(draft, 0, 0);
        }

        public List<ResidenciasNova.FormCasero.InquilinoRow> ObtenerTodas()
        {
            EnsureTable();

            var lista = new List<ResidenciasNova.FormCasero.InquilinoRow>();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT  r.Id,
                        COALESCE(i.Nombre || ' ' || i.ApellidoPaterno, 'Cliente') AS Cliente,
                        h.Numero AS Habitacion,
                        r.FechaInicio,
                        r.FechaFin,
                        r.Estado,
                        r.CodigoAcceso
                FROM Reservacion r
                LEFT JOIN Inquilino i   ON i.Id = r.InquilinoId
                LEFT JOIN Habitacion h  ON h.Id = r.HabitacionId
                ORDER BY r.Id DESC;
            ";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var row = new ResidenciasNova.FormCasero.InquilinoRow
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.IsDBNull(1) ? "" : reader.GetString(1),
                    Habitacion = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    Inicio = DateTime.Parse(reader.GetString(3)),
                    Fin = DateTime.Parse(reader.GetString(4)),
                    Estatus = reader.IsDBNull(5) ? "Desconocido" : reader.GetString(5),
                    Codigo = reader.IsDBNull(6) ? "" : reader.GetString(6)
                };
                lista.Add(row);
            }

            return lista;
        }

        public ResidenciasNova.FormCasero.InquilinoRow? ObtenerPorCodigo(string codigo)
        {
            EnsureTable();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT  r.Id,
                        COALESCE(i.Nombre || ' ' || i.ApellidoPaterno, 'Cliente') AS Cliente,
                        h.Numero AS Habitacion,
                        r.FechaInicio,
                        r.FechaFin,
                        r.Estado,
                        r.CodigoAcceso
                FROM Reservacion r
                LEFT JOIN Inquilino i   ON i.Id = r.InquilinoId
                LEFT JOIN Habitacion h  ON h.Id = r.HabitacionId
                WHERE r.CodigoAcceso = @cod
                LIMIT 1;
            ";
            cmd.Parameters.AddWithValue("@cod", codigo);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new ResidenciasNova.FormCasero.InquilinoRow
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.IsDBNull(1) ? "" : reader.GetString(1),
                    Habitacion = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    Inicio = DateTime.Parse(reader.GetString(3)),
                    Fin = DateTime.Parse(reader.GetString(4)),
                    Estatus = reader.IsDBNull(5) ? "Desconocido" : reader.GetString(5),
                    Codigo = reader.IsDBNull(6) ? "" : reader.GetString(6)
                };
            }
            return null;
        }

        public void ConfirmarCheckIn(int reservaId, string habitacionAsignada)
        {
            EnsureTable();

            using var connection = new Microsoft.Data.Sqlite.SqliteConnection(_connectionString);
            connection.Open();

            // Intentar localizar el Id de la habitación por su Numero
            int? habId = null;
            if (!string.IsNullOrWhiteSpace(habitacionAsignada) && habitacionAsignada != "Sin Asignar")
            {
                using var cmdHab = connection.CreateCommand();
                cmdHab.CommandText = @"SELECT Id FROM Habitacion WHERE Numero = @num LIMIT 1;";
                cmdHab.Parameters.AddWithValue("@num", habitacionAsignada);
                var scalar = cmdHab.ExecuteScalar();
                if (scalar != null && scalar != DBNull.Value)
                    habId = Convert.ToInt32((long)scalar);
            }

            using var tx = connection.BeginTransaction();

            // Actualizar la reservación con Estado y (si existe) HabitacionId
            using (var cmd = connection.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    UPDATE Reservacion
                    SET Estado = 'Activa',
                        HabitacionId = @hid
                    WHERE Id = @id;";
                cmd.Parameters.AddWithValue("@id", reservaId);
                cmd.Parameters.AddWithValue("@hid", habId.HasValue ? habId.Value : (object)DBNull.Value);
                cmd.ExecuteNonQuery();
            }

            // Si hay habitación válida, marcarla Ocupada
            if (habId.HasValue)
            {
                using var cmd2 = connection.CreateCommand();
                cmd2.Transaction = tx;
                cmd2.CommandText = @"UPDATE Habitacion SET Estado = 'Ocupada' WHERE Id = @hid;";
                cmd2.Parameters.AddWithValue("@hid", habId.Value);
                cmd2.ExecuteNonQuery();
            }

            tx.Commit();
        }
    }
}
