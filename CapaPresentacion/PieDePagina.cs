using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public static class PieDePagina
    {
        public static void Aplicar(Form formulario, string nombreUsuario, string version = "SIGECO v1.0", string institucion = "Servicio Penitenciario de la Provincia de Salta")
        {
            if (formulario == null) return;

            // Evitamos duplicar si ya existe un pie de página
            if (formulario.Controls["statusPieSigeco"] != null) return;

            StatusStrip status = new StatusStrip();
            status.Name = "statusPieSigeco";
            status.Dock = DockStyle.Bottom;
            status.BackColor = Color.FromArgb(182, 211, 245); // Celeste más potente y nítido
            status.RenderMode = ToolStripRenderMode.Professional; // Evita que Windows lo pinte gris claro
            status.SizingGrip = false;
            status.Padding = new Padding(6, 3, 10, 3);
            status.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);


            // 1. Sesión de usuario
            ToolStripStatusLabel lblUsuario = new ToolStripStatusLabel();
            lblUsuario.Text = $"Sesión de usuario [{(string.IsNullOrWhiteSpace(nombreUsuario) ? "OPERADOR" : nombreUsuario.ToUpper())}]";
            lblUsuario.ForeColor = Color.FromArgb(30, 58, 95);
            lblUsuario.BorderSides = ToolStripStatusLabelBorderSides.Right;
            lblUsuario.BorderStyle = Border3DStyle.Etched;
            lblUsuario.Padding = new Padding(4, 0, 12, 0);

            // 2. Versión del software
            ToolStripStatusLabel lblVersion = new ToolStripStatusLabel();
            lblVersion.Text = $"Versión del software [{version}]";
            lblVersion.ForeColor = Color.FromArgb(30, 58, 95);
            lblVersion.BorderSides = ToolStripStatusLabelBorderSides.Right;
            lblVersion.BorderStyle = Border3DStyle.Etched;
            lblVersion.Padding = new Padding(10, 0, 12, 0);

            // 3. Institución / Sector (ocupa el espacio central y empuja el reloj a la derecha)
            ToolStripStatusLabel lblCentro = new ToolStripStatusLabel();
            lblCentro.Text = institucion;
            lblCentro.ForeColor = Color.FromArgb(55, 75, 105);
            lblCentro.Spring = true;
            lblCentro.TextAlign = ContentAlignment.MiddleCenter;

            // 4. Fecha y hora en vivo a la derecha (formato idéntico a la captura: 2026-12-02 miércoles 13:41:03)
            ToolStripStatusLabel lblFechaHora = new ToolStripStatusLabel();
            lblFechaHora.ForeColor = Color.FromArgb(30, 58, 95);
            lblFechaHora.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblFechaHora.BorderStyle = Border3DStyle.Etched;
            lblFechaHora.Padding = new Padding(12, 0, 4, 0);

            CultureInfo culturaEs = new CultureInfo("es-AR");
            lblFechaHora.Text = DateTime.Now.ToString("yyyy-MM-dd dddd HH:mm:ss", culturaEs);

            status.Items.Add(lblUsuario);
            status.Items.Add(lblVersion);
            status.Items.Add(lblCentro);
            status.Items.Add(lblFechaHora);

            // Reloj automático que actualiza los segundos en vivo y se limpia al cerrar el formulario
            Timer reloj = new Timer();
            reloj.Interval = 1000;
            reloj.Tick += (s, e) =>
            {
                if (!lblFechaHora.IsDisposed)
                {
                    lblFechaHora.Text = DateTime.Now.ToString("yyyy-MM-dd dddd HH:mm:ss", culturaEs);
                }
            };
            reloj.Start();

            formulario.FormClosed += (s, e) =>
            {
                reloj.Stop();
                reloj.Dispose();
            };

            formulario.Controls.Add(status);
        }
    }
}
