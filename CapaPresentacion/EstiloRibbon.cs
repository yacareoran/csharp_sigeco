using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace CapaPresentacion
{
    public static class EstiloRibbon
    {
        public static readonly Color ColorCinta = Color.FromArgb(212, 229, 249);
        public static readonly Color ColorBordeActivo = Color.FromArgb(141, 178, 227);
        public static readonly Color ColorHoverBoton = Color.FromArgb(186, 214, 247);
        public static readonly Color ColorSeparador = Color.FromArgb(165, 194, 230);
        public static readonly Color ColorTexto = Color.FromArgb(30, 58, 95);

        public static void AplicarCinta(Panel panelCinta, int tamanoIcono = 20)
        {
            if (panelCinta == null) return;

            // Barra celeste fina y elegante (52px de alto)
            panelCinta.Height = 52;
            panelCinta.BackColor = ColorCinta;
            panelCinta.BorderStyle = BorderStyle.None;

            List<Button> botones = panelCinta.Controls
                .OfType<Button>()
                .Where(b => b.Visible)
                .OrderBy(b => b.Left)
                .ToList();

            int posX = 10;

            for (int i = 0; i < botones.Count; i++)
            {
                Button btn = botones[i];
                FormatearBotonCinta(btn, tamanoIcono);

                if (!btn.Text.Contains("\n") && btn.Text.Length > 15)
                {
                    btn.Text = DividirEnDosLineas(btn.Text);
                }

                btn.Size = new Size(102, 44);
                btn.Location = new Point(posX, 4);
                posX += btn.Width + 4;

                // Separador vertical fino entre grupos
                if (i == 3 || i == 5)
                {
                    Panel sep = new Panel();
                    sep.Size = new Size(1, 40);
                    sep.Location = new Point(posX + 2, 6);
                    sep.BackColor = ColorSeparador;
                    panelCinta.Controls.Add(sep);
                    posX += 8;
                }
            }
        }

        public static void FormatearBotonCinta(Button btn, int tamanoIcono = 20)
        {
            btn.Tag = "INACTIVO";
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.Transparent;
            btn.FlatAppearance.MouseOverBackColor = ColorHoverBoton;
            btn.FlatAppearance.MouseDownBackColor = Color.Transparent;

            btn.ForeColor = ColorTexto;
            btn.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular);
            btn.Cursor = Cursors.Hand;

            btn.TextImageRelation = TextImageRelation.ImageBeforeText;
            btn.ImageAlign = ContentAlignment.MiddleLeft;
            btn.TextAlign = ContentAlignment.MiddleCenter;
            btn.Padding = new Padding(4, 2, 4, 2);

            if (btn.Image != null)
            {
                btn.Image = new Bitmap(btn.Image, new Size(tamanoIcono, tamanoIcono));
            }

            btn.Paint -= BotonCinta_Paint;
            btn.Paint += BotonCinta_Paint;
        }

        public static void MarcarBotonActivo(Panel panelCinta, Button botonSeleccionado)
        {
            foreach (Button btn in panelCinta.Controls.OfType<Button>())
            {
                bool esActivo = (btn == botonSeleccionado);
                btn.Tag = esActivo ? "ACTIVO" : "INACTIVO";
                btn.Font = new Font("Segoe UI", 8.25F, esActivo ? FontStyle.Bold : FontStyle.Regular);
                btn.Invalidate();
            }
        }

        private static void BotonCinta_Paint(object sender, PaintEventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null || btn.Tag?.ToString() != "ACTIVO") return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int r = 6;
            Rectangle rect = new Rectangle(1, 1, btn.Width - 3, btn.Height - 3);

            using (GraphicsPath path = CrearRectanguloRedondeado(rect, r))
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    rect, Color.White, Color.FromArgb(228, 240, 253), LinearGradientMode.Vertical))
                {
                    e.Graphics.FillPath(brush, path);
                }

                using (Pen pen = new Pen(ColorBordeActivo, 1))
                {
                    e.Graphics.DrawPath(pen, path);
                }
            }

            int offsetTextoX = 2;
            if (btn.Image != null)
            {
                int imgY = (btn.Height - btn.Image.Height) / 2;
                e.Graphics.DrawImage(btn.Image, 6, imgY);
                offsetTextoX = btn.Image.Width + 8;
            }

            Rectangle rectTexto = new Rectangle(offsetTextoX, 2, btn.Width - offsetTextoX - 2, btn.Height - 4);
            TextRenderer.DrawText(
                e.Graphics,
                btn.Text,
                btn.Font,
                rectTexto,
                btn.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }

        private static GraphicsPath CrearRectanguloRedondeado(Rectangle rect, int radio)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radio * 2;
            path.AddArc(rect.Left, rect.Top, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Top, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.Left, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static string DividirEnDosLineas(string texto)
        {
            string limpio = texto
                .Replace("Notas de Pedido", "Nota Pedido")
                .Replace("Nota de Pedido", "Nota Pedido")
                .Replace("ingresadas por modulo", "por Módulo")
                .Replace("Número de Nota a Pedidos", "N° de Nota")
                .Replace("de ", "");

            int mitad = limpio.Length / 2;
            int espacioMasCercano = limpio.IndexOf(' ', mitad > 2 ? mitad - 2 : 0);

            if (espacioMasCercano > 0)
            {
                return limpio.Substring(0, espacioMasCercano) + "\n" + limpio.Substring(espacioMasCercano + 1);
            }

            return limpio;
        }
    }
}
