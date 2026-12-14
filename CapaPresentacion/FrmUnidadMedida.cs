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
    public partial class FrmUnidadMedida : Form
    {
        // Propiedad para devolver a FrmNotaPedido el nombre exacto de la unidad recién creada
        public string NuevaMedidaCreada { get; private set; } = string.Empty;

        public FrmUnidadMedida()
        {             
            InitializeComponent();
            // Sacamos el boton restaurar del formulario
            this.barraTituloRibbon1.MostrarMaximizar = false;
            // Botón Agregar Unidad de Medida
            // --- BORDES ELEGANTES PARA TUS BOTONES ---
            Color colorGrisBorde = Color.FromArgb(160, 180, 210);
            this.btnAgregarUnidadMedida.FlatStyle = FlatStyle.Flat;
            this.btnAgregarUnidadMedida.FlatAppearance.BorderColor = colorGrisBorde;
        }

        private void FrmUnidadMedida_Load(object sender, EventArgs e)
        {
            this.txtAgregarUnidadMedida.CharacterCasing = CharacterCasing.Upper;
            this.txtAgregarUnidadMedida.Focus();
        }

        private void btnAgregarUnidadMedida_Click(object sender, EventArgs e)
        {
            string nuevaMedida = this.txtAgregarUnidadMedida.Text.Trim().ToUpper();

            if (string.IsNullOrWhiteSpace(nuevaMedida))
            {
                MessageBox.Show("Ingrese el nombre de la unidad de medida.",
                                "Dato Requerido",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                this.txtAgregarUnidadMedida.Focus();
                return;
            }

            string rpta = NUnidadMedida.Insertar(nuevaMedida);

            if (rpta.Equals("OK", StringComparison.OrdinalIgnoreCase))
            {
                this.NuevaMedidaCreada = nuevaMedida;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                // Muestra el mensaje exacto del SP (por ejemplo, si la unidad ya existe)
                MessageBox.Show(rpta,
                                "Aviso",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                this.txtAgregarUnidadMedida.SelectAll();
                this.txtAgregarUnidadMedida.Focus();
            }
        }
    }
}
