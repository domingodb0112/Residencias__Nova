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
    public partial class FormMenuPrincipal : Form
    {
        private Button btnReservar;
        private Button btnCheckIn;
        private Button btnAcceso;
        private Button btnCasero;
        private Button btnLimpieza;
        private Button btnAdmin;
        private Button btnSalir;

        public FormMenuPrincipal()
        {
            InitializeComponent();  // generado por el diseñador
            Text = "ResidenciasNova - Menú principal";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(500, 400);
            MaximizeBox = false;

            ConstruirInterfaz();
        }

        private void ConstruirInterfaz()
        {
            var lblTitulo = new Label
            {
                Text = "Selecciona tu rol",
                Font = new Font(FontFamily.GenericSansSerif, 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(160, 20)
            };
            Controls.Add(lblTitulo);

            int left = 150;
            int top = 70;
            int sep = 45;
            Size btnSize = new Size(200, 35);

            btnReservar = new Button
            {
                Text = "Huésped - Reservar",
                Location = new Point(left, top),
                Size = btnSize
            };
            btnReservar.Click += BtnReservar_Click;
            Controls.Add(btnReservar);

            btnCheckIn = new Button
            {
                Text = "Huésped - Check-in / Huella",
                Location = new Point(left, top + sep),
                Size = btnSize
            };
            btnCheckIn.Click += BtnCheckIn_Click;
            Controls.Add(btnCheckIn);

            btnAcceso = new Button
            {
                Text = "Huésped - Acceso",
                Location = new Point(left, top + sep * 2),
                Size = btnSize
            };
            btnAcceso.Click += (s, e) => { using (var f = new FormLectorAcceso()) f.ShowDialog(this); };
            Controls.Add(btnAcceso);

            btnCasero = new Button
            {
                Text = "Casero",
                Location = new Point(left, top + sep * 3),
                Size = btnSize
            };
            btnCasero.Click += BtnCasero_Click;
            Controls.Add(btnCasero);

            btnLimpieza = new Button
            {
                Text = "Limpieza",
                Location = new Point(left, top + sep * 4),
                Size = btnSize
            };
            btnLimpieza.Click += BtnLimpieza_Click;
            Controls.Add(btnLimpieza);

            btnAdmin = new Button
            {
                Text = "AdminDios",
                Location = new Point(left, top + sep * 5),
                Size = btnSize
            };
            btnAdmin.Click += BtnAdmin_Click;
            Controls.Add(btnAdmin);

            btnSalir = new Button
            {
                Text = "Salir",
                Location = new Point(left, top + sep * 6),
                Size = btnSize
            };
            btnSalir.Click += (s, e) => Close();
            Controls.Add(btnSalir);
        }

        private void BtnReservar_Click(object? sender, EventArgs e)
        {
            using (var f = new FormReservaUsuario())
            {
                f.ShowDialog(this);
            }
        }

        private void BtnCheckIn_Click(object? sender, EventArgs e)
        {
            using (var f = new FormCheckInHuella())
            {
                f.ShowDialog(this);
            }
        }

        private void BtnCasero_Click(object? sender, EventArgs e)
        {
            using (var f = new FormCasero())
            {
                f.ShowDialog(this);
            }
        }

        private void BtnLimpieza_Click(object? sender, EventArgs e)
        {
            using (var f = new FormLimpieza())
            {
                f.ShowDialog(this);
            }
        }

        private void BtnAdmin_Click(object? sender, EventArgs e)
        {
            using (var f = new FormAdminDios())
            {
                f.ShowDialog(this);
            }
        }
    }
}
