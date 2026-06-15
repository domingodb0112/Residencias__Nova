using System;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ResidenciasNova
{
    public partial class FormPagoSimulado : Form
    {
        private readonly decimal _total;

        // UI Controls
        private TextBox txtTitular = null!;
        private TextBox txtNumero = null!;
        private TextBox txtCvv = null!;
        private DateTimePicker dtVence = null!;
        private Button btnPagar = null!;
        private Button btnCancelar = null!;
        private Label lblTotal = null!;

        public FormPagoSimulado(decimal total)
        {
            _total = total;
            Text = "Pasarela de Pago";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(500, 450);

            ConstruirUI();
        }

        private void ConstruirUI()
        {
            var mainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(20) };
            Controls.Add(mainLayout);

            var titulo = new Label { Text = "Pago con tarjeta", Dock = DockStyle.Fill, Height = 40, TextAlign = ContentAlignment.TopCenter, Font = new Font("Segoe UI", 14, FontStyle.Bold) };
            mainLayout.Controls.Add(titulo, 0, 0);

            var formGrid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 6, AutoSize = true };
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
            mainLayout.Controls.Add(formGrid, 0, 1);

            int r = 0;
            lblTotal = new Label { Text = $"Total: ${_total:N0}", Font = new Font("Segoe UI", 12, FontStyle.Bold), AutoSize = true, ForeColor = Color.DarkGreen, Margin = new Padding(0, 0, 0, 20) };
            formGrid.Controls.Add(lblTotal, 0, r); formGrid.SetColumnSpan(lblTotal, 2); r++;

            void AddField(string label, Control input)
            {
                formGrid.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, r);
                input.Dock = DockStyle.Fill; input.Margin = new Padding(0, 5, 0, 15);
                formGrid.Controls.Add(input, 1, r); r++;
            }

            txtTitular = new TextBox(); AddField("Titular:", txtTitular);
            txtNumero = new TextBox(); AddField("Tarjeta (16):", txtNumero);
            dtVence = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "MM/yyyy" }; AddField("Vence:", dtVence);
            txtCvv = new TextBox { MaxLength = 3 }; AddField("CVV:", txtCvv);

            var btnPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Margin = new Padding(0, 20, 0, 0) };
            mainLayout.Controls.Add(btnPanel, 0, 2);

            btnPagar = new Button { Text = "Pagar Ahora", Size = new Size(140, 40), BackColor = Color.FromArgb(0, 120, 215), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnPagar.Click += BtnPagar_Click;
            btnPanel.Controls.Add(btnPagar);

            btnCancelar = new Button { Text = "Cancelar", Size = new Size(100, 40) };
            btnCancelar.Click += (s, e) => DialogResult = DialogResult.Cancel;
            btnPanel.Controls.Add(btnCancelar);
        }

        private void BtnPagar_Click(object? sender, EventArgs e)
        {
            // Validaciones mínimas para que no estorbe
            if (txtNumero.Text.Length < 10 || txtCvv.Text.Length < 3)
            {
                MessageBox.Show("Datos incompletos."); return;
            }

            // ¡AQUÍ ESTÁ LA CLAVE! 
            // No mostramos nada, solo decimos OK y cerramos.
            // El código bueno lo mostrará la ventana principal después.
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}