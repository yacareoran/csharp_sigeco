using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public static class EstiloGrilla
    {
        public static void Aplicar(DataGridView dgv)
        {
            if (dgv == null) return;

            // 1. Fondo blanco puro en toda la grilla y renglones
            dgv.BackgroundColor = Color.White;
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.RowsDefaultCellStyle.BackColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.White;

            // 2. Líneas de renglones y columnas en celeste suave
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgv.GridColor = Color.FromArgb(185, 209, 234);

            // 3. Encabezados estilo clásico limpio
            dgv.EnableHeadersVisualStyles = true;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Raised;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeight = 26;

            // 4. Margen izquierdo visible para que aparezca la flechita triangular negra
            dgv.RowHeadersVisible = true;
            dgv.RowHeadersWidth = 25;
            dgv.RowTemplate.Height = 22;

            // 5. Selección de fila completa en celeste más intenso y bien visible
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(153, 209, 255);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.BorderStyle = BorderStyle.Fixed3D;
        }

        public static void AplicarATodas(Control contenedor)
        {
            foreach (Control ctrl in contenedor.Controls)
            {
                if (ctrl is DataGridView dgv)
                {
                    Aplicar(dgv);
                }
                else if (ctrl.HasChildren)
                {
                    AplicarATodas(ctrl);
                }
            }
        }
    }
}