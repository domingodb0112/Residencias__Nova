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
    public class FormEditarInquilino : Form
    {
        // Salidas
        public string NombreFinal { get; private set; }
        public string HabitacionFinal { get; private set; }
        public DateTime FechaInicioFinal { get; private set; }
        public DateTime FechaFinFinal { get; private set; }
        public bool ReRegistrarHuellaSolicitado { get; private set; }

        // UI
        private readonly TextBox _txtNombre = new TextBox();
        private readonly TextBox _txtHabitacion = new TextBox();
        private readonly DateTimePicker _dtInicio = new DateTimePicker();
        private readonly DateTimePicker _dtFin = new DateTimePicker();
        private readonly Button _btnReregistrar = new Button();
        private readonly Button _btnGuardar = new Button();
        private readonly Button _btnCancelar = new Button();

        public FormEditarInquilino(string nombre, string habitacionActual, DateTime inicio, DateTime fin)
        {
            Text = "Modificar datos del inquilino";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = false;
            ClientSize = new Size(600, 400);
            MinimumSize = new Size(550, 350);

            NombreFinal = nombre;
            HabitacionFinal = habitacionActual;
            FechaInicioFinal = inicio;
            FechaFinFinal = fin;

            ConstruirUI(nombre, habitacionActual, inicio, fin);
        }

        private void ConstruirUI(string nombre, string habitacionActual, DateTime inicio, DateTime fin)
        {
            // 1. Contenedor principal vertical
            var mainContainer = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(10)
            };
            mainContainer.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Título
            mainContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Formulario
            Controls.Add(mainContainer);

            // 2. Título (Fila 0)
            var titulo = new Label
            {
                Text = "Edición de datos del inquilino",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Height = 50, // Un poco más alto
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0, 0, 0, 20) // Separación inferior
            };
            mainContainer.Controls.Add(titulo, 0, 0);

            // 3. Formulario (Fila 1) - Grid de campos
            var formPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 6,
                // Padding interno extra
                Padding = new Padding(10, 0, 10, 0)
            };
            formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
            formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            // Definir filas del formPanel
            for (int i = 0; i < 6; i++) formPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            mainContainer.Controls.Add(formPanel, 0, 1);

            // Agregamos controles al formPanel

            // Nombre
            formPanel.Controls.Add(new Label { Text = "Nombre:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            _txtNombre.Text = nombre;
            _txtNombre.Width = 260;
            _txtNombre.Anchor = AnchorStyles.Left;
            formPanel.Controls.Add(_txtNombre, 1, 0);

            // Habitación
            formPanel.Controls.Add(new Label { Text = "Habitación:", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 15, 0, 0) }, 0, 1);
            _txtHabitacion.Text = habitacionActual;
            _txtHabitacion.Width = 160;
            _txtHabitacion.Anchor = AnchorStyles.Left;
            _txtHabitacion.Margin = new Padding(0, 13, 0, 0);
            formPanel.Controls.Add(_txtHabitacion, 1, 1);

            // Inicio
            formPanel.Controls.Add(new Label { Text = "Fecha de inicio:", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 15, 0, 0) }, 0, 2);
            _dtInicio.Format = DateTimePickerFormat.Short;
            _dtInicio.Value = inicio;
            _dtInicio.Anchor = AnchorStyles.Left;
            _dtInicio.Margin = new Padding(0, 13, 0, 0);
            formPanel.Controls.Add(_dtInicio, 1, 2);

            // Fin
            formPanel.Controls.Add(new Label { Text = "Fecha de fin:", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 15, 0, 0) }, 0, 3);
            _dtFin.Format = DateTimePickerFormat.Short;
            _dtFin.Value = fin;
            _dtFin.Anchor = AnchorStyles.Left;
            _dtFin.Margin = new Padding(0, 13, 0, 0);
            formPanel.Controls.Add(_dtFin, 1, 3);

            // Re-registro
            _btnReregistrar.Text = "Re-registrar huella (simulado)";
            _btnReregistrar.AutoSize = true;
            _btnReregistrar.Padding = new Padding(10, 6, 10, 6);
            _btnReregistrar.Anchor = AnchorStyles.Left;
            _btnReregistrar.Margin = new Padding(0, 20, 0, 0);
            _btnReregistrar.Click += (s, e) =>
            {
                ReRegistrarHuellaSolicitado = true;
                MessageBox.Show("Aquí se haría el re-registro de huella (simulado).",
                    "Simulación", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            formPanel.Controls.Add(_btnReregistrar, 1, 4);

            // Botonera
            var botones = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true,
                WrapContents = false,
                Margin = new Padding(0, 30, 0, 0)
            };

            _btnGuardar.Text = "Guardar";
            _btnGuardar.AutoSize = true;
            _btnGuardar.Padding = new Padding(18, 6, 18, 6);
            _btnGuardar.Click += (s, e) =>
            {
                string hab = (_txtHabitacion.Text ?? "").Trim();
                string nom = (_txtNombre.Text ?? "").Trim();

                if (string.IsNullOrWhiteSpace(nom))
                {
                    MessageBox.Show("El nombre no puede ir vacío.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(hab))
                {
                    MessageBox.Show("La habitación no puede ir vacía.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_dtFin.Value.Date < _dtInicio.Value.Date)
                {
                    MessageBox.Show("La fecha de fin no puede ser menor que la fecha de inicio.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                NombreFinal = nom;
                HabitacionFinal = hab;
                FechaInicioFinal = _dtInicio.Value.Date;
                FechaFinFinal = _dtFin.Value.Date;

                DialogResult = DialogResult.OK;
                Close();
            };

            _btnCancelar.Text = "Cancelar";
            _btnCancelar.AutoSize = true;
            _btnCancelar.Padding = new Padding(18, 6, 18, 6);
            _btnCancelar.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            botones.Controls.Add(_btnCancelar);
            botones.Controls.Add(_btnGuardar);

            formPanel.Controls.Add(botones, 1, 5);
        }
    }
}
