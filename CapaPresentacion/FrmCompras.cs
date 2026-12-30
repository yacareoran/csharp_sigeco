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
            //para el estilo de botones en la barra lateral
            EstiloRibbon.AplicarCinta(this.panel2, 32);
            this.panel2.BringToFront();
            this.panelContenedor.BringToFront();
            PieDePagina.Aplicar(this, this.txtUsuario.Text);

        }
        private void btnNotasIngresadasModulo_Click(object sender, EventArgs e)
        {
            EstiloRibbon.MarcarBotonActivo(this.panel2, this.btnIngresarNotasPedido);
            //FrmComprasNotaPedido notaPedido = new FrmComprasNotaPedido();
            //NavegadorPanel.Abrir(notaPedido, this.panelContenedor, ref formularioActivo);
            EstiloRibbon.MarcarBotonActivo(this.panel2, (Button)sender);
           
        }

        private void btnModificarEncabezadoNotaPedido_Click(object sender, EventArgs e)
        {
            FrmSectoresInternos sectoresInternos = new FrmSectoresInternos();
            NavegadorPanel.Abrir(sectoresInternos, this.panelContenedor, ref formularioActivo);
            EstiloRibbon.MarcarBotonActivo(this.panel2, (Button)sender);
        }

        private void btnModificarNotaPedido_Click(object sender, EventArgs e)
        {
            FrmAsignarNumeroNota asignarNumeroNota = new FrmAsignarNumeroNota();
            NavegadorPanel.Abrir(asignarNumeroNota, this.panelContenedor, ref formularioActivo);
            EstiloRibbon.MarcarBotonActivo(this.panel2, (Button)sender);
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
            NavegadorPanel.Abrir(notaPedido, this.panelContenedor, ref formularioActivo);
            EstiloRibbon.MarcarBotonActivo(this.panel2, (Button)sender);
        }

        private void btnModificarPedidoCompras_Click(object sender, EventArgs e)
        {
            //FrmEditarNotaPedidoCompras modificarCompras = new FrmEditarNotaPedidoCompras();
            //NavegadorPanel.Abrir(modificarCompras, this.panelContenedor, ref formularioActivo);
            EstiloRibbon.MarcarBotonActivo(this.panel2, (Button)sender);
        }

        private void btnSeguimientoPedidos_Click(object sender, EventArgs e)
        {
            //FrmSeguimientoPedidoCompras seguimiento = new FrmSeguimientoPedidoCompras();
            //seguimiento.txtUsuario.Text = this.txtUsuario.Text;
            //seguimiento.txtIdUsuario.Text = this.txtIdUsuario.Text;
            //seguimiento.txtLegajo.Text = this.txtLegajoUsuario.Text;
            //seguimiento.txtOrigen.Text = this.txtSector.Text;
            //seguimiento.txtIdSectoresInternos.Text = this.txtSectoresInternos.Text;
            //NavegadorPanel.Abrir(seguimiento, this.panelContenedor, ref formularioActivo);
            //EstiloRibbon.MarcarBotonActivo(this.panel2, (Button)sender);
        }

        private void btnGenerarExpediente_Click(object sender, EventArgs e)
        {
            

            FrmGenerarExpedientes generarExpedientes = new FrmGenerarExpedientes();
            generarExpedientes.txtUsuario.Text = this.txtUsuario.Text;
            generarExpedientes.txtIdUsuario.Text = this.txtIdUsuario.Text;
            generarExpedientes.txtIdSectoresInternos.Text = this.txtSectoresInternos.Text; // <-- Pasa el ID del sector de sesión (3 = DIVISION COMPRAS)

            NavegadorPanel.Abrir(generarExpedientes, this.panelContenedor, ref formularioActivo);
            EstiloRibbon.MarcarBotonActivo(this.panel2, (Button)sender);




        }

        private void btnSeguimientoExpedientes_Click(object sender, EventArgs e)
        {
            FrmSeguimientoExpedientes seguimientoExpediente = new FrmSeguimientoExpedientes();
            seguimientoExpediente.txtUsuario.Text = this.txtUsuario.Text;
            seguimientoExpediente.txtIdUsuario.Text = this.txtIdUsuario.Text;
            seguimientoExpediente.txtSector.Text = this.txtSector.Text;
            seguimientoExpediente.txtIdSectoresInternos.Text = this.txtSectoresInternos.Text; // <-- Nuevo ID exacto
            NavegadorPanel.Abrir(seguimientoExpediente, this.panelContenedor, ref formularioActivo);
            EstiloRibbon.MarcarBotonActivo(this.panel2, (Button)sender);
        }
    }
}
