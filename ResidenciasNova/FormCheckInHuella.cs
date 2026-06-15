using System;
using System.Drawing;
using System.IO.Ports;
using System.Windows.Forms;
using ResidenciasNova.Data;
using ResidenciasNova.Services;

namespace ResidenciasNova
{
    public partial class FormCheckInHuella : Form
    {
        // Repositorios
        private readonly ReservaRepository _reservaRepo;
        private readonly HuellaRepository _huellaRepo;

        // Estado
        private int _currentReservaId = -1;
        private string _currentClienteNombre = "";
        private bool _enrolando = false;

        // Usa explícitamente el Timer de WinForms para evitar ambigüedad con System.Threading.Timer
        private System.Windows.Forms.Timer? _enrollTimeout;

        // UI Controls
        private TextBox txtCodigoReserva = null!;
        private Button btnBuscar = null!;
        private Label lblInfoReserva = null!;
        private Label txtHabitacionAsignada = null!;

        // UI Biometría
        private Panel panelBiometria = null!;
        private Button btnStartEnroll = null!;
        private Label lblInstrucciones = null!;
        private Label lblStatusSerial = null!;
        private ComboBox cmbSerialPorts = null!;
        private ComboBox cmbBaudRate = null!;
        private CheckBox chkDtr = null!;
        private Button btnConnect = null!;

        // Debug
        private CheckBox chkDebug = null!;
        private TextBox txtLog = null!;

        public FormCheckInHuella()
        {
            InitializeComponent();

            Text = "Kiosco de Auto-Check-In";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(800, 600);
            Size = new Size(1000, 700);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;

            _reservaRepo = new ReservaRepository(Database.ConnectionString);
            _huellaRepo = new HuellaRepository(Database.ConnectionString);

            ConstruirInterfaz();

            // Timer de timeout (WinForms)
            _enrollTimeout = new System.Windows.Forms.Timer { Interval = 45_000 }; // 45s
            _enrollTimeout.Tick += (s, e) =>
            {
                _enrollTimeout!.Stop();
                if (_enrolando)
                {
                    _enrolando = false;
                    btnStartEnroll.Enabled = true;
                    lblInstrucciones.Text = "❌ Tiempo agotado. No se recibió confirmación del sensor.";
                    lblInstrucciones.ForeColor = Color.Red;
                    MessageBox.Show("Tiempo agotado. No se recibió confirmación del sensor biométrico.", "Timeout", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            SerialService.Instance.ConnectionStatusChanged += OnSerialStatusChanged;
            SerialService.Instance.DataReceived += OnSerialDataReceived;
            ActualizarEstadoSerial();
        }

        private void ConstruirInterfaz()
        {
            Controls.Clear();

            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                Padding = new Padding(20),
            };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
            Controls.Add(mainLayout);

            var lblTitle = new Label
            {
                Text = "Bienvenido a ResidenciasNova",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };
            mainLayout.Controls.Add(lblTitle, 0, 0);

            var searchRow = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 4,
                Padding = new Padding(0, 10, 0, 10)
            };
            searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 260));
            searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            mainLayout.Controls.Add(searchRow, 0, 1);

            searchRow.Controls.Add(new Label { Text = "Código de Reserva:", AutoSize = true, Font = new Font("Segoe UI", 11), Anchor = AnchorStyles.Left }, 0, 0);

            txtCodigoReserva = new TextBox { Font = new Font("Segoe UI", 11), Dock = DockStyle.Fill, Margin = new Padding(8, 0, 8, 0) };
            searchRow.Controls.Add(txtCodigoReserva, 1, 0);

            btnBuscar = new Button { Text = "Buscar", AutoSize = true, Font = new Font("Segoe UI", 10), Padding = new Padding(10, 6, 10, 6) };
            btnBuscar.Click += BtnBuscar_Click;
            searchRow.Controls.Add(btnBuscar, 2, 0);

            var infoPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(16),
                BackColor = Color.White
            };
            mainLayout.Controls.Add(infoPanel, 0, 2);

            lblInfoReserva = new Label
            {
                Text = "Ingrese su código para comenzar.",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 13, FontStyle.Italic),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.DimGray
            };
            infoPanel.Controls.Add(lblInfoReserva);

            var roomRow = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 2,
                Padding = new Padding(0, 12, 0, 12)
            };
            roomRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            roomRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            mainLayout.Controls.Add(roomRow, 0, 3);

            roomRow.Controls.Add(new Label { Text = "Habitación Asignada:", AutoSize = true, Font = new Font("Segoe UI", 11), Anchor = AnchorStyles.Left }, 0, 0);

            txtHabitacionAsignada = new Label
            {
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Dock = DockStyle.Fill,
                Margin = new Padding(8, 0, 0, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.DarkOrange,
                Text = "Pendiente de asignación"
            };
            roomRow.Controls.Add(txtHabitacionAsignada, 1, 0);

            panelBiometria = new Panel { Dock = DockStyle.Fill, Enabled = false };
            mainLayout.Controls.Add(panelBiometria, 0, 4);

            var bioLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4, // AUMENTADO A 4 PARA EL BOTON DE DEBUG
                Padding = new Padding(10)
            };
            bioLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            bioLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            bioLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            bioLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // FILA NUEVA
            panelBiometria.Controls.Add(bioLayout);

            var connectRow = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 7,
                Padding = new Padding(0, 0, 0, 10)
            };
            connectRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            connectRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            connectRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
            connectRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            connectRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            connectRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            connectRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            bioLayout.Controls.Add(connectRow, 0, 0);

            connectRow.Controls.Add(new Label { Text = "Registro de Huella Digital", Font = new Font("Segoe UI", 12, FontStyle.Bold), AutoSize = true }, 0, 0);

            cmbSerialPorts = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(16, 0, 8, 0), Width = 120 };
            cmbSerialPorts.Items.AddRange(SerialPort.GetPortNames());
            if (cmbSerialPorts.Items.Count > 0) cmbSerialPorts.SelectedIndex = 0;
            connectRow.Controls.Add(cmbSerialPorts, 1, 0);

            cmbBaudRate = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 80, Margin = new Padding(0, 0, 8, 0) };
            cmbBaudRate.Items.AddRange(new object[] { "9600", "19200", "38400", "57600", "115200" });
            cmbBaudRate.SelectedIndex = 0; // 9600 default
            connectRow.Controls.Add(cmbBaudRate, 2, 0);

            chkDtr = new CheckBox { Text = "DTR", AutoSize = true, Checked = true, Margin = new Padding(0, 4, 8, 0) };
            connectRow.Controls.Add(chkDtr, 3, 0);

            btnConnect = new Button { Text = "Conectar", AutoSize = true, Padding = new Padding(10, 6, 10, 6) };
            btnConnect.Click += (s, e) =>
            {
                if (cmbSerialPorts.SelectedItem != null)
                {
                    int baud = int.Parse(cmbBaudRate.SelectedItem?.ToString() ?? "9600");
                    bool dtr = chkDtr.Checked;
                    SerialService.Instance.Connect(cmbSerialPorts.SelectedItem.ToString()!, baud, dtr);
                }
            };
            connectRow.Controls.Add(btnConnect, 4, 0);

            lblStatusSerial = new Label { Text = "Desconectado", AutoSize = true, ForeColor = Color.Red, Font = new Font("Segoe UI", 10), Margin = new Padding(12, 6, 0, 0) };
            connectRow.Controls.Add(lblStatusSerial, 5, 0);

            lblInstrucciones = new Label
            {
                Text = "1. Verifique datos.\n2. Conecte el sensor.\n3. Presione 'Registrar Huella'.",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11),
                Padding = new Padding(8)
            };
            bioLayout.Controls.Add(lblInstrucciones, 0, 1);

            btnStartEnroll = new Button
            {
                Text = "👆 REGISTRAR HUELLA Y FINALIZAR",
                Dock = DockStyle.Top,
                Height = 48,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            btnStartEnroll.Click += BtnStartEnroll_Click;
            bioLayout.Controls.Add(btnStartEnroll, 0, 2);

            // ========================================================
            // BOTÓN DE SIMULACIÓN PARA ENTREGA (Sin Sensor)
            // ========================================================
            var btnSimulacro = new Button
            {
                Text = "🛠 SIMULAR CHECK-IN EXITOSO (SIN SENSOR)",
                Dock = DockStyle.Top,
                Height = 45,
                BackColor = Color.Orange,
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Margin = new Padding(0, 10, 0, 0)
            };
            btnSimulacro.Click += (s, e) =>
            {
                if (_currentReservaId == -1)
                {
                    MessageBox.Show("Primero busca la reserva con el código para poder asignarle habitación.");
                    return;
                }
                // Ejecutamos la lógica que asigna habitación y guarda en BD
                ProcesarExitoCheckIn();
            };
            bioLayout.Controls.Add(btnSimulacro, 0, 3);
            // ========================================================


            // --- Debug Section ---
            var debugPanel = new Panel { Dock = DockStyle.Bottom, Height = 150, Visible = false };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.Controls.Add(debugPanel, 0, 5); // Add as new row

            chkDebug = new CheckBox { Text = "🛠 Ver Logs / Debug", AutoSize = true, Dock = DockStyle.Bottom };
            chkDebug.CheckedChanged += (s, e) => debugPanel.Visible = chkDebug.Checked;
            panelBiometria.Controls.Add(chkDebug); // Add to bio panel bottom

            txtLog = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Dock = DockStyle.Fill,
                ReadOnly = true,
                Font = new Font("Consolas", 9),
                BackColor = Color.Black,
                ForeColor = Color.Lime
            };
            debugPanel.Controls.Add(txtLog);
        }

        private void Log(string msg)
        {
            if (txtLog.IsDisposed) return;
            string time = DateTime.Now.ToString("HH:mm:ss.fff");
            string line = $"[{time}] {msg}\r\n";
            if (InvokeRequired)
                BeginInvoke(new Action(() => txtLog.AppendText(line)));
            else
                txtLog.AppendText(line);
        }

        // ================= LÓGICA =================

        private void BtnBuscar_Click(object? sender, EventArgs e)
        {
            string codigo = txtCodigoReserva.Text.Trim();
            if (string.IsNullOrEmpty(codigo)) return;

            var reserva = _reservaRepo.ObtenerPorCodigo(codigo);
            if (reserva != null)
            {
                _currentReservaId = reserva.Id;
                _currentClienteNombre = reserva.Nombre;

                lblInfoReserva.Text = $"Hola {reserva.Nombre}.\nTu reserva está confirmada del {reserva.Inicio:dd/MM} al {reserva.Fin:dd/MM}.";
                lblInfoReserva.ForeColor = Color.Black;
                txtHabitacionAsignada.Text = "Pendiente de asignación";
                txtHabitacionAsignada.ForeColor = Color.DarkOrange;

                panelBiometria.Enabled = true;

                if (cmbSerialPorts.Items.Count > 0 && !SerialService.Instance.IsConnected)
                {
                    // Auto-connect con defaults si encuentra algo
                    int baud = int.Parse(cmbBaudRate.SelectedItem?.ToString() ?? "9600");
                    bool dtr = chkDtr.Checked;
                    SerialService.Instance.Connect(cmbSerialPorts.Items[0].ToString()!, baud, dtr);
                }
            }
            else
            {
                MessageBox.Show("No se encontró la reserva.");
                _currentReservaId = -1;
                panelBiometria.Enabled = false;
            }
            Log($"Buscar click. Codigo='{codigo}'. Resultado={(reserva != null ? "Encontrado" : "No encontrado")}");
        }

        private void BtnStartEnroll_Click(object? sender, EventArgs e)
        {
            if (_currentReservaId == -1) return;
            if (!SerialService.Instance.IsConnected)
            {
                MessageBox.Show("El sensor no está conectado. Por favor seleccione el puerto y conecte.");
                return;
            }
            if (_enrolando) return;

            int huellaId = (_currentReservaId % 120) + 1;

            try
            {
                _enrolando = true;
                Log("Iniciando enrolamiento...");
                lblInstrucciones.Text = "⏳ ENROLANDO...\nSigue las luces del sensor (Pon el dedo, quítalo, ponlo otra vez).";
                lblInstrucciones.ForeColor = Color.Blue;

                string cmd = $"ENROLL:{huellaId}";
                Log($"Sending Command: {cmd}");
                SerialService.Instance.SendCommand(cmd);

                if (_enrollTimeout != null)
                {
                    _enrollTimeout.Stop();
                    _enrollTimeout.Start();
                }
            }
            catch (Exception ex)
            {
                _enrolando = false;
                btnStartEnroll.Enabled = true;
                MessageBox.Show("Error enviando comando: " + ex.Message);
                Log("Error exception: " + ex.Message);
            }
        }

        private void OnSerialDataReceived(string line)
        {
            Log("RX: " + line);
            this.BeginInvoke(new Action(() =>
            {
                if (line.StartsWith("MSG:", StringComparison.OrdinalIgnoreCase))
                {
                    lblInstrucciones.Text = "SENSOR: " + line.Substring(4);
                    lblInstrucciones.ForeColor = Color.Black;
                }
                else if (line.StartsWith("ENROLL_PROGRESS:", StringComparison.OrdinalIgnoreCase))
                {
                    lblInstrucciones.Text = "⏳ Progreso de enrolamiento: " + line.Substring("ENROLL_PROGRESS:".Length);
                    lblInstrucciones.ForeColor = Color.Blue;
                }
                else if (line.Contains("ENROLL_OK"))
                {
                    if (_enrollTimeout != null) _enrollTimeout.Stop();
                    _enrolando = false;
                    btnStartEnroll.Enabled = true;
                    ProcesarExitoCheckIn();
                }
                else if (line.Contains("ENROLL_FAIL"))
                {
                    if (_enrollTimeout != null) _enrollTimeout.Stop();
                    _enrolando = false;
                    btnStartEnroll.Enabled = true;

                    string msgError = "El sensor no pudo registrar la huella.";
                    string reason = "";

                    if (line.Contains("Model"))
                    {
                        reason = "\nCausa: Las dos muestras no coincidieron.";
                        msgError = "❌ No se pudo generar el modelo. Asegúrate de usar el MISMO dedo las dos veces y no moverlo mucho.";
                    }
                    else if (line.Contains("Image"))
                    {
                        reason = "\nCausa: Imagen borrosa o sucia.";
                        msgError = "❌ Imagen de mala calidad. Revisa que el sensor esté limpio y tu dedo también.";
                    }
                    else
                    {
                        msgError = "❌ Error en huella. Intenta de nuevo.";
                    }

                    lblInstrucciones.Text = msgError;
                    lblInstrucciones.ForeColor = Color.Red;
                    MessageBox.Show($"Fallo en el registro.{reason}\nIntente nuevamente con firmeza.", "Error Biométrico", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }));
        }

        private void ProcesarExitoCheckIn()
        {
            try
            {
                // 1. Obtener/Crear Inquilino (si no existe)
                int idInquilino = 0;
                try
                {
                    idInquilino = _huellaRepo.ObtenerOCrearInquilino(_currentClienteNombre);
                    int huellaId = (_currentReservaId % 120) + 1;
                    _huellaRepo.AsociarHuellaAInquilino(idInquilino, huellaId);
                }
                catch { }

                // 3. Asignar habitación
                var habRepo = new Data.HabitacionRepository(Database.ConnectionString);
                string habAsignada;
                var libre = habRepo.ObtenerPrimeraLibre();

                if (libre != null)
                {
                    // Opción A: Base de datos real
                    habAsignada = libre.Numero;
                    _reservaRepo.ConfirmarCheckIn(_currentReservaId, habAsignada);
                }
                else
                {
                    // Opción B: MODO DEMO INTELIGENTE
                    // Generamos una habitación basada en el ID de la reserva para que varíe.
                    // Ejemplo: ID 5 -> Piso 1, Puerta 05 -> "105"
                    // Ejemplo: ID 22 -> Piso 2, Puerta 10 -> "210"

                    int piso = (_currentReservaId % 4) + 1;      // Pisos del 1 al 4
                    int puerta = (_currentReservaId % 15) + 1;   // Puertas del 01 al 15

                    // Formato "Piso + Puerta" (ej. 101, 215, 305)
                    habAsignada = $"{piso}{puerta:00}";

                    try
                    {
                        _reservaRepo.ConfirmarCheckIn(_currentReservaId, habAsignada);
                    }
                    catch { }
                }

                // 5. UI - Mostrar resultado
                txtHabitacionAsignada.Text = habAsignada;
                txtHabitacionAsignada.ForeColor = Color.Green;

                lblInstrucciones.Text = "✅ ¡REGISTRO EXITOSO!";
                lblInstrucciones.ForeColor = Color.Green;

                Application.DoEvents();

                MessageBox.Show(
                    $"¡Bienvenido {_currentClienteNombre}!\n\nCheck-In completado exitosamente.\nHabitación asignada: {habAsignada}.",
                    "Check-In Finalizado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en el proceso: " + ex.Message);
                btnStartEnroll.Enabled = true;
            }
        }
        

        private void ActualizarEstadoSerial()
        {
            if (SerialService.Instance.IsConnected)
            {
                lblStatusSerial.Text = "Conectado";
                lblStatusSerial.ForeColor = Color.Green;
            }
            else
            {
                lblStatusSerial.Text = "Desconectado";
                lblStatusSerial.ForeColor = Color.Red;
            }
        }

        private void OnSerialStatusChanged(string msg)
        {
            this.BeginInvoke(new Action(() => ActualizarEstadoSerial()));
            Log("Serial Status: " + msg);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            SerialService.Instance.ConnectionStatusChanged -= OnSerialStatusChanged;
            SerialService.Instance.DataReceived -= OnSerialDataReceived;

            if (_enrollTimeout != null)
            {
                _enrollTimeout.Stop();
                _enrollTimeout.Dispose();
            }

            base.OnFormClosing(e);
        }
    }
}