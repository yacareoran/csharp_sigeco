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

        private int idUsuarioSeleccionado = 0;
        public int IdUsuarioEjecutor { get; set; } = 1;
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
        {
            this.idUsuarioSeleccionado = 0;
            this.txtLegajoUsuarios.Text = string.Empty;
            this.txtDniUsuarios.Text = string.Empty;
            this.txtIdUsuarios.Text = string.Empty;
            this.txtPaswordUsuarios.Text = string.Empty;
            this.cmbSector.SelectedIndex = -1;
            this.cmbTipoUsuario.SelectedIndex = -1;
            this.cmbIsActivo.SelectedValue = 1;
        }
        
        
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
            this.OcultarColumnas();
        }
        private void FrmUsuario_Load(object sender, EventArgs e)
        {
            //MessageBox.Show("Formulario");
            this.Mostrar();
            //this.dataUsuarios.DataSource = NUsuario.Mostrar();
            this.LlenarCombosMantenimiento();

            this.LlenarCombosMantenimiento();
            this.Mostrar();
            this.OcultarColumnas();
            this.Habilitar(false);
            this.Botones();

            // Garantiza que el doble clic en cualquier parte de la fila siempre funcione
            this.dataUsuarios.CellDoubleClick -= this.dataUsuarios_CellDoubleClick;
            this.dataUsuarios.CellDoubleClick += this.dataUsuarios_CellDoubleClick;
        }

        private void LlenarCombosMantenimiento()
        {
            // 1. Combo Sectores Internos
            this.cmbSector.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbSector.DisplayMember = "sectores_internos";
            this.cmbSector.ValueMember = "id_sectores_internos";
            this.cmbSector.DataSource = NSectoresInternos.Mostrar();
            this.cmbSector.SelectedIndex = -1;

            // 2. Combo Tipo de Usuario (Roles)
            this.cmbTipoUsuario.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbTipoUsuario.DisplayMember = "roles";
            this.cmbTipoUsuario.ValueMember = "id_roles";
            this.cmbTipoUsuario.DataSource = NUsuario.MostrarRoles();
            this.cmbTipoUsuario.SelectedIndex = -1;

            // 3. Combo Activo (1 = ACTIVO, 0 = INACTIVO)
            DataTable dtActivo = new DataTable();
            dtActivo.Columns.Add("Valor", typeof(int));
            dtActivo.Columns.Add("Descripcion", typeof(string));
            dtActivo.Rows.Add(1, "ACTIVO");
            dtActivo.Rows.Add(0, "INACTIVO");

            this.cmbIsActivo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbIsActivo.DisplayMember = "Descripcion";
            this.cmbIsActivo.ValueMember = "Valor";
            this.cmbIsActivo.DataSource = dtActivo;
            this.cmbIsActivo.SelectedValue = 1;
        }

        
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            this.BuscarUsuarios();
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
        private void OcultarColumnas()
        {
            string[] columnasOcultas = { "id_usuario", "roles_id", "sectores_internos_id", "activo", "pasword" };

            foreach (string col in columnasOcultas)
            {
                if (this.dataUsuarios.Columns.Contains(col))
                {
                    this.dataUsuarios.Columns[col].Visible = false;
                }
            }
        }
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string texto = this.txtBuscar.Text.Trim();

            if (string.IsNullOrEmpty(texto))
            {
                // Si está vacío, recargamos todos los usuarios
                this.dataUsuarios.DataSource = NUsuario.Mostrar();
                this.OcultarColumnas();
                return;
            }

            if (!int.TryParse(texto, out int legajo) || legajo <= 0)
            {
                MessageBox.Show("Ingrese un número de Legajo válido para buscar por legajo (o escriba letras para filtrar por nombre).",
                                "Legajo Inválido",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                this.txtBuscar.Focus();
                this.txtBuscar.SelectAll();
                return;
            }

            this.dataUsuarios.DataSource = NUsuario.BuscarLegajo(legajo);
            this.OcultarColumnas();

            if (this.dataUsuarios.Rows.Count == 0)
            {
                MessageBox.Show($"No se encontró ningún usuario con el Legajo N° {legajo}.",
                                "Sin Resultados",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
        }

        private void dataUsuarios_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || this.dataUsuarios.CurrentRow == null)
                return;

            DataGridViewRow fila = this.dataUsuarios.CurrentRow;

            // 1. Guardamos el ID interno del usuario seleccionado (clave para Editar / Eliminar)
            int.TryParse(Convert.ToString(fila.Cells["id_usuario"].Value), out this.idUsuarioSeleccionado);

            // 2. Cargamos los TextBox
            this.txtLegajoUsuarios.Text = Convert.ToString(fila.Cells["Legajo"].Value);
            this.txtDniUsuarios.Text = Convert.ToString(fila.Cells["DNI"].Value);
            this.txtIdUsuarios.Text = Convert.ToString(fila.Cells["Usuario"].Value);
            this.txtPaswordUsuarios.Text = Convert.ToString(fila.Cells["pasword"].Value);

            // 3. Seleccionamos en los ComboBox por su ID real (SelectedValue)
            if (int.TryParse(Convert.ToString(fila.Cells["sectores_internos_id"].Value), out int idSector))
                this.cmbSector.SelectedValue = idSector;
            else
                this.cmbSector.SelectedIndex = -1;

            if (int.TryParse(Convert.ToString(fila.Cells["roles_id"].Value), out int idRol))
                this.cmbTipoUsuario.SelectedValue = idRol;
            else
                this.cmbTipoUsuario.SelectedIndex = -1;

            if (int.TryParse(Convert.ToString(fila.Cells["activo"].Value), out int estadoActivo))
                this.cmbIsActivo.SelectedValue = estadoActivo;
            else
                this.cmbIsActivo.SelectedValue = 1;

            // 4. Cambiamos a la pestaña Mantenimiento
            this.tabControl1.SelectedIndex = 1;
        }

        private void btnGuardarUsuarios_Click(object sender, EventArgs e)
        {
            // 1. Validaciones de campos obligatorios
            if (!int.TryParse(this.txtLegajoUsuarios.Text.Trim(), out int legajo) || legajo <= 0)
            {
                MessageBox.Show("Ingrese un número de Legajo válido.", "Dato Requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.txtLegajoUsuarios.Focus();
                return;
            }

            if (!int.TryParse(this.txtDniUsuarios.Text.Trim(), out int dni) || dni <= 0)
            {
                MessageBox.Show("Ingrese un número de DNI válido (solo números, sin puntos).", "Dato Requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.txtDniUsuarios.Focus();
                return;
            }

            string nombreUsuario = this.txtIdUsuarios.Text.Trim();
            string pasword = this.txtPaswordUsuarios.Text.Trim();

            if (string.IsNullOrEmpty(nombreUsuario) || string.IsNullOrEmpty(pasword))
            {
                MessageBox.Show("Complete el Nombre de Usuario y la Contraseña.", "Dato Requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (this.cmbTipoUsuario.SelectedIndex == -1 || this.cmbSector.SelectedIndex == -1 || this.cmbIsActivo.SelectedValue == null)
            {
                MessageBox.Show("Seleccione el Tipo de Usuario, el Sector y el Estado (Activo/Inactivo).", "Dato Requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int rolesId = Convert.ToInt32(this.cmbTipoUsuario.SelectedValue);
            int sectorId = Convert.ToInt32(this.cmbSector.SelectedValue);
            byte activo = Convert.ToByte(this.cmbIsActivo.SelectedValue);

            string rpta = "";

            if (this.isNuevo)
            {
                rpta = NUsuario.Insertar(nombreUsuario, pasword, dni, rolesId, legajo, sectorId, activo, this.IdUsuarioEjecutor);
            }
            else if (this.isEditar)
            {
                if (this.idUsuarioSeleccionado <= 0)
                {
                    MessageBox.Show("Seleccione primero un usuario de la grilla Listado con doble clic para editarlo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                rpta = NUsuario.Editar(this.idUsuarioSeleccionado, nombreUsuario, pasword, dni, rolesId, legajo, sectorId, activo, this.IdUsuarioEjecutor);
            }

            if (rpta.Equals("OK", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(this.isNuevo ? "Usuario registrado correctamente." : "Datos del usuario actualizados correctamente.",
                                "SIGECO - Usuarios",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                this.isNuevo = false;
                this.isEditar = false;
                this.Botones();
                this.Limpiar();
                this.Mostrar();
                this.OcultarColumnas();
                this.tabControl1.SelectedIndex = 0; // Volvemos al listado actualizado
            }
            else
            {
                MessageBox.Show("No se pudo guardar:\n" + rpta, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
                
        private void btnEditarUsuarios_Click(object sender, EventArgs e)
        {
            if (this.idUsuarioSeleccionado <= 0)
            {
                MessageBox.Show("Haga doble clic primero sobre un usuario en la pestaña Listado para cargarlo.",
                                "Seleccione un Usuario",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            this.isNuevo = false;
            this.isEditar = true;
            this.Botones();
            this.Habilitar(true);
            this.txtLegajoUsuarios.Focus();
        }

        private void btnCancelarUsuarios_Click(object sender, EventArgs e)
        {
            this.isNuevo = false;
            this.isEditar = false;
            this.Botones();
            this.Limpiar();
            this.Habilitar(false);
        }

        // Botón Eliminar (Baja Lógica -> Activo = 0) en tabPage1
        private void btnEliminarUsuarios_Click(object sender, EventArgs e)
        {
            if (this.dataUsuarios.CurrentRow == null)
            {
                MessageBox.Show("Seleccione primero el usuario que desea dar de baja en el listado.",
                                "Seleccione un Usuario",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            int idUsuario = Convert.ToInt32(this.dataUsuarios.CurrentRow.Cells["id_usuario"].Value);
            string nombreUsuario = Convert.ToString(this.dataUsuarios.CurrentRow.Cells["Usuario"].Value);

            DialogResult confirm = MessageBox.Show(
                $"¿Está seguro que desea dar de baja (desactivar) al usuario \"{nombreUsuario}\"?\nEl usuario quedará INACTIVO pero se conservará todo su historial.",
                "Confirmar Baja Lógica",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                string rpta = NUsuario.Eliminar(idUsuario, this.IdUsuarioEjecutor);
                if (rpta.Equals("OK", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Usuario dado de baja (Inactivo) correctamente.", "Baja Completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Mostrar();
                    this.OcultarColumnas();
                }
                else
                {
                    MessageBox.Show("No se pudo dar de baja el usuario:\n" + rpta, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
               
       
    }
}
