using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace ResidenciasNova
{
    public partial class FormLimpieza : Form
    {
        private Label lblTitulo = null!;
        private Label lblHabitacion = null!;
        private TextBox txtHabitacion = null!;
        private Label lblObservaciones = null!;
        private TextBox txtObservaciones = null!;
        private Button btnGuardar = null!;
        private Button btnLimpiezaRealizada = null!;
        private Button btnCerrar = null!;
        private Label lblUltimaLimpieza = null!;

        public FormLimpieza()
        {
            InitializeComponent();

            Text = "Panel de limpieza";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(520, 360);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            ConstruirInterfaz();
        }

        private void ConstruirInterfaz()
        {
            Controls.Clear();

            // Layout principal
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
                ColumnCount = 2,
                RowCount = 6
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));          // 0 título
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));          // 1 habitación
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));          // 2 label obs
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));      // 3 textbox obs
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));          // 4 botones
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));          // 5 label última limpieza

            Controls.Add(root);

            // Título
            lblTitulo = new Label
            {
                Text = "Panel de limpieza",
                Dock = DockStyle.Top,
                Height = 40,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = false
            };
            root.Controls.Add(lblTitulo, 0, 0);
            root.SetColumnSpan(lblTitulo, 2);

            // Habitación
            lblHabitacion = new Label
            {
                Text = "Habitación:",
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 14, 10, 0)
            };
            root.Controls.Add(lblHabitacion, 0, 1);

            txtHabitacion = new TextBox
            {
                Dock = DockStyle.Left,
                Width = 140,
                Margin = new Padding(0, 10, 0, 0),
                PlaceholderText = "Ej: 101",
                MaxLength = 6
            };
            root.Controls.Add(txtHabitacion, 1, 1);

            // Observaciones label
            lblObservaciones = new Label
            {
                Text = "Observaciones:",
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 14, 10, 0)
            };
            root.Controls.Add(lblObservaciones, 0, 2);
            root.SetColumnSpan(lblObservaciones, 2);

            // Observaciones textbox
            txtObservaciones = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 8, 0, 0)
            };
            root.Controls.Add(txtObservaciones, 0, 3);
            root.SetColumnSpan(txtObservaciones, 2);

            // Botones (Guardar / Limpieza realizada / Cerrar)
            var bottom = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoSize = true,
                Margin = new Padding(0, 14, 0, 0)
            };

            btnGuardar = new Button
            {
                Text = "Guardar",
                AutoSize = true,
                Padding = new Padding(18, 6, 18, 6)
            };
            btnGuardar.Click += BtnGuardar_Click;

            btnLimpiezaRealizada = new Button
            {
                Text = "Limpieza realizada",
                AutoSize = true,
                Padding = new Padding(18, 6, 18, 6),
                Margin = new Padding(10, 0, 0, 0)
            };
            btnLimpiezaRealizada.Click += BtnLimpiezaRealizada_Click;

            btnCerrar = new Button
            {
                Text = "Cerrar",
                AutoSize = true,
                Padding = new Padding(18, 6, 18, 6),
                Margin = new Padding(10, 0, 0, 0)
            };
            btnCerrar.Click += (s, e) => Close();

            bottom.Controls.Add(btnGuardar);
            bottom.Controls.Add(btnLimpiezaRealizada);
            bottom.Controls.Add(btnCerrar);

            root.Controls.Add(bottom, 0, 4);
            root.SetColumnSpan(bottom, 2);

            // Label de última limpieza
            lblUltimaLimpieza = new Label
            {
                Text = "Última limpieza registrada: (sin registrar)",
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 8, 0, 0)
            };
            root.Controls.Add(lblUltimaLimpieza, 0, 5);
            root.SetColumnSpan(lblUltimaLimpieza, 2);
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            string hab = (txtHabitacion.Text ?? "").Trim();
            string obs = (txtObservaciones.Text ?? "").Trim();

            if (string.IsNullOrWhiteSpace(hab))
            {
                MessageBox.Show("Ingresa el número de habitación.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHabitacion.Focus();
                return;
            }

            // Aquí después: guardar en la base de datos la observación de limpieza
            MessageBox.Show(
                $"Observaciones guardadas (simulado).\n\nHabitación: {hab}\nObservaciones: {obs}",
                "Guardado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void BtnLimpiezaRealizada_Click(object? sender, EventArgs e)
        {
            string hab = (txtHabitacion.Text ?? "").Trim();

            if (string.IsNullOrWhiteSpace(hab))
            {
                MessageBox.Show("Ingresa el número de habitación para marcar la limpieza.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHabitacion.Focus();
                return;
            }

            DateTime ahora = DateTime.Now;

            // Aquí luego: guardar en DB la hora de limpieza
            lblUltimaLimpieza.Text =
                $"Última limpieza registrada: Habitación {hab} - {ahora:dd/MM/yyyy HH:mm}";

            MessageBox.Show(
                $"Limpieza registrada para la habitación {hab} a las {ahora:HH:mm} del {ahora:dd/MM/yyyy} (simulado).",
                "Limpieza registrada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
