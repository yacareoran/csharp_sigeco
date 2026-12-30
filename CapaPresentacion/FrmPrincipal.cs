using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class FrmPrincipal : Form
    {
        private Panel pnlAccionesOficina;
        private Label lblTituloOficina;
        private Button btnAccionCargaDatos;
        private Button btnAccionPaseExpedientes;
        private Button btnVolverOficinas;

        public FrmPrincipal()
        {
            InitializeComponent();

            // Conectamos los eventos Click de todos los botones de oficina
            this.btnTransporte.Click += this.btnTransporte_Click;
            this.btnIndustriales.Click += this.btnIndustriales_Click;
            this.btnComunicaciones.Click += this.btnComunicaciones_Click;
            this.btnIntendencia.Click += this.btnIntendencia_Click;
            this.btnProcesamientoDatos.Click += this.btnProcesamientoDatos_Click;
            this.btnContable.Click += this.btnContable_Click;
            this.btnDireccion.Click += this.btnDireccion_Click;
            this.btnTeneduriaLibros.Click += this.btnTeneduriaLibros_Click;
            this.btnTesoreria.Click += this.btnTesoreria_Click;

            // Sacamos el botón restaurar del formulario
            this.barraTituloRibbon1.MostrarMaximizar = false;

            // Color de fondo institucional
            this.BackColor = Color.FromArgb(240, 244, 250);

            // Aplicamos el borde elegante automáticamente a todos los botones del menú
            Color colorGrisBorde = Color.FromArgb(160, 180, 210);
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderColor = colorGrisBorde;
                }
            }

            // Preparamos el sub-panel de acciones (Carga de Datos / Pase de Expedientes)
            this.InicializarPanelAccionesOficina();
        }

        // =========================================================================
        // BOTONES FIJOS (Usuarios, Compras y Procesamiento sin cambios)
        // =========================================================================
        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            FrmUsuarios FUsuarios = new FrmUsuarios();
            FUsuarios.Show();
        }

        private void btnCompras_Click(object sender, EventArgs e)
        {
            FrmCompras compras = new FrmCompras();
            compras.txtUsuario.Text = this.txtUsuario.Text;
            compras.txtSector.Text = this.txtSector.Text;
            compras.txtIdUsuario.Text = this.txtIdUsuario.Text;
            compras.txtLegajoUsuario.Text = this.txtLegajoUsuario.Text;
            compras.txtSectoresInternos.Text = this.txtIdSectoresInternos.Text;
            compras.StartPosition = FormStartPosition.CenterScreen;
            this.Hide();
            compras.ShowDialog();
            this.Show();
        }

        private void btnProcesamiento_Click(object sender, EventArgs e)
        {
            FrmProcesamieto procesamieto = new FrmProcesamieto();
            procesamieto.txtUsuarioProcesamiento.Text = this.txtUsuario.Text;
            procesamieto.txtOrigenSector.Text = this.txtSector.Text;
            procesamieto.txtIdUsuario.Text = this.txtIdUsuario.Text;
            procesamieto.txtLegajoUsuario.Text = this.txtLegajoUsuario.Text;
            procesamieto.txtIdSectoresInternos.Text = this.txtIdSectoresInternos.Text;

            int.TryParse(this.txtIdSectoresInternos.Text, out int idSector);
            switch (idSector)
            {
                case 8:
                    procesamieto.lblNombreFormulario.Text = "Formulario cargar pedidos División Tesorería";
                    break;
                case 15:
                    procesamieto.lblNombreFormulario.Text = "Formulario cargar pedidos Procesamiento de Datos";
                    break;
                case 16:
                    procesamieto.lblNombreFormulario.Text = "Formulario cargar pedidos División Comunicaciones";
                    break;
                case 17:
                    procesamieto.lblNombreFormulario.Text = "Formulario cargar pedidos División Intendencia";
                    break;
                case 18:
                    procesamieto.lblNombreFormulario.Text = "Formulario cargar pedidos División Transporte";
                    break;
                case 19:
                    procesamieto.lblNombreFormulario.Text = "Formulario cargar pedidos Dirección Industriales";
                    break;
                default:
                    procesamieto.lblNombreFormulario.Text = "Formulario cargar pedidos - " + this.txtSector.Text;
                    break;
            }

            procesamieto.StartPosition = FormStartPosition.CenterScreen;
            this.Hide();
            procesamieto.ShowDialog();
            this.Show();
        }

        // =========================================================================
        // SUB-PANEL DINÁMICO DE OFICINAS
        // =========================================================================
        private void InicializarPanelAccionesOficina()
        {
            Color colorGrisBorde = Color.FromArgb(160, 180, 210);

            pnlAccionesOficina = new Panel
            {
                Size = new Size(560, 240),
                BackColor = Color.FromArgb(240, 244, 250),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };
            pnlAccionesOficina.Location = new Point(
                (this.ClientSize.Width - pnlAccionesOficina.Width) / 2,
                (this.ClientSize.Height - pnlAccionesOficina.Height) / 2 + 20
            );

            lblTituloOficina = new Label
            {
                AutoSize = false,
                Size = new Size(540, 35),
                Location = new Point(10, 15),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 50, 90),
                TextAlign = ContentAlignment.MiddleCenter
            };

            btnAccionCargaDatos = new Button
            {
                Text = "Carga de Datos / Pedidos",
                Size = new Size(230, 95),
                Location = new Point(35, 70),
                BackColor = Color.White,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAccionCargaDatos.FlatAppearance.BorderColor = colorGrisBorde;
            btnAccionCargaDatos.Click += BtnAccionCargaDatos_Click;

            btnAccionPaseExpedientes = new Button
            {
                Text = "Pase de Expedientes",
                Size = new Size(230, 95),
                Location = new Point(295, 70),
                BackColor = Color.White,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAccionPaseExpedientes.FlatAppearance.BorderColor = colorGrisBorde;
            btnAccionPaseExpedientes.Click += BtnAccionPaseExpedientes_Click;

            btnVolverOficinas = new Button
            {
                Text = "← Volver a Oficinas",
                Size = new Size(160, 32),
                Location = new Point(200, 185),
                BackColor = Color.FromArgb(225, 232, 245),
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnVolverOficinas.FlatAppearance.BorderColor = colorGrisBorde;
            btnVolverOficinas.Click += (s, e) => { pnlAccionesOficina.Visible = false; };

            pnlAccionesOficina.Controls.Add(lblTituloOficina);
            pnlAccionesOficina.Controls.Add(btnAccionCargaDatos);
            pnlAccionesOficina.Controls.Add(btnAccionPaseExpedientes);
            pnlAccionesOficina.Controls.Add(btnVolverOficinas);

            this.Controls.Add(pnlAccionesOficina);
            pnlAccionesOficina.BringToFront();
        }

        private void AbrirMenuOficina(string nombreOficina, bool permiteCarga, bool permitePase)
        {
            if (pnlAccionesOficina == null)
                InicializarPanelAccionesOficina();

            lblTituloOficina.Text = nombreOficina.ToUpper();
            btnAccionCargaDatos.Enabled = permiteCarga;
            btnAccionPaseExpedientes.Enabled = permitePase;

            pnlAccionesOficina.BringToFront();
            pnlAccionesOficina.Visible = true;
        }

        // =========================================================================
        // 1. OFICINAS CON CARGA DE DATOS + PASE DE EXPEDIENTES
        // =========================================================================
        private void btnTransporte_Click(object sender, EventArgs e)
        {
            AbrirMenuOficina("División Transporte", true, true);
        }

        private void btnIndustriales_Click(object sender, EventArgs e)
        {
            AbrirMenuOficina("Dirección Industriales", true, true);
        }

        private void btnComunicaciones_Click(object sender, EventArgs e)
        {
            AbrirMenuOficina("División Comunicaciones", true, true);
        }

        private void btnIntendencia_Click(object sender, EventArgs e)
        {
            AbrirMenuOficina("División Intendencia", true, true);
        }

        private void btnProcesamientoDatos_Click(object sender, EventArgs e)
        {
            AbrirMenuOficina("Procesamiento de Datos", true, true);
        }

        // =========================================================================
        // 2. OFICINAS SOLO CON PASE DE EXPEDIENTES
        // =========================================================================
        private void btnContable_Click(object sender, EventArgs e)
        {
            AbrirMenuOficina("División Contable", false, true);
        }

        private void btnDireccion_Click(object sender, EventArgs e)
        {
            AbrirMenuOficina("Dirección", false, true);
        }

        private void btnTeneduriaLibros_Click(object sender, EventArgs e)
        {
            AbrirMenuOficina("Teneduría de Libros", false, true);
        }

        private void btnTesoreria_Click(object sender, EventArgs e)
        {
            AbrirMenuOficina("División Tesorería", false, true);
        }

        // =========================================================================
        // 3. ACCIONES DE LOS 2 BOTONES DEL SUB-PANEL
        // =========================================================================
        private void BtnAccionCargaDatos_Click(object sender, EventArgs e)
        {
            this.btnProcesamiento_Click(sender, e);
        }

        private void BtnAccionPaseExpedientes_Click(object sender, EventArgs e)
        {
            FrmSeguimientoExpedientes frmPase = new FrmSeguimientoExpedientes();
            frmPase.txtUsuario.Text = this.txtUsuario.Text;
            frmPase.txtIdUsuario.Text = this.txtIdUsuario.Text;
            frmPase.txtSector.Text = this.txtSector.Text;
            frmPase.txtIdSectoresInternos.Text = this.txtIdSectoresInternos.Text;

            frmPase.StartPosition = FormStartPosition.CenterScreen;
            this.Hide();
            frmPase.ShowDialog();
            this.Show();
        }
        // =========================================================================
    }
}
        
