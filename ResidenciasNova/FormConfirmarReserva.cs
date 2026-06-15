using System;
using System.Drawing;
using System.Windows.Forms;

namespace ResidenciasNova
{
    public partial class FormConfirmarReserva : Form
    {
        private readonly ReservaDraft _draft;

        private DateTimePicker dtInicio = null!;
        private DateTimePicker dtFin = null!;
        private NumericUpDown nudPersonas = null!;

        private Label lblInicioVal = null!;
        private Label lblFinVal = null!;
        private Label lblPersonasVal = null!;
        private Label lblNoches = null!;
        private Label lblTotal = null!;

        private Button btnPagar = null!;
        private Button btnCancelar = null!;
        private Button btnModificar = null!;

        private bool _editando;

        public FormConfirmarReserva(ReservaDraft draft)
        {
            _draft = draft;

            Text = "Confirmar Reserva";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(580, 460);
            BackColor = Color.White;

            ConstruirUI();
            CargarDatos();
            AlternarModoEdicion(false);
        }

        private void ConstruirUI()
        {
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(10)
            };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Controls.Add(mainLayout);

            var titulo = new Label
            {
                Text = "Resumen de tu Reserva",
                Dock = DockStyle.Fill,
                Height = 50,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 120, 215)
            };
            mainLayout.Controls.Add(titulo, 0, 0);

            var centerPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.WhiteSmoke,
                Padding = new Padding(15)
            };
            mainLayout.Controls.Add(centerPanel, 0, 1);

            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 2,
                RowCount = 10,
                Padding = new Padding(10, 0, 10, 0)
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            centerPanel.Controls.Add(panel);

            void AddRowControl(string labelText, Control control, ref int row)
            {
                var lbl = new Label
                {
                    Text = labelText,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI", 10, FontStyle.Regular),
                    ForeColor = Color.Gray,
                    AutoSize = true,
                    Anchor = AnchorStyles.Left | AnchorStyles.Top,
                    Margin = new Padding(0, 8, 0, 0)
                };
                panel.Controls.Add(lbl, 0, row);

                control.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
                if (control is Label valueLabel)
                {
                    valueLabel.TextAlign = ContentAlignment.MiddleLeft;
                }
                panel.Controls.Add(control, 1, row);
                row++;
            }

            void AddRowStatic(string labelText, string valueText, ref int row)
            {
                var lblVal = new Label
                {
                    Text = valueText,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = Color.Black,
                    AutoSize = true,
                    Anchor = AnchorStyles.Left | AnchorStyles.Top,
                    Margin = new Padding(0, 8, 0, 0)
                };
                AddRowControl(labelText, lblVal, ref row);
            }

            void AddEditableRow(string labelText, Control inputControl, out Label staticLabel, ref int row)
            {
                var lblHeader = new Label
                {
                    Text = labelText,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI", 10, FontStyle.Regular),
                    ForeColor = Color.Gray,
                    AutoSize = true,
                    Anchor = AnchorStyles.Left | AnchorStyles.Top,
                    Margin = new Padding(0, 8, 0, 0)
                };
                panel.Controls.Add(lblHeader, 0, row);

                var cellPanel = new Panel
                {
                    AutoSize = true,
                    Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right,
                    Margin = new Padding(0),
                    Height = 35
                };

                staticLabel = new Label
                {
                    Text = "---",
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = Color.Black,
                    AutoSize = true,
                    Location = new Point(0, 8)
                };

                inputControl.Location = new Point(0, 4);
                inputControl.Width = 180;

                cellPanel.Controls.Add(staticLabel);
                cellPanel.Controls.Add(inputControl);
                panel.Controls.Add(cellPanel, 1, row);
                row++;
            }

            int r = 0;
            var opt = _draft.Alojamiento;

            AddRowStatic("Alojamiento:", opt.Nombre, ref r);
            AddRowStatic("Ubicación:", opt.Ubicacion, ref r);
            AddRowStatic("Tipo:", opt.Tipo.ToString(), ref r);

            if (opt.Tipo == AlojamientoTipo.Hotel)
            {
                AddRowStatic("Habitación:", _draft.TipoHabitacion ?? "N/A", ref r);
            }

            dtInicio = new DateTimePicker { Format = DateTimePickerFormat.Short };
            dtInicio.ValueChanged += (s, e) => Recalcular(updateDraft: false);
            AddEditableRow("Fecha inicio:", dtInicio, out lblInicioVal, ref r);

            dtFin = new DateTimePicker { Format = DateTimePickerFormat.Short };
            dtFin.ValueChanged += (s, e) => Recalcular(updateDraft: false);
            AddEditableRow("Fecha fin:", dtFin, out lblFinVal, ref r);

            nudPersonas = new NumericUpDown { Minimum = 1, Maximum = opt.MaxPersonas };
            nudPersonas.ValueChanged += (s, e) => Recalcular(updateDraft: false);
            AddEditableRow("Personas:", nudPersonas, out lblPersonasVal, ref r);

            lblNoches = new Label
            {
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                AutoSize = true,
                Margin = new Padding(0, 8, 0, 0)
            };
            AddRowControl("Noches:", lblNoches, ref r);

            lblTotal = new Label
            {
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.DarkGreen,
                AutoSize = true,
                Margin = new Padding(0, 8, 0, 0)
            };
            AddRowControl("Total a pagar:", lblTotal, ref r);

            btnModificar = new Button
            {
                Text = "Modificar datos",
                Size = new Size(140, 30),
                BackColor = Color.WhiteSmoke,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 10, 0, 0)
            };
            btnModificar.FlatAppearance.BorderColor = Color.Silver;
            btnModificar.Click += BtnModificar_Click;
            panel.Controls.Add(btnModificar, 1, r);

            var buttonsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true,
                Padding = new Padding(0, 10, 0, 0)
            };
            mainLayout.Controls.Add(buttonsPanel, 0, 2);

            btnCancelar = new Button
            {
                Text = "Volver",
                Size = new Size(100, 40),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                Cursor = Cursors.Hand,
                Margin = new Padding(10, 0, 0, 0)
            };
            btnCancelar.Click += (s, e) => DialogResult = DialogResult.Cancel;
            buttonsPanel.Controls.Add(btnCancelar);

            btnPagar = new Button
            {
                Text = "Pagar y Confirmar",
                Size = new Size(180, 40),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0)
            };
            btnPagar.FlatAppearance.BorderSize = 0;
            btnPagar.Click += BtnPagar_Click;
            buttonsPanel.Controls.Add(btnPagar);
        }

        private void CargarDatos()
        {
            dtInicio.Value = _draft.FechaInicio;
            dtFin.Value = _draft.FechaFin;
            nudPersonas.Value = _draft.Personas;

            ActualizarTextosEstaticos();
            Recalcular(updateDraft: true);
        }

        private void AlternarModoEdicion(bool editando)
        {
            _editando = editando;

            dtInicio.Visible = _editando;
            dtFin.Visible = _editando;
            nudPersonas.Visible = _editando;

            lblInicioVal.Visible = !_editando;
            lblFinVal.Visible = !_editando;
            lblPersonasVal.Visible = !_editando;

            if (_editando)
            {
                btnModificar.Text = "Actualizar";
                btnModificar.BackColor = Color.FromArgb(255, 240, 200);
                btnPagar.Enabled = false;
                return;
            }

            btnModificar.Text = "Modificar datos";
            btnModificar.BackColor = Color.WhiteSmoke;
            btnPagar.Enabled = true;
        }

        private void BtnModificar_Click(object? sender, EventArgs e)
        {
            if (!_editando)
            {
                AlternarModoEdicion(true);
                return;
            }

            if (dtFin.Value.Date < dtInicio.Value.Date)
            {
                MessageBox.Show("La fecha de fin no puede ser anterior a la de inicio.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Recalcular(updateDraft: true);
            ActualizarTextosEstaticos();
            AlternarModoEdicion(false);
        }

        private void ActualizarTextosEstaticos()
        {
            lblInicioVal.Text = dtInicio.Value.ToShortDateString();
            lblFinVal.Text = dtFin.Value.ToShortDateString();
            lblPersonasVal.Text = nudPersonas.Value.ToString();
        }

        private void Recalcular(bool updateDraft)
        {
            var inicio = dtInicio.Value.Date;
            var fin = dtFin.Value.Date;
            int noches = fin >= inicio ? Math.Max(1, (fin - inicio).Days + 1) : 1;
            decimal total = noches * _draft.Alojamiento.PrecioNoche;

            if (updateDraft)
            {
                _draft.FechaInicio = inicio;
                _draft.FechaFin = fin;
                _draft.Noches = noches;
                _draft.Personas = (int)nudPersonas.Value;
            }

            lblNoches.Text = noches.ToString();
            lblTotal.Text = $"${total:N0}";
        }

        private void BtnPagar_Click(object? sender, EventArgs e)
        {
            if (_editando)
            {
                MessageBox.Show("Por favor termina de modificar los datos con Actualizar antes de pagar.");
                return;
            }

            if (_draft.Personas < 1 || _draft.Personas > _draft.Alojamiento.MaxPersonas)
            {
                MessageBox.Show("Número de personas inválido.");
                return;
            }

            using var payForm = new FormPagoSimulado(_draft.Total);
            if (payForm.ShowDialog(this) == DialogResult.OK)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}
