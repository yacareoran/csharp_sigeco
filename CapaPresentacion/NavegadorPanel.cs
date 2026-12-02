using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public static class NavegadorPanel
    {
        public static Form Abrir(Form formularioHijo, Panel panelContenedor, ref Form formularioActivo)
        {
            if (formularioActivo != null)
            {
                formularioActivo.Close();
            }

            formularioActivo = formularioHijo;

            // Configuramos el formulario hijo solo para esta instancia incrustada
            formularioHijo.TopLevel = false;
            formularioHijo.FormBorderStyle = FormBorderStyle.None;
            formularioHijo.Dock = DockStyle.Fill;
            formularioHijo.AutoScroll = true;

            // Ocultamos la barra de título personalizada únicamente cuando se abre dentro de un Panel
            foreach (Control ctrl in formularioHijo.Controls)
            {
                if (ctrl.Name.IndexOf("barraTitulo", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    ctrl.Visible = false;
                    break;
                }
            }

            panelContenedor.AutoScroll = true;
            panelContenedor.Controls.Clear();
            panelContenedor.Controls.Add(formularioHijo);
            panelContenedor.Tag = formularioHijo;
            formularioHijo.BringToFront();
            formularioHijo.Show();

            return formularioHijo;
        }
    }
}