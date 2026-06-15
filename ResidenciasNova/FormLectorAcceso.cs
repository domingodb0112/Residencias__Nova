using System;
using System.Drawing;
using System.IO.Ports;
using System.Windows.Forms;

using ResidenciasNova.Data;
using ResidenciasNova.Domain;
using ResidenciasNova.Services;

namespace ResidenciasNova
{
    public partial class FormLectorAcceso : Form
    {
        // UI Controls
        private Label lblTitulo = null!;
        private Label lblMensaje = null!;
        private Panel panelConfig = null!;
        private Button btnToggleConfig = null!;

        // Config Controls
        private ComboBox cmbPuertos = null!;
        private ComboBox cmbBaudRate = null!;
        private CheckBox chkDtr = null!;
        private CheckBox chkDebug = null!; // New
        private TextBox txtLog = null!;    // New
        private Button btnSimularFallo = null!; // Debug only
        private Button btnConectar = null!;
        private Label lblEstado = null!;

        // Logic
        private readonly HuellaRepository _huellaRepo;
        private readonly AccesoRepository _accesoRepo;
        private int _intentosFallidos = 0;
        private bool _bloqueado = false; // Flag de bloqueo
        private Panel panelBotonesBloqueo = null!;
        private Button btnReintentar = null!;
        private Button btnCerrarBloqueo = null!;
        private System.Windows.Forms.Timer _resetMessageTimer = null!;

        public FormLectorAcceso()
        {
            InitializeComponent();

            _huellaRepo = new HuellaRepository(Database.ConnectionString);
            _accesoRepo = new AccesoRepository(Database.ConnectionString);

            ConstruirInterfaz();

            // Timer para borrar mensajes de éxito/error después de unos segundos
            _resetMessageTimer = new System.Windows.Forms.Timer { Interval = 4000 };
            _resetMessageTimer.Tick += (s, e) => ResetUI();

            SerialService.Instance.DataReceived += OnSerialDataReceived;
            SerialService.Instance.ConnectionStatusChanged += OnConnectionStatusChanged;
            ActualizarEstadoVisual();
        }

        private void ConstruirInterfaz()
        {
            this.Text = "Control de Acceso - ResidenciasNova";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
            this.FormBorderStyle = FormBorderStyle.Sizable;

            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                ColumnCount = 1,
                Padding = new Padding(20)
            };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 20)); // Titulo
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 60)); // Mensaje central
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 20)); // Config toggle
            this.Controls.Add(mainLayout);

            // 1. Título
            lblTitulo = new Label
            {
                Text = "Bienvenido a ResidenciasNova",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(64, 64, 64)
            };
            mainLayout.Controls.Add(lblTitulo, 0, 0);

            // 2. Mensaje Central
            // 2. Mensaje Central + Panel de Botones
            // Usamos un Panel contenedor en la celda 1 para tener el Label y los Botones
            var panelCentral = new Panel { Dock = DockStyle.Fill };
            mainLayout.Controls.Add(panelCentral, 0, 1);

            lblMensaje = new Label
            {
                Text = "Coloque su huella en el sensor",
                Font = new Font("Segoe UI", 32, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                ForeColor = Color.DimGray,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            panelCentral.Controls.Add(lblMensaje);

            // Panel de botones para cuando se bloquea (oculto por defecto)
            panelBotonesBloqueo = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                Visible = false,
                BackColor = Color.WhiteSmoke
            };
            panelCentral.Controls.Add(panelBotonesBloqueo);
            panelBotonesBloqueo.BringToFront(); // asegurar que está encima si fuera necesario, aunque Dock.Bottom lo pone abajo.

            // Botón Reintentar
            btnReintentar = new Button
            {
                Text = "Reintentar",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Width = 150,
                Height = 40,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnReintentar.Location = new Point(220, 10); // Posición aproximada centrada (se ajustará con Resize si queremos perfecion)
                                                         // Simplemente lo pondremos a la izquierda o derecha del centro
            btnReintentar.Click += BtnReintentar_Click;
            panelBotonesBloqueo.Controls.Add(btnReintentar);

            // Botón Cerrar
            btnCerrarBloqueo = new Button
            {
                Text = "Cerrar",
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                Width = 120,
                Height = 40,
                BackColor = Color.IndianRed,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCerrarBloqueo.Location = new Point(400, 10);
            btnCerrarBloqueo.Click += (s, e) => this.Close();
            panelBotonesBloqueo.Controls.Add(btnCerrarBloqueo);

            // Centrar botones simple
            panelBotonesBloqueo.Resize += (s, e) =>
            {
                int totalW = btnReintentar.Width + 20 + btnCerrarBloqueo.Width;
                int startX = (panelBotonesBloqueo.Width - totalW) / 2;
                btnReintentar.Location = new Point(startX, 10);
                btnCerrarBloqueo.Location = new Point(startX + btnReintentar.Width + 20, 10);
            };

            // 3. Footer / Config
            var footerPanel = new Panel { Dock = DockStyle.Fill };
            mainLayout.Controls.Add(footerPanel, 0, 2);

            btnToggleConfig = new Button
            {
                Text = "⚙ Configuración",
                Location = new Point(0, 10),
                AutoSize = true,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat
            };
            btnToggleConfig.FlatAppearance.BorderSize = 0;
            btnToggleConfig.Click += (s, e) => panelConfig.Visible = !panelConfig.Visible;
            footerPanel.Controls.Add(btnToggleConfig);

            // Panel de Configuración (Oculto por defecto)
            panelConfig = new Panel
            {
                Location = new Point(0, 45),
                Size = new Size(700, 60),
                Visible = false,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };
            footerPanel.Controls.Add(panelConfig);

            // Controles de Config
            var flowConfig = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10), AutoSize = true };
            panelConfig.Controls.Add(flowConfig);

            flowConfig.Controls.Add(new Label { Text = "Puerto:", AutoSize = true, Padding = new Padding(0, 6, 0, 0) });

            cmbPuertos = new ComboBox { Width = 100, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPuertos.Items.AddRange(SerialPort.GetPortNames());
            if (cmbPuertos.Items.Count > 0) cmbPuertos.SelectedIndex = 0;
            flowConfig.Controls.Add(cmbPuertos);

            flowConfig.Controls.Add(new Label { Text = "Baud:", AutoSize = true, Padding = new Padding(10, 6, 0, 0) });

            cmbBaudRate = new ComboBox { Width = 80, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbBaudRate.Items.AddRange(new object[] { "9600", "19200", "38400", "57600", "115200" });
            cmbBaudRate.SelectedIndex = 0; // 9600 default
            flowConfig.Controls.Add(cmbBaudRate);

            chkDtr = new CheckBox { Text = "DTR", Checked = true, AutoSize = true, Padding = new Padding(10, 3, 0, 0) };
            flowConfig.Controls.Add(chkDtr);

            chkDebug = new CheckBox { Text = "Debug", AutoSize = true, Padding = new Padding(10, 3, 0, 0) };
            chkDebug.CheckedChanged += (s, e) => txtLog.Visible = chkDebug.Checked;
            flowConfig.Controls.Add(chkDebug);

            // Debug Button: Simular Fallo
            btnSimularFallo = new Button { Text = "Simular Fallo", AutoSize = true, BackColor = Color.LightYellow };
            btnSimularFallo.Click += (s, e) => ProcesarFallo(); // Llama directamente
            flowConfig.Controls.Add(btnSimularFallo);

            btnConectar = new Button { Text = "Conectar", Width = 100, BackColor = Color.LightGray };
            btnConectar.Click += BtnConectar_Click;
            flowConfig.Controls.Add(btnConectar);

            lblEstado = new Label { Text = "Desconectado", AutoSize = true, Padding = new Padding(10, 6, 0, 0), ForeColor = Color.Red };
            flowConfig.Controls.Add(lblEstado);

            // Debug Log (Hidden by default, overlay or docked)
            txtLog = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Visible = false,
                Height = 100,
                Dock = DockStyle.Top, // Put it at the top of the footer or adjust layout
                ReadOnly = true,
                BackColor = Color.Black,
                ForeColor = Color.Lime,
                Font = new Font("Consolas", 8)
            };
            // Add to main layout row 2 (Footer) before the button panel or just obscure logic.
            // Using a separate panel for log might be cleaner but let's just add it to footerPanel
            txtLog.Parent = footerPanel;
            txtLog.BringToFront();
            txtLog.Dock = DockStyle.Bottom; // Dock to bottom of footer
        }

        private void ResetUI()
        {
            if (_intentosFallidos >= 3) return; // Si está bloqueado, no resetea automático hasta intervención o timeout largo?
                                                // El requisito dice "contacte al casero", pero para no bloquear el soft para siempre
                                                // podríamos dejarlo así o requerir reinicio. 
                                                // Por usabilidad, reseteamos el mensaje pero mantenemos el contador interno o lo reseteamos tras un tiempo largo.
                                                // Para este MVP, si pasan 4s, volvemos a "Coloque huella"

            _resetMessageTimer.Stop();
            lblMensaje.Text = "Coloque su huella en el sensor";
            lblMensaje.ForeColor = Color.DimGray;
            lblMensaje.BackColor = Color.White;
        }

        // ======================
        //  Lógica de Negocio
        // ======================

        private void OnSerialDataReceived(string line)
        {
            this.BeginInvoke(new Action(() =>
            {
                Log("RX: " + line); // Log everything

                if (_bloqueado) return; // Ignorar lecturas si está bloqueado

                if (line.StartsWith("FINGER:", StringComparison.OrdinalIgnoreCase))
                {
                    string idStr = line.Substring(7).Trim();
                    if (int.TryParse(idStr, out int id))
                    {
                        ProcesarAcceso(id);
                    }
                }
                else if (line.Contains("Did not find match"))
                {
                    // Algunos sensores mandan esto si no encuentran match interno
                    ProcesarFallo();
                }
            }));
        }

        private void ProcesarAcceso(int huellaId)
        {
            try
            {
                Log($"Procesando Huella ID: {huellaId}...");
                var inquilino = _huellaRepo.ObtenerInquilinoPorHuella(huellaId);

                if (inquilino != null)
                {
                    Log($"Huella reconocida: {inquilino.Nombre}");
                    // Éxito - Reseteamos contador
                    _intentosFallidos = 0;
                    lblMensaje.Text = $"✅ Acceso Permitido\nBienvenido, {inquilino.Nombre}.";
                    lblMensaje.ForeColor = Color.Green;
                    lblMensaje.BackColor = Color.FromArgb(230, 255, 230);
                    panelBotonesBloqueo.Visible = false; // Asegurar oculto

                    try
                    {
                        _accesoRepo.RegistrarAcceso(DateTime.Now, huellaId, "PERMITIDO", $"Inquilino: {inquilino.NombreCompleto}");
                        Log("Acceso registrado en BD OK.");
                    }
                    catch (Exception exDB)
                    {
                        Log("ERROR escribiendo en BD (Acceso): " + exDB.Message);
                    }
                }
                else
                {
                    Log("Huella no asociada a inquilino.");
                    ProcesarFallo();
                    return; // ProcesarFallo handles timer
                }
            }
            catch (Exception ex)
            {
                Log("ERROR CRÍTICO en ProcesarAcceso: " + ex.Message);
                lblMensaje.Text = "⚠ Error de Sistema";
                lblMensaje.ForeColor = Color.Orange;
            }
            finally
            {
                // Ensure timer always restarts if we had success or handled error
                if (_intentosFallidos < 3) RestartTimer();
                // If lockout, ProcessFallo handled it
            }
        }

        private void ProcesarFallo()
        {
            try
            {
                _intentosFallidos++;
                Log($"Fallo procesado. Intentos fallidos: {_intentosFallidos}");

                try
                {
                    _accesoRepo.RegistrarAcceso(DateTime.Now, -1, "DENEGADO", "Huella no reconocida / Fallo");
                    Log("Fallo registrado en BD OK.");
                }
                catch (Exception exDB)
                {
                    Log("ERROR escribiendo en BD (Fallo): " + exDB.Message);
                }

                if (_intentosFallidos >= 3)
                {
                    _bloqueado = true;
                    // Mostramos mensaje específico
                    lblMensaje.Text = "Obtener ayuda del administrador";
                    lblMensaje.ForeColor = Color.White;
                    lblMensaje.BackColor = Color.Red;

                    // Mostrar botones
                    panelBotonesBloqueo.Visible = true;

                    Log("ESTADO: BLOQUEADO (3 fallos). Esperando acción usuario.");

                    // NO reiniciamos el timer. Se queda fijo hasta dar clic en botones.
                    _resetMessageTimer.Stop();
                }
                else
                {
                    lblMensaje.Text = $"❌ Acceso Denegado\nVuelva a intentar. ({_intentosFallidos}/3)";
                    lblMensaje.ForeColor = Color.OrangeRed;
                    lblMensaje.BackColor = Color.White;
                    panelBotonesBloqueo.Visible = false;
                    RestartTimer();
                }
            }
            catch (Exception ex)
            {
                Log("ERROR CRÍTICO en ProcesarFallo: " + ex.Message);
            }
        }

        private void RestartTimer()
        {
            _resetMessageTimer.Stop();
            _resetMessageTimer.Start();
        }

        private void BtnReintentar_Click(object? sender, EventArgs e)
        {
            _bloqueado = false;
            _intentosFallidos = 0;
            panelBotonesBloqueo.Visible = false;
            ResetUI();
            Log("Usuario solicitó REINTENTAR. Bloqueo levantado.");
        }

        // ======================
        //  Conectividad
        // ======================

        private void BtnConectar_Click(object? sender, EventArgs e)
        {
            if (!SerialService.Instance.IsConnected)
            {
                if (cmbPuertos.SelectedItem == null) return;
                try
                {
                    int baud = int.Parse(cmbBaudRate.SelectedItem?.ToString() ?? "9600");
                    bool dtr = chkDtr.Checked;
                    SerialService.Instance.Connect(cmbPuertos.SelectedItem.ToString()!, baud, dtr);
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

        private void ActualizarEstadoVisual()
        {
            if (SerialService.Instance.IsConnected)
            {
                lblEstado.Text = $"Conectado a {SerialService.Instance.CurrentPort}";
                lblEstado.ForeColor = Color.Green;
                btnConectar.Text = "Desconectar";
            }
            else
            {
                lblEstado.Text = "Desconectado";
                lblEstado.ForeColor = Color.Red;
                btnConectar.Text = "Conectar";
            }
        }

        private void OnConnectionStatusChanged(string msg)
        {
            if (IsDisposed) return;
            this.BeginInvoke(new Action(() =>
            {
                ActualizarEstadoVisual();
                Log("STATUS: " + msg);
            }));
        }

        private void Log(string msg)
        {
            if (txtLog != null && !txtLog.IsDisposed)
            {
                txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}\r\n");
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            SerialService.Instance.DataReceived -= OnSerialDataReceived;
            SerialService.Instance.ConnectionStatusChanged -= OnConnectionStatusChanged;
            base.OnFormClosing(e);
        }
    }
}
