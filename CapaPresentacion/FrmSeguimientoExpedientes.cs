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
    public partial class FrmSeguimientoExpedientes : Form
    {
        public FrmSeguimientoExpedientes()
        {
            InitializeComponent();
            
            // Sacamos el boton restaurar del formulario
            this.barraTituloRibbon1.MostrarMaximizar = false;

            // Sacamos el boton restaurar del formulario
            this.barraTituloRibbon1.MostrarMaximizar = false;

            // --- TU LÍNEA DE COLOR CONFIGURADA EN EL INICIO ---
            this.BackColor = Color.FromArgb(240, 244, 250);

            // --- BORDES ELEGANTES PARA TUS BOTONES ---
            Color colorGrisBorde = Color.FromArgb(160, 180, 210);

            // Botón buscar expediente
            this.btnBuscarExpediente.FlatStyle = FlatStyle.Flat;
            this.btnBuscarExpediente.FlatAppearance.BorderColor = colorGrisBorde;

            // Botón Caneclar
            //this.btnCancelar.FlatStyle = FlatStyle.Flat;
            //this.btnCancelar.FlatAppearance.BorderColor = colorGrisBorde;
        }

        private void FrmSeguimientoExpedientes_Load(object sender, EventArgs e)
        {
            EstiloGrilla.Aplicar(this.dgvExpedientes);
        }
    }
}
