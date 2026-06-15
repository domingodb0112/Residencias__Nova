#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ResidenciasNova
{
    public partial class FormReservaUsuario : Form
    {
        // Controles de UI
        private SplitContainer split = null!;
        private ListBox lstAlojamientos = null!;
        private Panel pnlDetalle = null!;
        private PictureBox pic = null!;

        private Label lblNombre = null!;
        private Label lblUbicacion = null!;
        private Label lblTipo = null!;
        private Label lblPrecio = null!;
        private Label lblCapacidad = null!;
        private Label lblCaracteristicas = null!;

        private DateTimePicker dtInicio = null!;
        private DateTimePicker dtFin = null!;
        private NumericUpDown nudPersonas = null!;
        private ComboBox cboTipoHabitacion = null!;
        private Label lblTipoHabitacion = null!;
        private Button btnReservar = null!;

        // Datos
        private readonly List<AlojamientoOption> _opciones;

        public FormReservaUsuario()
        {
            Text = "Huésped - Reservar alojamiento";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;
            MinimumSize = new Size(980, 560);
            ClientSize = new Size(1100, 620);

            _opciones = SeedOpciones();

            ConstruirUI();
            CargarLista();

            if (lstAlojamientos.Items.Count > 0)
                lstAlojamientos.SelectedIndex = 0;
        }

        private void ConstruirUI()
        {
            split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterWidth = 6,
                IsSplitterFixed = false
            };
            Controls.Add(split);

            void AjustarSplitterSeguro()
            {
                int desired = 520;
                int min = split.Panel1MinSize;
                int max = Math.Max(min, split.Width - split.Panel2MinSize);
                if (max > min)
                    split.SplitterDistance = Math.Max(min, Math.Min(desired, max));
            }

            Shown += (s, e) =>
            {
                split.Panel1MinSize = 320;
                split.Panel2MinSize = 420;
                AjustarSplitterSeguro();
            };
            split.SizeChanged += (s, e) => AjustarSplitterSeguro();

            // ==============================================================
            //  CORRECCIÓN AQUÍ (PANEL IZQUIERDO)
            // ==============================================================

            // 1. Definimos el Título (Dock Top)
            var leftHeader = new Label
            {
                Text = "Alojamientos disponibles",
                Dock = DockStyle.Top,
                Height = 45,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Padding = new Padding(12, 0, 0, 0),
                BackColor = Color.White // Fondo blanco para que se note si tapa algo
            };

            // 2. Definimos la Lista (Dock Fill)
            lstAlojamientos = new ListBox
            {
                Dock = DockStyle.Fill,
                IntegralHeight = false,
                Font = new Font("Segoe UI", 10, FontStyle.Regular)
            };
            lstAlojamientos.SelectedIndexChanged += (s, e) =>
            {
                var opt = lstAlojamientos.SelectedItem as AlojamientoOption;
                RefrescarDetalle(opt);
            };

            // 3. AGREGAMOS AL PANEL
            split.Panel1.Controls.Add(lstAlojamientos);
            split.Panel1.Controls.Add(leftHeader);

            // 4. MAGIA DEL ORDEN (Z-ORDER) - ESTO ARREGLA EL TRASLAPE
            // SendToBack: "Manda al fondo". En Docking, el del fondo tiene prioridad de espacio.
            // Así que el título reserva sus 45px de altura PRIMERO.
            leftHeader.SendToBack();

            // BringToFront: "Trae al frente". En Docking, el del frente toma lo que sobra.
            // La lista llenará el espacio restante DEBAJO del título.
            lstAlojamientos.BringToFront();


            // ==============================================================
            //  PANEL DERECHO (RESTO DEL CÓDIGO IGUAL)
            // ==============================================================
            pnlDetalle = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(14)
            };
            split.Panel2.Controls.Add(pnlDetalle);

            var titulo = new Label
            {
                Text = "Detalle del alojamiento",
                Dock = DockStyle.Top,
                Height = 40,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Padding = new Padding(0, 10, 0, 0)
            };
            pnlDetalle.Controls.Add(titulo);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 2,
                Padding = new Padding(0, 6, 0, 20)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 320));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            pnlDetalle.Controls.Add(layout);

            pic = new PictureBox
            {
                Size = new Size(300, 200),
                Dock = DockStyle.Top,
                BackColor = Color.LightGray,
                SizeMode = PictureBoxSizeMode.Zoom,
                Margin = new Padding(0, 8, 0, 12)
            };
            layout.RowCount = 1;
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.Controls.Add(pic, 0, 0);

            var panelInfo = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Dock = DockStyle.Fill,
                AutoSize = true,
                Margin = new Padding(10, 8, 0, 0)
            };
            layout.Controls.Add(panelInfo, 1, 0);

            lblNombre = MakeInfoLabel();
            lblUbicacion = MakeInfoLabel();
            lblTipo = MakeInfoLabel();
            lblPrecio = MakeInfoLabel();
            lblCapacidad = MakeInfoLabel();
            lblCaracteristicas = MakeInfoLabel(multiline: true);

            panelInfo.Controls.Add(lblNombre);
            panelInfo.Controls.Add(lblUbicacion);
            panelInfo.Controls.Add(lblTipo);
            panelInfo.Controls.Add(lblPrecio);
            panelInfo.Controls.Add(lblCapacidad);
            panelInfo.Controls.Add(lblCaracteristicas);

            var lblReservaHeader = new Label
            {
                Text = "Hacer reservación",
                Dock = DockStyle.Top,
                Height = 40,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Padding = new Padding(0, 10, 0, 0)
            };
            pnlDetalle.Controls.Add(lblReservaHeader);

            var frm = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 2,
                Padding = new Padding(10, 20, 10, 20),
                BackColor = Color.WhiteSmoke
            };
            frm.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
            frm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            pnlDetalle.Controls.Add(frm);

            int r = 0;

            frm.Controls.Add(MakeFieldLabel("Fecha de inicio:"), 0, r);
            dtInicio = new DateTimePicker { Width = 240, Format = DateTimePickerFormat.Short };
            dtInicio.ValueChanged += (s, e) =>
            {
                if (dtFin.Value.Date < dtInicio.Value.Date) dtFin.Value = dtInicio.Value.Date;
            };
            frm.Controls.Add(dtInicio, 1, r);
            r++;

            frm.Controls.Add(MakeFieldLabel("Fecha de fin:"), 0, r);
            dtFin = new DateTimePicker { Width = 240, Format = DateTimePickerFormat.Short };
            frm.Controls.Add(dtFin, 1, r);
            r++;

            frm.Controls.Add(MakeFieldLabel("Personas:"), 0, r);
            nudPersonas = new NumericUpDown { Width = 100, Minimum = 1, Maximum = 10, Value = 2 };
            frm.Controls.Add(nudPersonas, 1, r);
            r++;

            lblTipoHabitacion = MakeFieldLabel("Tipo habitación:");
            frm.Controls.Add(lblTipoHabitacion, 0, r);

            cboTipoHabitacion = new ComboBox
            {
                Width = 240,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            frm.Controls.Add(cboTipoHabitacion, 1, r);
            r++;

            frm.Controls.Add(new Label { Height = 12, AutoSize = false }, 0, r);
            frm.Controls.Add(new Label { Height = 12, AutoSize = false }, 1, r);
            r++;

            btnReservar = new Button
            {
                Text = "Reservar",
                Width = 260,
                Height = 36,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnReservar.FlatAppearance.BorderSize = 0;
            btnReservar.Click += BtnReservar_Click;
            frm.Controls.Add(new Label(), 0, r);
            frm.Controls.Add(btnReservar, 1, r);

            frm.BringToFront();
            lblReservaHeader.BringToFront();
            layout.BringToFront();
            titulo.BringToFront();
        }

        private Label MakeInfoLabel(bool multiline = false)
        {
            return new Label
            {
                AutoSize = true,
                MaximumSize = new Size(380, 0),
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                Padding = new Padding(0, 0, 0, 4)
            };
        }

        private Label MakeFieldLabel(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Margin = new Padding(0, 8, 0, 0),
                Font = new Font("Segoe UI", 10, FontStyle.Regular)
            };
        }

        private void CargarLista()
        {
            lstAlojamientos.DisplayMember = nameof(AlojamientoOption.DisplayText);
            lstAlojamientos.Items.Clear();
            foreach (var o in _opciones)
            {
                lstAlojamientos.Items.Add(o);
            }
        }

        private void RefrescarDetalle(AlojamientoOption? opt)
        {
            if (opt == null) return;

            lblNombre.Text = $"Nombre: {opt.Nombre}";
            lblUbicacion.Text = $"Ubicación: {opt.Ubicacion}";
            lblTipo.Text = $"Tipo: {opt.Tipo}";
            lblPrecio.Text = $"Precio/noche: ${opt.PrecioNoche:N0}";
            lblCapacidad.Text = $"Capacidad: hasta {opt.MaxPersonas} personas";
            lblCaracteristicas.Text = $"Características: {opt.Caracteristicas}";

            nudPersonas.Maximum = opt.MaxPersonas;
            if (nudPersonas.Value > opt.MaxPersonas) nudPersonas.Value = opt.MaxPersonas;

            bool esHotel = opt.Tipo == AlojamientoTipo.Hotel;
            lblTipoHabitacion.Visible = esHotel;
            cboTipoHabitacion.Visible = esHotel;

            cboTipoHabitacion.Items.Clear();
            if (esHotel)
            {
                foreach (var t in opt.TiposHabitacion) cboTipoHabitacion.Items.Add(t);
                if (cboTipoHabitacion.Items.Count > 0) cboTipoHabitacion.SelectedIndex = 0;
            }

            IntentarCargarImagen(opt.Id);
        }

        private void IntentarCargarImagen(string idAlojamiento)
        {
            try
            {
                if (pic.Image != null)
                {
                    pic.Image.Dispose();
                    pic.Image = null;
                }

                string carpetaImagenes = Path.Combine(Application.StartupPath, "Imagenes");
                string rutaArchivo = Path.Combine(carpetaImagenes, idAlojamiento + ".jpg");

                if (File.Exists(rutaArchivo))
                {
                    pic.Image = Image.FromFile(rutaArchivo);
                }
                else
                {
                    string rutaPng = Path.Combine(carpetaImagenes, idAlojamiento + ".png");
                    if (File.Exists(rutaPng))
                    {
                        pic.Image = Image.FromFile(rutaPng);
                    }
                }
            }
            catch
            {
                pic.Image = null;
            }
        }

        private void BtnReservar_Click(object? sender, EventArgs e)
        {
            var opt = lstAlojamientos.SelectedItem as AlojamientoOption;
            if (opt == null)
            {
                MessageBox.Show("Selecciona un alojamiento.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var inicio = dtInicio.Value.Date;
            var fin = dtFin.Value.Date;

            if (fin < inicio)
            {
                MessageBox.Show("La fecha de fin no puede ser menor que la fecha de inicio.", "Fechas inválidas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int noches = Math.Max(1, (fin - inicio).Days + 1);
            int personas = (int)nudPersonas.Value;

            if (personas < 1 || personas > opt.MaxPersonas)
            {
                MessageBox.Show("Número de personas inválido para este alojamiento.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string? tipoHabitacion = null;
            if (opt.Tipo == AlojamientoTipo.Hotel)
            {
                if (cboTipoHabitacion.SelectedItem == null)
                {
                    MessageBox.Show("Selecciona un tipo de habitación.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                tipoHabitacion = cboTipoHabitacion.SelectedItem.ToString();
            }

            var draft = new ReservaDraft
            {
                Alojamiento = opt,
                FechaInicio = inicio,
                FechaFin = fin,
                Noches = noches,
                Personas = personas,
                TipoHabitacion = tipoHabitacion
            };

            using var frm = new FormConfirmarReserva(draft);

            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                string codigoFinal = "";
                try
                {
                    var repo = new Data.ReservaRepository(ResidenciasNova.Database.ConnectionString);
                    repo.EnsureTable();
                    var res = repo.Agregar(draft, 0, 0);
                    codigoFinal = res.CodigoAcceso;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al guardar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using var successForm = new Form
                {
                    Text = "¡Reserva Exitosa!",
                    Size = new Size(450, 320),
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false,
                    MinimizeBox = false,
                    BackColor = Color.White
                };

                var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(20), RowCount = 4, ColumnCount = 1 };
                successForm.Controls.Add(layout);
                layout.Controls.Add(new Label { Text = "✅ Reserva Confirmada", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.Green, AutoSize = true, TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Fill }, 0, 0);
                layout.Controls.Add(new Label { Text = "Este es tu código de acceso:", Font = new Font("Segoe UI", 11), AutoSize = true, TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Fill }, 0, 1);

                var txtCodigo = new TextBox
                {
                    Text = codigoFinal,
                    Font = new Font("Consolas", 18, FontStyle.Bold),
                    TextAlign = HorizontalAlignment.Center,
                    Dock = DockStyle.Top,
                    ReadOnly = true,
                    BackColor = Color.WhiteSmoke,
                    BorderStyle = BorderStyle.None
                };
                layout.Controls.Add(txtCodigo, 0, 2);

                var pnlBtns = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, AutoSize = true };
                pnlBtns.Padding = new Padding(80, 10, 0, 0);
                var btnCopiar = new Button { Text = "📋 Copiar Código", Size = new Size(220, 45), BackColor = Color.Orange, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11, FontStyle.Bold), Cursor = Cursors.Hand };
                btnCopiar.Click += (s, args) => { if (!string.IsNullOrEmpty(txtCodigo.Text)) { Clipboard.SetText(txtCodigo.Text); MessageBox.Show("¡Copiado!"); } };
                var btnCerrar = new Button { Text = "Cerrar", Size = new Size(220, 35), Margin = new Padding(0, 10, 0, 0), Font = new Font("Segoe UI", 10), Cursor = Cursors.Hand };
                btnCerrar.Click += (s, args) => successForm.Close();

                pnlBtns.Controls.Add(btnCopiar);
                pnlBtns.Controls.Add(btnCerrar);
                layout.Controls.Add(pnlBtns, 0, 3);
                successForm.ShowDialog(this);
            }
        }

        private static List<AlojamientoOption> SeedOpciones()
        {
            return new List<AlojamientoOption>
            {
                new AlojamientoOption(
                    "HOT-001", "Hotel Aurora", "Toluca, Centro", AlojamientoTipo.Hotel,
                    1450, 4, "WiFi, desayuno, gym", new[] { "Sencilla", "Doble", "Suite" }
                ),
                new AlojamientoOption(
                    "DEP-001", "Depto Nova Centro", "Metepec, Zona Centro", AlojamientoTipo.Departamento,
                    980, 3, "Cocina, seguridad", Array.Empty<string>()
                ),
                new AlojamientoOption(
                    "CAS-001", "Casa Brisa", "Valle de Bravo", AlojamientoTipo.Casa,
                    2400, 8, "Vista al lago", Array.Empty<string>()
                ),
                new AlojamientoOption(
                    "HOT-002", "Hotel Lago Azul", "Ixtapan de la Sal", AlojamientoTipo.Hotel,
                    1320, 5, "Alberca, spa, WiFi", new[] { "Sencilla", "Doble", "Familiar" }
                )
            };
        }
    }
}