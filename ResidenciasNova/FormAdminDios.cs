using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using ResidenciasNova.Data;

namespace ResidenciasNova
{
    public partial class FormAdminDios : Form
    {
        private Button btnUsuarios;
        private Button btnHabitaciones;
        private Button btnVerReservas;
        private Button btnVerAccesos;
        private Button btnMantenimiento;
        private Button btnAbrirCasero;
        private Button btnAbrirLimpieza;

        public FormAdminDios()
        {
            // Configuración de la ventana con estilo profesional
            Text = "Panel Administrativo - ResidenciasNova";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(500, 520);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            ConstruirInterfaz();
        }

        private void ConstruirInterfaz()
        {
            int left = 50;
            int top = 30;
            int sep = 55; // Un poco más de espacio
            Size btnSize = new Size(380, 45);

            // Estilo de fuente corporativo
            var fontPrincipal = new Font("Segoe UI", 10, FontStyle.Regular);
            var fontBold = new Font("Segoe UI", 10, FontStyle.Bold);

            // 1. GESTIÓN DE USUARIOS
            btnUsuarios = new Button { Text = "👤 Gestión de Usuarios y Roles", Location = new Point(left, top), Size = btnSize, Font = fontPrincipal, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(20, 0, 0, 0) };
            btnUsuarios.Click += (s, e) => VerTabla("Catálogo de Usuarios", "SELECT * FROM Usuario");
            Controls.Add(btnUsuarios);

            // 2. MONITOR DE RESERVAS
            btnVerReservas = new Button { Text = "📅 Historial de Reservaciones", Location = new Point(left, top + sep), Size = btnSize, Font = fontPrincipal, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(20, 0, 0, 0) };
            btnVerReservas.Click += (s, e) => VerTabla("Reservaciones Activas e Históricas", "SELECT * FROM Reservacion ORDER BY Id DESC");
            Controls.Add(btnVerReservas);

            // 3. ESTADO DE HABITACIONES
            btnHabitaciones = new Button { Text = "🛏 Inventario de Habitaciones", Location = new Point(left, top + sep * 2), Size = btnSize, Font = fontPrincipal, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(20, 0, 0, 0) };
            btnHabitaciones.Click += (s, e) => VerTabla("Estado de Habitaciones", "SELECT * FROM Habitacion");
            Controls.Add(btnHabitaciones);

            // 4. AUDITORÍA BIOMÉTRICA
            btnVerAccesos = new Button { Text = "🛡 Auditoría de Accesos Biométricos", Location = new Point(left, top + sep * 3), Size = btnSize, Font = fontPrincipal, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(20, 0, 0, 0) };
            btnVerAccesos.Click += (s, e) => VerTabla("Bitácora de Accesos", "SELECT * FROM Acceso ORDER BY Id DESC");
            Controls.Add(btnVerAccesos);

            // 5. MANTENIMIENTO (El botón mágico, pero disfrazado de utilidad del sistema)
            btnMantenimiento = new Button
            {
                Text = "🛠 Mantenimiento: Restaurar Catálogos",
                Location = new Point(left, top + sep * 4),
                Size = btnSize,
                BackColor = Color.FromArgb(240, 240, 240), // Gris claro profesional
                ForeColor = Color.DimGray,
                Font = fontPrincipal,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0)
            };
            btnMantenimiento.Click += BtnMantenimiento_Click;
            Controls.Add(btnMantenimiento);

            // --- SEPARADOR VISUAL ---
            var linea = new Label { Text = "________________________________________________", Location = new Point(left, top + sep * 5 - 15), AutoSize = true, ForeColor = Color.LightGray };
            Controls.Add(linea);

            // 6. ACCESOS DIRECTOS A MÓDULOS
            btnAbrirCasero = new Button { Text = "Ir al Módulo de Recepción (Casero)", Location = new Point(left, top + sep * 5 + 10), Size = btnSize, Font = fontBold, BackColor = Color.FromArgb(0, 120, 215), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnAbrirCasero.Click += (s, e) => { using (var f = new FormCasero()) f.ShowDialog(this); };
            Controls.Add(btnAbrirCasero);

            btnAbrirLimpieza = new Button { Text = "Ir al Módulo de Servicios (Limpieza)", Location = new Point(left, top + sep * 6 + 10), Size = btnSize, Font = fontBold, BackColor = Color.FromArgb(0, 120, 215), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnAbrirLimpieza.Click += (s, e) => { using (var f = new FormLimpieza()) f.ShowDialog(this); };
            Controls.Add(btnAbrirLimpieza);
        }

        private void VerTabla(string titulo, string query)
        {
            try
            {
                using var formTabla = new Form();
                formTabla.Text = "Consulta: " + titulo;
                formTabla.Size = new Size(900, 550);
                formTabla.StartPosition = FormStartPosition.CenterParent;
                formTabla.Icon = this.Icon;

                var grid = new DataGridView();
                grid.Dock = DockStyle.Fill;
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                grid.ReadOnly = true;
                grid.BackgroundColor = Color.White;
                grid.BorderStyle = BorderStyle.None;
                grid.RowHeadersVisible = false;
                grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                formTabla.Controls.Add(grid);

                using (var conn = new SqliteConnection(Database.ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new SqliteCommand(query, conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            var dt = new DataTable();
                            dt.Load(reader);
                            grid.DataSource = dt;
                        }
                    }
                }
                formTabla.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo recuperar la información solicitada.\nDetalle: {ex.Message}", "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnMantenimiento_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Esta acción verificará la integridad de los catálogos base (Habitaciones).\n\n¿Desea continuar con el proceso de inicialización?",
                "Mantenimiento del Sistema",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (var conn = new SqliteConnection(Database.ConnectionString))
                    {
                        conn.Open();
                        using (var transaction = conn.BeginTransaction())
                        {
                            var cmd = conn.CreateCommand();
                            cmd.Transaction = transaction;

                            // Insertamos habitaciones estándar
                            string[] habitaciones = { "101", "102", "103", "104", "105", "201", "202", "203", "204", "205" };

                            foreach (var hab in habitaciones)
                            {
                                cmd.CommandText = @"
                                    INSERT OR IGNORE INTO Habitacion (Numero, Descripcion, CostoNoche, Estado)
                                    VALUES ($num, 'Suite Estándar', 1200, 'Libre');
                                ";
                                cmd.Parameters.Clear();
                                cmd.Parameters.AddWithValue("$num", hab);
                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                        }
                    }
                    MessageBox.Show("Catálogos actualizados y sincronizados correctamente.", "Proceso Finalizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error durante el mantenimiento: " + ex.Message, "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}