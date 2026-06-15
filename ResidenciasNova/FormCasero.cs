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
    public partial class FormCasero : Form
    {
        // ===== UI =====
        private TableLayoutPanel _root = null!;
        private Label _lblTitulo = null!;
        private Label _lblDescripcion = null!;

        private ComboBox _cboBuscarPor = null!;
        private TextBox _txtBuscar = null!;
        private Button _btnBuscar = null!;

        private DataGridView _dgv = null!;
        private Button _btnRefrescar = null!;
        private Button _btnModificar = null!;
        private Button _btnCerrar = null!;

        // ===== DATA =====
        private readonly BindingSource _bs = new BindingSource();
        private List<InquilinoRow> _dataAll = new List<InquilinoRow>();
        private BindingList<InquilinoRow> _dataView = new BindingList<InquilinoRow>();

        public FormCasero()
        {
            InitializeComponent();

            Text = "Casero - Panel de inquilinos";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(950, 560);

            ConstruirInterfaz();
            CargarDatosReales();
            AplicarDataSource(_dataAll);
        }

        private void ConstruirInterfaz()
        {
            Controls.Clear();

            _root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(16),
            };
            _root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            _root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            _root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            _root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Controls.Add(_root);

            var header = new Panel { Dock = DockStyle.Top, AutoSize = true };
            _lblTitulo = new Label
            {
                Text = "Panel del casero",
                Dock = DockStyle.Top,
                Height = 52,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
            };

            _lblDescripcion = new Label
            {
                Text = "Aquí el casero podrá visualizar a los inquilinos, su habitación y estado.",
                Dock = DockStyle.Top,
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                Padding = new Padding(6, 6, 6, 12),
                MaximumSize = new Size(1000, 0)
            };

            header.Controls.Add(_lblDescripcion);
            header.Controls.Add(_lblTitulo);
            _root.Controls.Add(header, 0, 0);

            var buscarRow = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 4,
                AutoSize = true,
                Padding = new Padding(0, 6, 0, 10),
            };
            buscarRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            buscarRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200));
            buscarRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            buscarRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));

            var lblBuscarPor = new Label
            {
                Text = "Buscar por:",
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                Margin = new Padding(0, 6, 10, 0),
            };

            _cboBuscarPor = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                Margin = new Padding(0, 2, 10, 0),
                Dock = DockStyle.Fill
            };
            _cboBuscarPor.Items.AddRange(new object[] { "ID", "Nombre", "Habitación" });
            _cboBuscarPor.SelectedIndex = 1;

            _txtBuscar = new TextBox
            {
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 2, 10, 0),
            };
            _txtBuscar.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    Buscar();
                }
            };

            _btnBuscar = new Button
            {
                Text = "Buscar",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                Margin = new Padding(0, 2, 0, 0),
            };
            _btnBuscar.Click += (s, e) => Buscar();

            buscarRow.Controls.Add(lblBuscarPor, 0, 0);
            buscarRow.Controls.Add(_cboBuscarPor, 1, 0);
            buscarRow.Controls.Add(_txtBuscar, 2, 0);
            buscarRow.Controls.Add(_btnBuscar, 3, 0);

            _root.Controls.Add(buscarRow, 0, 1);

            _dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoGenerateColumns = false,
                RowHeadersVisible = false,
            };

            _dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID", DataPropertyName = nameof(InquilinoRow.Id), Width = 50 });
            _dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Código", DataPropertyName = nameof(InquilinoRow.Codigo), Width = 150 });
            _dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nombre", DataPropertyName = nameof(InquilinoRow.Nombre), AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            _dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Habitación", DataPropertyName = nameof(InquilinoRow.Habitacion), Width = 90 });
            _dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estatus", DataPropertyName = nameof(InquilinoRow.Estatus), Width = 100 });
            _dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Inicio", DataPropertyName = nameof(InquilinoRow.InicioTxt), Width = 90 });
            _dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Fin", DataPropertyName = nameof(InquilinoRow.FinTxt), Width = 90 });

            var gridWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 0, 8) };
            gridWrap.Controls.Add(_dgv);
            _root.Controls.Add(gridWrap, 0, 2);

            var bottom = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                ColumnCount = 3,
                AutoSize = true,
                Padding = new Padding(0, 8, 0, 0),
            };
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));

            _btnRefrescar = new Button
            {
                Text = "Refrescar",
                Anchor = AnchorStyles.Left,
                AutoSize = true,
                Padding = new Padding(14, 6, 14, 6),
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
            };
            _btnRefrescar.Click += (s, e) =>
            {
                CargarDatosReales();
                AplicarDataSource(_dataAll);
            };

            _btnModificar = new Button
            {
                Text = "Modificar selección",
                Anchor = AnchorStyles.None,
                AutoSize = true,
                Padding = new Padding(18, 6, 18, 6),
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
            };
            _btnModificar.Click += BtnModificarSeleccion_Click;

            _btnCerrar = new Button
            {
                Text = "Cerrar",
                Anchor = AnchorStyles.Right,
                AutoSize = true,
                Padding = new Padding(18, 6, 18, 6),
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
            };
            _btnCerrar.Click += (s, e) => Close();

            bottom.Controls.Add(_btnRefrescar, 0, 0);
            bottom.Controls.Add(_btnModificar, 1, 0);
            bottom.Controls.Add(_btnCerrar, 2, 0);

            _root.Controls.Add(bottom, 0, 3);
        }

        // =======================
        //   DATA / SEARCH
        // =======================
        private void CargarDatosReales()
        {
            try
            {
                var repo = new Data.ReservaRepository(ResidenciasNova.Database.ConnectionString);
                repo.EnsureTable();

                var lista = repo.ObtenerTodas(); // JOIN Reservacion + Inquilino + Habitacion
                _dataAll = lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _dataAll = new List<InquilinoRow>();
            }
        }

        private void AplicarDataSource(IEnumerable<InquilinoRow> rows)
        {
            _dataView = new BindingList<InquilinoRow>(rows.ToList());
            _bs.DataSource = _dataView;
            _dgv.DataSource = _bs;
        }

        private void Buscar()
        {
            string q = (_txtBuscar.Text ?? "").Trim();
            if (string.IsNullOrWhiteSpace(q))
            {
                AplicarDataSource(_dataAll);
                return;
            }

            string modo = _cboBuscarPor.SelectedItem?.ToString() ?? "Nombre";
            IEnumerable<InquilinoRow> res = _dataAll;

            if (modo == "ID")
            {
                if (int.TryParse(q, out int id))
                    res = _dataAll.Where(x => x.Id == id);
                else
                    res = Enumerable.Empty<InquilinoRow>();
            }
            else if (modo == "Habitación")
            {
                res = _dataAll.Where(x => (x.Habitacion ?? "").Contains(q, StringComparison.OrdinalIgnoreCase));
            }
            else // Nombre
            {
                res = _dataAll.Where(x => (x.Nombre ?? "").Contains(q, StringComparison.OrdinalIgnoreCase));
            }

            AplicarDataSource(res);
        }

        private void BtnModificarSeleccion_Click(object? sender, EventArgs e)
        {
            if (_dgv.CurrentRow?.DataBoundItem is not InquilinoRow row)
            {
                MessageBox.Show("Selecciona una fila primero.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var frm = new FormEditarInquilino(
                nombre: row.Nombre ?? "",
                habitacionActual: row.Habitacion ?? "",
                inicio: row.Inicio,
                fin: row.Fin
            );

            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                row.Nombre = frm.NombreFinal;
                row.Habitacion = frm.HabitacionFinal;
                row.Inicio = frm.FechaInicioFinal;
                row.Fin = frm.FechaFinFinal;

                _bs.ResetBindings(false);

                if (frm.ReRegistrarHuellaSolicitado)
                {
                    MessageBox.Show("Re-registro de huella: (simulado).",
                        "Acción simulada",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        public class InquilinoRow
        {
            public int Id { get; set; }
            public string? Nombre { get; set; }
            public string? Habitacion { get; set; }
            public string? Estatus { get; set; }
            public string Codigo { get; set; } = "";

            public DateTime Inicio { get; set; }
            public DateTime Fin { get; set; }

            [Browsable(false)]
            public string InicioTxt => Inicio.ToString("dd/MM/yyyy");
            [Browsable(false)]
            public string FinTxt => Fin.ToString("dd/MM/yyyy");
        }
    }
}
