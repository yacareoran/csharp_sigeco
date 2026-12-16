using CapaNegocio;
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
    public partial class FrmUsuarios : Form
    {
        private bool isNuevo = false;

        private bool isEditar = false;
        public FrmUsuarios()
        {
            InitializeComponent();
        }

        //hobilitar los controles del formulario
        private void Habilitar(bool valor)
        {//inicio metodo habilitar
            this.txtLegajoUsuarios.ReadOnly = !valor;
            this.cmbSector.Enabled = valor;
            this.cmbIsActivo.Enabled = valor;
            this.txtDniUsuarios.ReadOnly = !valor;
            this.txtIdUsuarios.ReadOnly = !valor;
            this.txtPaswordUsuarios.ReadOnly = !valor;
            this.cmbTipoUsuario.Enabled = valor;
        }//fin metodo habilitar

        //habilitar los botones
        private void Botones()
        {//inicio metodo botones
            if (this.isNuevo || this.isEditar)
            {
                this.Habilitar(true);
                this.btnNuevoUsuarios.Enabled = false;
                this.btnGuardarUsuarios.Enabled = true;
                this.btnEditarUsuarios.Enabled = false;
                this.btnCancelarUsuarios.Enabled = true;
            }
            else
            {
                this.Habilitar(false);
                this.btnNuevoUsuarios.Enabled = true;
                this.btnGuardarUsuarios.Enabled = false;
                this.btnEditarUsuarios.Enabled = true;
                this.btnCancelarUsuarios.Enabled = false;
            }
        }//fin metodo botones

        //limpiar todos los controles del formulario
        private void Limpiar()
        {//inicio metodo limpiar
            this.txtLegajoUsuarios.Text = string.Empty;
            this.cmbSector.Text = string.Empty;
            this.cmbIsActivo.Text = string.Empty;
            this.txtDniUsuarios.Text = string.Empty;
            this.txtIdUsuarios.Text = string.Empty;
            this.txtPaswordUsuarios.Text = string.Empty;
            this.cmbTipoUsuario.Text = string.Empty;
        }//fin metodo limpiar
        private void Mostrar()
        {

            this.dataUsuarios.DataSource = NUsuario.Mostrar();
            int total =  Convert.ToInt32(dataUsuarios.Rows.Count);
            lblTotal.Text = "Total Usuarios: " + (total - 1);
            //this.OcultarColumnas();
            //lblTotal.Text = "Total Usuarios: " + Convert.ToString(dataUsuarios.Rows.Count);
        }

        //metodo Buscar Usuarios
        private void BuscarUsuarios()
        {
            this.dataUsuarios.DataSource = NUsuario.Buscar(this.txtBuscar.Text);

        }
        private void FrmUsuario_Load(object sender, EventArgs e)
        {
            //MessageBox.Show("Formulario");
            this.Mostrar();
            //this.dataUsuarios.DataSource = NUsuario.Mostrar();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            this.BuscarUsuarios();
        }

        private void dataUsuarios_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            MessageBox.Show("Estoy haciendo doble click...");
            this.txtLegajoUsuarios.Text = Convert.ToString(this.dataUsuarios.CurrentRow.Cells["legajo"].Value);
            this.cmbSector.Text = Convert.ToString(this.dataUsuarios.CurrentRow.Cells["sectores_internos_id"].Value);
            this.cmbIsActivo.Text = Convert.ToString(this.dataUsuarios.CurrentRow.Cells["activo"].Value);
            this.txtDniUsuarios.Text = Convert.ToString(this.dataUsuarios.CurrentRow.Cells["dni"].Value);
            this.txtIdUsuarios.Text = Convert.ToString(this.dataUsuarios.CurrentRow.Cells["nombre_usuario"].Value);
            this.txtPaswordUsuarios.Text = Convert.ToString(this.dataUsuarios.CurrentRow.Cells["pasword"].Value);
            this.cmbTipoUsuario.Text = Convert.ToString(this.dataUsuarios.CurrentRow.Cells["roles_id"].Value);
            //this.cmbMateriaPrima.Text = Convert.ToString(this.dataListado.CurrentRow.Cells["id_materia_prima"].Value);
            //this.BuscarCompras();
            this.tabControl1.SelectedIndex = 1;
        }

        private void btnNuevoUsuarios_Click(object sender, EventArgs e)
        {
            this.isNuevo = true;
            this.isEditar = false;
            this.Botones();
            this.Limpiar();
            this.Habilitar(true);
            this.txtLegajoUsuarios.Focus();
        }
    }
}
