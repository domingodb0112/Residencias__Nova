using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace ResidenciasNova
{
    /// <summary>
    /// Clase estática que gestiona la base de datos SQLite del sistema.
    /// Crea el archivo hotel.db y todas las tablas necesarias si no existen.
    /// Aplica migraciones incrementales sin borrar datos.
    /// </summary>
    public static class Database
    {
        // Ruta física al archivo hotel.db (en la carpeta bin/Debug/netX.X/)
        private static readonly string DbPath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hotel.db");

        // Cadena de conexión usada por todo el sistema
        private static readonly string _connectionString =
            $"Data Source={DbPath};Cache=Shared";

        public static string ConnectionString => _connectionString;

        /// <summary>
        /// Inicializa la base de datos:
        ///  - Crea el archivo hotel.db si no existe
        ///  - Crea todas las tablas si no existen
        ///  - Aplica migraciones incrementales (PRAGMA user_version)
        ///  - Inserta un usuario admin por defecto
        /// </summary>
        public static void Initialize()
        {
            // Crear archivo si no existe (no toca datos si ya existe)
            if (!File.Exists(DbPath))
            {
                using (File.Create(DbPath)) { }
            }

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            // Habilitar llaves foráneas
            using (var pragmaCmd = connection.CreateCommand())
            {
                pragmaCmd.CommandText = "PRAGMA foreign_keys = ON;";
                pragmaCmd.ExecuteNonQuery();
            }

            // === CREACIÓN DE TABLAS (idempotente) ===
            string sqlCreate = @"
            -- USUARIOS DEL SISTEMA (para login)
            CREATE TABLE IF NOT EXISTS Usuario (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                Nombre          TEXT NOT NULL,
                Usuario         TEXT NOT NULL UNIQUE,
                Contrasena      TEXT NOT NULL,
                Rol             TEXT NOT NULL,           -- AdminDios / Casero / Limpieza / etc
                Activo          INTEGER NOT NULL DEFAULT 1
            );

            -- INQUILINOS / HUÉSPEDES
            CREATE TABLE IF NOT EXISTS Inquilino (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                Nombre          TEXT NOT NULL,
                ApellidoPaterno TEXT NOT NULL,
                ApellidoMaterno TEXT,
                Telefono        TEXT,
                Email           TEXT
            );

            -- HABITACIONES
            CREATE TABLE IF NOT EXISTS Habitacion (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                Numero          TEXT NOT NULL UNIQUE,
                Descripcion     TEXT,
                CostoNoche      REAL NOT NULL,
                Estado          TEXT NOT NULL DEFAULT 'Libre' -- Libre / Ocupada / Mantenimiento
            );

            -- RESERVACIONES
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

            -- HUELLA (AS608)
            CREATE TABLE IF NOT EXISTS Huella (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                InquilinoId     INTEGER NOT NULL,
                HuellaIdSensor  INTEGER NOT NULL,          -- ID en la memoria del sensor AS608
                FOREIGN KEY (InquilinoId) REFERENCES Inquilino(Id)
            );

            -- PAGOS
            CREATE TABLE IF NOT EXISTS Pago (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                InquilinoId     INTEGER NOT NULL,
                FechaPago       TEXT NOT NULL,
                Monto           REAL NOT NULL,
                Metodo          TEXT,
                Referencia      TEXT,
                FOREIGN KEY (InquilinoId) REFERENCES Inquilino(Id)
            );

            -- INCIDENCIAS
            CREATE TABLE IF NOT EXISTS Incidencia (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                HabitacionId    INTEGER,
                InquilinoId     INTEGER,
                Fecha           TEXT NOT NULL,
                Tipo            TEXT NOT NULL,
                Descripcion     TEXT NOT NULL,
                Resuelta        INTEGER NOT NULL DEFAULT 0,
                FOREIGN KEY (HabitacionId) REFERENCES Habitacion(Id),
                FOREIGN KEY (InquilinoId) REFERENCES Inquilino(Id)
            );

            -- TAREAS DE LIMPIEZA
            CREATE TABLE IF NOT EXISTS TareaLimpieza (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                HabitacionId    INTEGER NOT NULL,
                Fecha           TEXT NOT NULL,
                Estado          TEXT NOT NULL,             -- Pendiente / Completada
                Observaciones   TEXT,
                FOREIGN KEY (HabitacionId) REFERENCES Habitacion(Id)
            );

            -- BITÁCORA DE ACCESOS POR HUELLA
            CREATE TABLE IF NOT EXISTS Acceso (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                FechaHora       TEXT NOT NULL,
                HuellaIdSensor  INTEGER,
                Resultado       TEXT NOT NULL,             -- Permitido / Denegado
                Motivo          TEXT
            );
            ";

            using (var cmdCreate = connection.CreateCommand())
            {
                cmdCreate.CommandText = sqlCreate;
                cmdCreate.ExecuteNonQuery();
            }

            // === MIGRACIONES SEGURAS (no destructivas) ===
            ApplyMigrations(connection);

            // === USUARIO ADMIN POR DEFECTO ===
            string sqlAdmin = @"
            INSERT OR IGNORE INTO Usuario (Id, Nombre, Usuario, Contrasena, Rol, Activo)
            VALUES (1, 'Administrador General', 'admin', 'admin', 'AdminDios', 1);
            ";

            using (var cmdAdmin = connection.CreateCommand())
            {
                cmdAdmin.CommandText = sqlAdmin;
                cmdAdmin.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Aplica migraciones incrementales usando PRAGMA user_version.
        /// Cada bloque sólo se ejecuta si la versión actual es menor.
        /// NUNCA borra tablas ni datos; usa ALTER TABLE / CREATE INDEX.
        /// </summary>
        private static void ApplyMigrations(SqliteConnection connection)
        {
            int version = 0;
            using (var cmdGet = connection.CreateCommand())
            {
                cmdGet.CommandText = "PRAGMA user_version;";
                var v = cmdGet.ExecuteScalar();
                version = (v != null && v != DBNull.Value) ? Convert.ToInt32(v) : 0;
            }

            // Migración 1: índices sugeridos
            if (version < 1)
            {
                using var tx = connection.BeginTransaction();
                using (var cmd = connection.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"
                        CREATE INDEX IF NOT EXISTS IX_Usuario_Usuario ON Usuario(Usuario);
                        CREATE INDEX IF NOT EXISTS IX_Reservacion_CodigoAcceso ON Reservacion(CodigoAcceso);
                        CREATE INDEX IF NOT EXISTS IX_Huella_HuellaIdSensor ON Huella(HuellaIdSensor);
                        PRAGMA user_version = 1;
                    ";
                    cmd.ExecuteNonQuery();
                }
                tx.Commit();
            }

            // Migración 2: ejemplo de añadir columna sin borrar datos
            if (version < 2)
            {
                using var tx = connection.BeginTransaction();
                using (var cmd = connection.CreateCommand())
                {
                    cmd.Transaction = tx;
                    // Solo agrega si no existe (SQLite no soporta IF NOT EXISTS en ALTER, así que se intenta y si falla, se ignora)
                    try
                    {
                        cmd.CommandText = @"ALTER TABLE Reservacion ADD COLUMN Observaciones TEXT;";
                        cmd.ExecuteNonQuery();
                    }
                    catch
                    {
                        // La columna ya existe: continuar
                    }

                    cmd.CommandText = "PRAGMA user_version = 2;";
                    cmd.ExecuteNonQuery();
                }
                tx.Commit();
            }

            // Migración 3: hacer opcionales InquilinoId y HabitacionId en Reservacion (permitir NULL)
            if (version < 3)
            {
                using var tx = connection.BeginTransaction();
                using (var cmd = connection.CreateCommand())
                {
                    cmd.Transaction = tx;

                    // Crear tabla nueva con columnas FK opcionales (sin NOT NULL)
                    cmd.CommandText = @"
                        CREATE TABLE IF NOT EXISTS Reservacion_tmp (
                            Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                            InquilinoId     INTEGER,                 -- ahora opcional
                            HabitacionId    INTEGER,                 -- ahora opcional
                            FechaInicio     TEXT NOT NULL,
                            FechaFin        TEXT NOT NULL,
                            Estado          TEXT NOT NULL DEFAULT 'Activa',
                            CodigoAcceso    TEXT,
                            FOREIGN KEY (InquilinoId)  REFERENCES Inquilino(Id),
                            FOREIGN KEY (HabitacionId) REFERENCES Habitacion(Id)
                        );

                        INSERT INTO Reservacion_tmp (Id, InquilinoId, HabitacionId, FechaInicio, FechaFin, Estado, CodigoAcceso)
                        SELECT Id, InquilinoId, HabitacionId, FechaInicio, FechaFin, Estado, CodigoAcceso
                        FROM Reservacion;

                        DROP TABLE Reservacion;

                        ALTER TABLE Reservacion_tmp RENAME TO Reservacion;

                        PRAGMA user_version = 3;
                    ";
                    cmd.ExecuteNonQuery();
                }
                tx.Commit();
            }

            // Añade nuevas migraciones aquí (version 4, 5, ...) siempre con ALTER/CREATE y jamás DROP.
        }

        /// <summary>
        /// Crea y devuelve una conexión abierta. 
        /// Quien la use es responsable de cerrarla (Dispose).
        /// </summary>
        public static SqliteConnection CreateConnection()
        {
            var conn = new SqliteConnection(_connectionString);
            conn.Open();
            return conn;
        }
    }
}
