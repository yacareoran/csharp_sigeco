using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class FrmCompras : Form
    {
        private Form formularioActivo = null;

        public FrmCompras()
        {
            InitializeComponent();
            // Sacamos el boton restaurar del formulario
            this.barraTituloRibbon1.MostrarMaximizar = false;
        }

        private void FrmCompras_Load(object sender, EventArgs e)
        {
            // Dejamos la barra horizontal y todos los botones siempre visibles
            panel2.Visible = true;
            btnIngresarNotasPedido.Visible = true;
            btnModificarNotaPedido.Visible = true;
            btnSeguimientoPedidos.Visible = true;
            btnNotasIngresadasModulo.Visible = true;
            btnModificarEncabezadoNotaPedido.Visible = true;
            btnSeguimientoExpedientes.Visible = true;
            btnGenerarExpediente.Visible = true;
        }

        // Método central para abrir cualquier formulario hijo dentro de panelContenedor sin encimar ventanas
        private void AbrirFormularioEnPanel(Form formularioHijo)
        {
            if (formularioActivo != null)
            {
                formularioActivo.Close();
            }

            formularioActivo = formularioHijo;
            formularioHijo.TopLevel = false;
            formularioHijo.FormBorderStyle = FormBorderStyle.None;
            formularioHijo.Dock = DockStyle.Fill;

            this.panelContenedor.Controls.Clear();
            this.panelContenedor.Controls.Add(formularioHijo);
            this.panelContenedor.Tag = formularioHijo;
            formularioHijo.BringToFront();
            formularioHijo.Show();
        }

        private void btnNotasIngresadasModulo_Click(object sender, EventArgs e)
        {
            FrmComprasNotaPedido notaPedido = new FrmComprasNotaPedido();
            AbrirFormularioEnPanel(notaPedido);
        }

        private void btnModificarEncabezadoNotaPedido_Click(object sender, EventArgs e)
        {
            FrmModificarEncabezadoNotaPedido modificarEncabezadoNotaPedido = new FrmModificarEncabezadoNotaPedido();
            AbrirFormularioEnPanel(modificarEncabezadoNotaPedido);
        }

        private void btnModificarNotaPedido_Click(object sender, EventArgs e)
        {
            FrmAsignarNumeroNota asignarNumeroNota = new FrmAsignarNumeroNota();
            AbrirFormularioEnPanel(asignarNumeroNota);
        }

        private void btnIngresarNotasPedido_Click(object sender, EventArgs e)
        {
            FrmNotaPedido notaPedido = new FrmNotaPedido();
            notaPedido.Text = "Formulario agregar de pedido División Compras Dir. Administración";
            notaPedido.txtUsuario.Text = this.txtUsuario.Text;
            notaPedido.txtIdUsuario.Text = this.txtIdUsuario.Text;
            notaPedido.txtLegajo.Text = this.txtLegajoUsuario.Text;
            notaPedido.txtOrigen.Text = this.txtSector.Text;
            notaPedido.txtIdSectoresInternos.Text = this.txtSectoresInternos.Text;
            AbrirFormularioEnPanel(notaPedido);
        }

        private void btnModificarPedidoCompras_Click(object sender, EventArgs e)
        {
            FrmEditarNotaPedidoCompras modificarCompras = new FrmEditarNotaPedidoCompras();
            AbrirFormularioEnPanel(modificarCompras);
        }

        private void btnSeguimientoPedidos_Click(object sender, EventArgs e)
        {
            FrmSeguimientoPedidoCompras seguimiento = new FrmSeguimientoPedidoCompras();
            seguimiento.txtUsuario.Text = this.txtUsuario.Text;
            seguimiento.txtIdUsuario.Text = this.txtIdUsuario.Text;
            seguimiento.txtLegajo.Text = this.txtLegajoUsuario.Text;
            seguimiento.txtOrigen.Text = this.txtSector.Text;
            seguimiento.txtIdSectoresInternos.Text = this.txtSectoresInternos.Text;
            AbrirFormularioEnPanel(seguimiento);
        }

        private void btnGenerarExpediente_Click(object sender, EventArgs e)
        {
            FrmGenerarExpedientes generarExpedientes = new FrmGenerarExpedientes();
            generarExpedientes.txtUsuario.Text = this.txtUsuario.Text;
            generarExpedientes.txtIdUsuario.Text = this.txtIdUsuario.Text;
            AbrirFormularioEnPanel(generarExpedientes);
        }

        private void btnSeguimientoExpedientes_Click(object sender, EventArgs e)
        {
            FrmSeguimientoExpedientes seguimientoExpediente = new FrmSeguimientoExpedientes();
            AbrirFormularioEnPanel(seguimientoExpediente);
        }
    }
}
