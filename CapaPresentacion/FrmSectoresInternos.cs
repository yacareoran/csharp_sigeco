using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FrmSectoresInternos : Form
    {
        private bool isNuevo = false;
        private bool isEditar = false;
        private int idSectorSeleccionado = 0;

        public FrmSectoresInternos()
        {
            InitializeComponent();

            // Limpiamos posibles enganches previos del Diseñador y conectamos cada evento a su botón real
            this.Load -= this.FrmSectoresInternos_Load;
            this.Load += this.FrmSectoresInternos_Load;

            this.txtBuscar.TextChanged -= this.txtBuscar_TextChanged;
            this.txtBuscar.TextChanged += this.txtBuscar_TextChanged;

            this.btnBuscar.Click -= this.btnBuscar_Click;
            this.btnBuscar.Click += this.btnBuscar_Click;

            this.btnNuevoSectoresInternos.Click -= this.btnNuevoSectores_Click;
            this.btnNuevoSectoresInternos.Click += this.btnNuevoSectores_Click;

            this.btnGuardarSectoresInternos.Click -= this.btnGuardarSectores_Click;
            this.btnGuardarSectoresInternos.Click += this.btnGuardarSectores_Click;

            this.btnEditarSectoresInternos.Click -= this.btnEditarSectores_Click;
            this.btnEditarSectoresInternos.Click += this.btnEditarSectores_Click;

            this.btnCancelarSectoresInternos.Click -= this.btnCancelarSectores_Click;
            this.btnCancelarSectoresInternos.Click += this.btnCancelarSectores_Click;

            this.btnEliminarSectoresInternos.Click -= this.btnEliminarSectores_Click;
            this.btnEliminarSectoresInternos.Click += this.btnEliminarSectores_Click;
        }

        // Habilitar los controles del formulario
        private void Habilitar(bool valor)
        {
            this.txtSectoresInternos.ReadOnly = !valor;
        }

        // Habilitar los botones
        private void Botones()
        {
            if (this.isNuevo || this.isEditar)
            {
                this.Habilitar(true);
                this.btnNuevoSectoresInternos.Enabled = false;
                this.btnGuardarSectoresInternos.Enabled = true;
                this.btnEditarSectoresInternos.Enabled = false;
                this.btnCancelarSectoresInternos.Enabled = true;
            }
            else
            {
                this.Habilitar(false);
                this.btnNuevoSectoresInternos.Enabled = true;
                this.btnGuardarSectoresInternos.Enabled = false;
                this.btnEditarSectoresInternos.Enabled = true;
                this.btnCancelarSectoresInternos.Enabled = false;
            }
        }

        // Limpiar todos los controles del formulario
        private void Limpiar()
        {
            this.idSectorSeleccionado = 0;
            this.txtSectoresInternos.Text = string.Empty;
        }

        // Ocultar columnas técnicas y formatear encabezado
        private void OcultarColumnas()
        {
            if (this.dataSectoresInternos.Columns.Contains("id_sectores_internos"))
            {
                this.dataSectoresInternos.Columns["id_sectores_internos"].Visible = false;
            }

            if (this.dataSectoresInternos.Columns.Contains("sectores_internos"))
            {
                this.dataSectoresInternos.Columns["sectores_internos"].HeaderText = "Sector Interno";
                this.dataSectoresInternos.Columns["sectores_internos"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        // Mostrar todos los sectores
        private void Mostrar()
        {
            this.dataSectoresInternos.DataSource = NSectoresInternos.Mostrar();
            this.OcultarColumnas();
            int total = Convert.ToInt32(this.dataSectoresInternos.Rows.Count);
            this.lblTotal.Text = "Total Sectores: " + total;
        }

        // Buscar sectores por nombre
        private void BuscarSectores()
        {
            this.dataSectoresInternos.DataSource = NSectoresInternos.Buscar(this.txtBuscar.Text);
            this.OcultarColumnas();
            int total = Convert.ToInt32(this.dataSectoresInternos.Rows.Count);
            this.lblTotal.Text = "Total Sectores: " + total;
        }

        private void FrmSectoresInternos_Load(object sender, EventArgs e)
        {
            this.Mostrar();
            this.OcultarColumnas();
            this.Habilitar(false);
            this.Botones();

            // Garantiza que el doble clic en cualquier parte de la fila siempre funcione
            this.dataSectoresInternos.CellDoubleClick -= this.dataSectores_CellDoubleClick;
            this.dataSectoresInternos.CellDoubleClick += this.dataSectores_CellDoubleClick;
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            this.BuscarSectores();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string texto = this.txtBuscar.Text.Trim();

            if (string.IsNullOrEmpty(texto))
            {
                this.Mostrar();
                return;
            }

            this.BuscarSectores();

            if (this.dataSectoresInternos.Rows.Count == 0)
            {
                MessageBox.Show($"No se encontró ningún sector con \"{texto}\".",
                                "Sin Resultados",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
        }

        private void btnNuevoSectores_Click(object sender, EventArgs e)
        {
            this.isNuevo = true;
            this.isEditar = false;
            this.Botones();
            this.Limpiar();
            this.Habilitar(true);
            this.txtSectoresInternos.Focus();
        }

        private void dataSectores_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || this.dataSectoresInternos.CurrentRow == null)
                return;

            DataGridViewRow fila = this.dataSectoresInternos.CurrentRow;

            // 1. Guardamos el ID interno del sector seleccionado (clave para Editar / Eliminar)
            int.TryParse(Convert.ToString(fila.Cells["id_sectores_internos"].Value), out this.idSectorSeleccionado);

            // 2. Cargamos el nombre en el TextBox
            this.txtSectoresInternos.Text = Convert.ToString(fila.Cells["sectores_internos"].Value);

            // 3. Cambiamos a la pestaña Mantenimiento
            this.tabControl1.SelectedIndex = 1;
        }

        private void btnGuardarSectores_Click(object sender, EventArgs e)
        {
            string nombreSector = this.txtSectoresInternos.Text.Trim();

            if (string.IsNullOrEmpty(nombreSector))
            {
                MessageBox.Show("Ingrese el nombre del Sector Interno.",
                                "Dato Requerido",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                this.txtSectoresInternos.Focus();
                return;
            }

            string rpta = "";

            if (this.isNuevo)
            {
                rpta = NSectoresInternos.Insertar(nombreSector);
            }
            else if (this.isEditar)
            {
                if (this.idSectorSeleccionado <= 0)
                {
                    MessageBox.Show("Seleccione primero un sector de la grilla Listado con doble clic para editarlo.",
                                    "Aviso",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }
                rpta = NSectoresInternos.Editar(this.idSectorSeleccionado, nombreSector);
            }

            if (rpta.Equals("OK", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(this.isNuevo ? "Sector interno registrado correctamente." : "Sector interno actualizado correctamente.",
                                "SIGECO - Sectores Internos",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                this.isNuevo = false;
                this.isEditar = false;
                this.Botones();
                this.Limpiar();
                this.Mostrar();
                this.tabControl1.SelectedIndex = 0; // Volvemos al listado actualizado
            }
            else
            {
                MessageBox.Show("No se pudo guardar:\n" + rpta, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditarSectores_Click(object sender, EventArgs e)
        {
            if (this.idSectorSeleccionado <= 0)
            {
                MessageBox.Show("Haga doble clic primero sobre un sector en la pestaña Listado para cargarlo.",
                                "Seleccione un Sector",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            this.isNuevo = false;
            this.isEditar = true;
            this.Botones();
            this.Habilitar(true);
            this.txtSectoresInternos.Focus();
        }

        private void btnCancelarSectores_Click(object sender, EventArgs e)
        {
            this.isNuevo = false;
            this.isEditar = false;
            this.Botones();
            this.Limpiar();
            this.Habilitar(false);
        }

        private void btnEliminarSectores_Click(object sender, EventArgs e)
        {
            if (this.dataSectoresInternos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione primero el sector que desea eliminar en el listado.",
                                "Seleccione un Sector",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            int idSector = Convert.ToInt32(this.dataSectoresInternos.CurrentRow.Cells["id_sectores_internos"].Value);
            string nombreSector = Convert.ToString(this.dataSectoresInternos.CurrentRow.Cells["sectores_internos"].Value);

            DialogResult confirm = MessageBox.Show(
                $"¿Está seguro que desea eliminar el sector \"{nombreSector}\"?",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                string rpta = NSectoresInternos.Eliminar(idSector);
                if (rpta.Equals("OK", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Sector eliminado correctamente.", "Eliminación Completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Mostrar();
                }
                else
                {
                    MessageBox.Show("No se pudo eliminar el sector:\n" + rpta, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
