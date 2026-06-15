using ResidenciasNova.Data;
using ResidenciasNova.Domain;
using ResidenciasNova.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO.Ports;
using System.Windows.Forms;

namespace ResidenciasNova
{
    public partial class FormHuella : Form
    {
        private readonly HuellaRepository _huellaRepo;

        private DataGridView dgvInquilino;
        private NumericUpDown nudHuellaId;
        private Button btnGuardar;

        // Serial controls
        private ComboBox cmbPuertos;
        private Button btnConectar;
        private Label lblEstadoSerial;
        private Button btnEnrolar;

        public FormHuella()
        {
            InitializeComponent();

            _huellaRepo = new HuellaRepository(Database.ConnectionString);

            ConstruirInterfaz();
            CargarInquilinoSinHuella();

            // Suscripción a eventos seriales
            SerialService.Instance.ConnectionStatusChanged += OnConnectionStatusChanged;
            SerialService.Instance.DataReceived += OnSerialDataReceived;
            ActualizarEstadoVisual();
        }

        private void ConstruirInterfaz()
        {
            this.Text = "Registrar Huella en Huésped";
            this.StartPosition = FormStartPosition.CenterParent;
            this.ClientSize = new Size(800, 450); // Un poco más grande
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var lblTitulo = new Label
            {
                Text = "Asociar ID de huella del sensor AS608 a un huésped",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 40,
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblTitulo);

            // ============================================
            // Panel Izquierdo: Lista de huéspedes sin huella
            // ============================================
            dgvInquilino = new DataGridView
            {
                Location = new Point(20, 60),
                Size = new Size(400, 320),
                ReadOnly = true,
                AutoGenerateColumns = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };
            this.Controls.Add(dgvInquilino);

            // ============================================
            // Panel Derecho: Controles Serial y Enrolamiento
            // ============================================
            int xRight = 440;
            int yStart = 60;

            // --- Sección Conexión ---
            var grpSerial = new GroupBox
            {
                Text = "Conexión con Sensor (Arduino)",
                Location = new Point(xRight, yStart),
                Size = new Size(330, 80)
            };
            this.Controls.Add(grpSerial);

            var lblPort = new Label { Text = "Puerto:", Location = new Point(15, 25), AutoSize = true };
            grpSerial.Controls.Add(lblPort);

            cmbPuertos = new ComboBox
            {
                Location = new Point(65, 22),
                Width = 100,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbPuertos.Items.AddRange(SerialPort.GetPortNames());
            if (cmbPuertos.Items.Count > 0) cmbPuertos.SelectedIndex = 0;
            grpSerial.Controls.Add(cmbPuertos);

            btnConectar = new Button
            {
                Text = "Conectar",
                Location = new Point(180, 20),
                Size = new Size(80, 25)
            };
            btnConectar.Click += BtnConectar_Click;
            grpSerial.Controls.Add(btnConectar);

            lblEstadoSerial = new Label
            {
                Text = "Desconectado",
                Location = new Point(15, 55),
                AutoSize = true,
                ForeColor = Color.Red
            };
            grpSerial.Controls.Add(lblEstadoSerial);


            // --- Sección Enrolamiento Manual ---
            var grpEnrolar = new GroupBox
            {
                Text = "Enrolamiento y Asociación",
                Location = new Point(xRight, yStart + 90),
                Size = new Size(330, 230)
            };
            this.Controls.Add(grpEnrolar);

            var lblId = new Label { Text = "ID Huella (1-127):", Location = new Point(15, 30), AutoSize = true };
            grpEnrolar.Controls.Add(lblId);

            nudHuellaId = new NumericUpDown
            {
                Location = new Point(120, 28),
                Width = 80,
                Minimum = 1,
                Maximum = 127 // AS608 suele aguantar hasta 127 o más
            };
            grpEnrolar.Controls.Add(nudHuellaId);

            btnEnrolar = new Button
            {
                Text = "📡 Enrolar en Sensor",
                Location = new Point(210, 27),
                Size = new Size(110, 25),
                BackColor = Color.LightBlue
            };
            btnEnrolar.Click += BtnEnrolar_Click;
            grpEnrolar.Controls.Add(btnEnrolar);

            var lblInstrucc = new Label
            {
                Text = "Instrucciones:\n" +
                       "1. Conecta el Arduino.\n" +
                       "2. Elige un ID libre.\n" +
                       "3. Clic 'Enrolar en Sensor' y sigue las luces del sensor.\n" +
                       "4. Selecciona Huésped y clic 'Guardar Huella'.",
                Location = new Point(15, 70),
                Size = new Size(300, 80),
                Font = new Font("Segoe UI", 9, FontStyle.Italic)
            };
            grpEnrolar.Controls.Add(lblInstrucc);

            btnGuardar = new Button
            {
                Text = "💾 Guardar Asociación",
                Location = new Point(15, 170),
                Size = new Size(300, 40),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.LightGreen
            };
            btnGuardar.Click += BtnGuardar_Click;
            grpEnrolar.Controls.Add(btnGuardar);
        }

        private void ActualizarEstadoVisual()
        {
            if (SerialService.Instance.IsConnected)
            {
                lblEstadoSerial.Text = "Conectado: " + SerialService.Instance.CurrentPort;
                lblEstadoSerial.ForeColor = Color.Green;
                btnConectar.Text = "Desconectar";
            }
            else
            {
                lblEstadoSerial.Text = "Desconectado";
                lblEstadoSerial.ForeColor = Color.Red;
                btnConectar.Text = "Conectar";
            }
        }

        private void OnConnectionStatusChanged(string msg)
        {
            this.BeginInvoke(new Action(() =>
            {
                ActualizarEstadoVisual();
            }));
        }

        private void OnSerialDataReceived(string line)
        {
            // Aquí podríamos mostrar mensajes del Arduino tipo "Pon el dedo", "Quita el dedo", etc.
            this.BeginInvoke(new Action(() =>
            {
                if (line.Contains("ENROLL_OK"))
                {
                    MessageBox.Show("¡Enrolamiento exitoso en el sensor!", "Sensor", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (line.Contains("ENROLL_FAIL"))
                {
                    MessageBox.Show("Falló el enrolamiento. Intenta de nuevo.", "Sensor", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }));
        }

        // --- Botones ---

        private void BtnConectar_Click(object? sender, EventArgs e)
        {
            if (!SerialService.Instance.IsConnected)
            {
                if (cmbPuertos.SelectedItem == null) return;
                try
                {
                    SerialService.Instance.Connect(cmbPuertos.SelectedItem.ToString()!);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                SerialService.Instance.Disconnect();
            }
        }

        private void BtnEnrolar_Click(object? sender, EventArgs e)
        {
            if (!SerialService.Instance.IsConnected)
            {
                MessageBox.Show("Primero conecta el Arduino.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = (int)nudHuellaId.Value;
            // Enviamos comando al Arduino
            // Protocolo: ENROLL:<id>
            try
            {
                SerialService.Instance.SendCommand($"ENROLL:{id}");
                MessageBox.Show($"Comando enviado: ENROLL:{id}\nColoca el dedo en el sensor cuando se indique.",
                    "Enrolando", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error enviando comando: " + ex.Message);
            }
        }

        private void CargarInquilinoSinHuella()
        {
            try
            {
                List<Inquilino> lista = _huellaRepo.ObtenerInquilinoSinHuella();
                dgvInquilino.DataSource = lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar huéspedes:\n" + ex.Message);
            }
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (dgvInquilino.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un huésped.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int huellaId = (int)nudHuellaId.Value;
            var inq = dgvInquilino.CurrentRow.DataBoundItem as Inquilino;
            if (inq == null) return;

            try
            {
                _huellaRepo.AsociarHuellaAInquilino(inq.Id, huellaId);
                MessageBox.Show($"Huella ID {huellaId} asociada a {inq.NombreCompleto}.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarInquilinoSinHuella();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            SerialService.Instance.ConnectionStatusChanged -= OnConnectionStatusChanged;
            SerialService.Instance.DataReceived -= OnSerialDataReceived;
            base.OnFormClosing(e);
        }
    }
}
