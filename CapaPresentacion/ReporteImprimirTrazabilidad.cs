using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public class ReporteImprimirTrazabilidad
    {
        private readonly string _nroExpediente;
        private readonly string _caratula;
        private readonly string _sectorIniciador;
        private readonly string _sectorActual;
        private readonly string _notasPedido;
        private readonly DataTable _dtTrazabilidad;
        private int _indiceFilaActual = 0;

        public ReporteImprimirTrazabilidad(
            string nroExpediente,
            string caratula,
            string sectorIniciador,
            string sectorActual,
            string notasPedido,
            DataTable dtTrazabilidad)
        {
            _nroExpediente = nroExpediente;
            _caratula = caratula;
            _sectorIniciador = sectorIniciador;
            _sectorActual = sectorActual;
            _notasPedido = notasPedido;
            _dtTrazabilidad = dtTrazabilidad;
        }

        public void MostrarVistaPrevia()
        {
            if (_dtTrazabilidad == null || _dtTrazabilidad.Rows.Count == 0)
            {
                MessageBox.Show("El expediente seleccionado no posee movimientos registrados para imprimir.",
                                "Sin Trazabilidad",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                return;
            }

            _indiceFilaActual = 0;

            PrintDocument pd = new PrintDocument();
            pd.DocumentName = $"Trazabilidad_Expte_{_nroExpediente}";
            // Hoja A4 Apaisada (Horizontal) para que entren cómodas todas las columnas de pases y comentarios
            pd.DefaultPageSettings.Landscape = true;
            pd.DefaultPageSettings.Margins = new Margins(40, 40, 40, 40);
            pd.PrintPage += Pd_PrintPage;

            using (PrintPreviewDialog preview = new PrintPreviewDialog())
            {
                preview.Document = pd;
                preview.WindowState = FormWindowState.Maximized;
                preview.Text = $"Vista Previa - Hoja de Ruta Expediente N° {_nroExpediente}";
                preview.ShowDialog();
            }
        }

        private void Pd_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            int margenIzq = e.MarginBounds.Left;
            int margenSup = e.MarginBounds.Top;
            int anchoUtil = e.MarginBounds.Width;
            int limiteInferior = e.MarginBounds.Bottom - 30;
            int y = margenSup;

            Font fontMembrete = new Font("Arial", 8.5F, FontStyle.Bold);
            Font fontFecha = new Font("Times New Roman", 10.5F, FontStyle.Regular);
            Font fontTitulo = new Font("Times New Roman", 14F, FontStyle.Bold | FontStyle.Underline);
            Font fontEtiqueta = new Font("Times New Roman", 10.5F, FontStyle.Bold);
            Font fontValor = new Font("Times New Roman", 10.5F, FontStyle.Regular);
            Font fontTablaHeader = new Font("Arial", 8.5F, FontStyle.Bold);
            Font fontTablaCelda = new Font("Arial", 8F, FontStyle.Regular);

            CultureInfo cultura = new CultureInfo("es-ES");
            string fechaActual = "Salta, " + DateTime.Now.ToString("d 'de' MMMM 'de' yyyy - HH:mm", cultura) + " hs.";

            // 1. Membrete Institucional y Fecha
            g.DrawString("SERVICIO PENITENCIARIO DE LA PROVINCIA DE SALTA\nSISTEMA DE GESTIÓN DE COMPRAS Y EXPEDIENTES (SIGECO)", fontMembrete, Brushes.Black, margenIzq, y);
            SizeF tamFecha = g.MeasureString(fechaActual, fontFecha);
            g.DrawString(fechaActual, fontFecha, Brushes.Black, margenIzq + anchoUtil - tamFecha.Width, y);
            y += 38;

            // 2. Título Centrado
            string titulo = "HOJA DE RUTA Y TRAZABILIDAD DE EXPEDIENTE";
            SizeF tamTitulo = g.MeasureString(titulo, fontTitulo);
            g.DrawString(titulo, fontTitulo, Brushes.Black, margenIzq + (anchoUtil - tamTitulo.Width) / 2, y);
            y += 30;

            // 3. Recuadro de Datos Cabecera del Expediente
            Rectangle rectCabecera = new Rectangle(margenIzq, y, anchoUtil, 72);
            g.FillRectangle(new SolidBrush(Color.FromArgb(242, 246, 252)), rectCabecera);
            g.DrawRectangle(Pens.Black, rectCabecera);

            int yCab = y + 6;
            g.DrawString($"Expediente N°: {_nroExpediente}", fontEtiqueta, Brushes.Black, margenIzq + 8, yCab);
            g.DrawString($"Notas de Pedido: {_notasPedido}", fontValor, Brushes.Black, margenIzq + 320, yCab);
            yCab += 20;

            g.DrawString($"Sector Iniciador: {_sectorIniciador}", fontValor, Brushes.Black, margenIzq + 8, yCab);
            g.DrawString($"Ubicación Actual: {_sectorActual}", fontEtiqueta, Brushes.Black, margenIzq + 320, yCab);
            yCab += 20;

            string caratulaTexto = $"Carátula: {_caratula}";
            g.DrawString(caratulaTexto, fontValor, Brushes.Black, new RectangleF(margenIzq + 8, yCab, anchoUtil - 16, 22));

            y += 84;

            // 4. Encabezados de la Tabla de Movimientos (7 columnas)
            int[] anchos = { 105, 155, 155, 105, 110, 125, anchoUtil - 755 };
            string[] titulosCol = { "Fecha Envío", "Sector Origen", "Sector Destino", "Estado", "Enviado Por", "Recibido Por / Fecha", "Comentario / Providencia" };

            int altoHeader = 26;
            int xCol = margenIzq;
            for (int c = 0; c < titulosCol.Length; c++)
            {
                Rectangle rHead = new Rectangle(xCol, y, anchos[c], altoHeader);
                g.FillRectangle(new SolidBrush(Color.FromArgb(220, 232, 247)), rHead);
                g.DrawRectangle(Pens.Black, rHead);

                StringFormat sfHead = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(titulosCol[c], fontTablaHeader, Brushes.Black, rHead, sfHead);
                xCol += anchos[c];
            }
            y += altoHeader;

            // 5. Filas de Trazabilidad (con altura dinámica según el largo del comentario)
            while (_indiceFilaActual < _dtTrazabilidad.Rows.Count)
            {
                DataRow row = _dtTrazabilidad.Rows[_indiceFilaActual];

                string fechaEnvio = row["Fecha_Envio"]?.ToString() ?? "";
                string origen = row["Sector_Origen"]?.ToString() ?? "";
                string destino = row["Sector_Destino"]?.ToString() ?? "";
                string estado = row["Estado"]?.ToString() ?? "";
                string enviadoPor = row["Enviado_Por"]?.ToString() ?? "";
                string recibidoPor = row["Recibido_Por"]?.ToString() ?? "";
                string fechaRec = _dtTrazabilidad.Columns.Contains("Fecha_Recepcion") ? (row["Fecha_Recepcion"]?.ToString() ?? "") : "";
                string infoRecepcion = (fechaRec != "-" && !string.IsNullOrWhiteSpace(fechaRec))
                    ? $"{recibidoPor}\n({fechaRec})"
                    : recibidoPor;
                string comentario = row["Comentario"]?.ToString() ?? "";

                string[] valores = { fechaEnvio, origen, destino, estado, enviadoPor, infoRecepcion, comentario };

                // Calculamos el alto necesario para que no se corte ningún comentario ni nombre de sector
                int altoFila = 26;
                for (int c = 0; c < valores.Length; c++)
                {
                    SizeF med = g.MeasureString(valores[c], fontTablaCelda, anchos[c] - 6);
                    int altoNecesario = (int)Math.Ceiling(med.Height) + 8;
                    if (altoNecesario > altoFila) altoFila = altoNecesario;
                }

                // Si no entra en esta hoja, saltamos a la siguiente página
                if (y + altoFila > limiteInferior)
                {
                    e.HasMorePages = true;
                    return;
                }

                xCol = margenIzq;
                for (int c = 0; c < valores.Length; c++)
                {
                    Rectangle rCell = new Rectangle(xCol, y, anchos[c], altoFila);
                    g.DrawRectangle(Pens.Black, rCell);

                    RectangleF rTexto = new RectangleF(xCol + 3, y + 3, anchos[c] - 6, altoFila - 6);
                    StringFormat sfCell = new StringFormat
                    {
                        Alignment = (c == 0 || c == 3) ? StringAlignment.Center : StringAlignment.Near,
                        LineAlignment = StringAlignment.Center
                    };
                    g.DrawString(valores[c], fontTablaCelda, Brushes.Black, rTexto, sfCell);
                    xCol += anchos[c];
                }

                y += altoFila;
                _indiceFilaActual++;
            }

            // 6. Pie de página
            g.DrawString("Documento generado por Sistema SIGECO - Uso Interno Oficial", fontMembrete, Brushes.DimGray, margenIzq, limiteInferior + 8);
            e.HasMorePages = false;
        }
    }
}
