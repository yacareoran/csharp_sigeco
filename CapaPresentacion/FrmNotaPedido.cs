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
using CapaDatos;
using System.Collections;
using System.Globalization;
using PdfiumViewer;
using System.IO;
using CapaPresentacion.Reporte.Formulario_Pedido;
//using iTextSharp.text.pdf;
using iTextSharp.text;
using System.Data.OleDb;


namespace CapaPresentacion
{
    public partial class FrmNotaPedido : Form
    {
        DPedido dPedido = new DPedido();
        DDetalle dDetalle = new DDetalle();
        ImprimirPedido iMprimirPedido = new ImprimirPedido();

        public FrmNotaPedido()
        {
            InitializeComponent();
            // Sacamos el boton restaurar del formulario
            this.barraTituloRibbon1.MostrarMaximizar = false;

            // --- TU LÍNEA DE COLOR CONFIGURADA EN EL INICIO ---
            this.BackColor = Color.FromArgb(240, 244, 250);

            // --- BORDES ELEGANTES PARA TUS BOTONES ---
            Color colorGrisBorde = Color.FromArgb(160, 180, 210);

            // Botón Cargar
            this.btnCargarUnidadMedida.FlatStyle = FlatStyle.Flat;
            this.btnCargarUnidadMedida.FlatAppearance.BorderColor = colorGrisBorde;

            // Botón exportar a Excel
            this.btnExportarPlantillaExcel.FlatStyle = FlatStyle.Flat;
            this.btnExportarPlantillaExcel.FlatAppearance.BorderColor = colorGrisBorde;

            // Botón Impñortar archivo excel
            this.btnImportarExcel.FlatStyle = FlatStyle.Flat;
            this.btnImportarExcel.FlatAppearance.BorderColor = colorGrisBorde;

            // Botón Quitar renglón
            this.btnQuitarRenglon.FlatStyle = FlatStyle.Flat;
            this.btnQuitarRenglon.FlatAppearance.BorderColor = colorGrisBorde;

            // Botón Registrar Pedido
            this.btnRegistrarPedido.FlatStyle = FlatStyle.Flat;
            this.btnRegistrarPedido.FlatAppearance.BorderColor = colorGrisBorde;


            // (Repite estas dos líneas para cada botón de tu menú principal...)

            this.LlenarComboUnidadMedida();
            this.LlenarComboRubro();
            this.LlenarComboCaracterPedido();
            this.LlenarComboOrganismo();
            this.LlenarComboSectores();
        }

        private List<DVentas> lst = new List<DVentas>();

        //metodo mostrar
        private void MostrarUnidadMedida()
        {


            // Configurar la columna ComboBox
            /*DataGridViewComboBoxColumn comboBoxColumn = new DataGridViewComboBoxColumn();
            comboBoxColumn.DataSource = NUnidadMedida.Mostrar(); // Fuente de datos del ComboBox
            comboBoxColumn.DisplayMember = "medida";    // Propiedad a mostrar en el desplegable
            comboBoxColumn.ValueMember = "id_unidad_medida";
            // Añadir la columna al DataGridView
            MessageBox.Show("Llenar combo");
            dgvAgregarNotaPedido.Columns.Add(comboBoxColumn);
            //dgvDatos.Rows[0].Cells[1].Value.ToString()*/


        }

        private void limpiarcomandos()
        {
            txtCantidad.Text = string.Empty;
            txtConcepto.Text = string.Empty;
            txtPrecioUnitario.Text = string.Empty;

        }
        //metodo cargar unidad medida
        private void CargarUnidad_Medida()
        {
            // ------------------------------------------------------------------------
            // 1. VALIDACIONES DE CAMPOS VACÍOS (Obligatorios)
            // ------------------------------------------------------------------------

            // Validar que txtCantidad no esté vacío (necesario para las conversiones de abajo)
            if (string.IsNullOrWhiteSpace(this.txtCantidad.Text))
            {
                MessageBox.Show("Por favor, ingrese la cantidad.", "Campo Requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.txtCantidad.Focus();
                return;
            }

            // Validar que txtConcepto no esté vacío
            if (string.IsNullOrWhiteSpace(this.txtConcepto.Text))
            {
                MessageBox.Show("Por favor, ingrese el concepto.", "Campo Requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.txtConcepto.Focus();
                return; // Frena la ejecución del método
            }

            // Validar que txtPrecioUnitario no esté vacío
            if (string.IsNullOrWhiteSpace(this.txtPrecioUnitario.Text))
            {
                MessageBox.Show("Por favor, ingrese el precio unitario.", "Campo Requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.txtPrecioUnitario.Focus();
                return;
            }


            // Validar que cmbSubrubro tenga algo seleccionado
            if (this.cmbSubrubro.SelectedIndex == -1 || string.IsNullOrWhiteSpace(this.cmbSubrubro.Text))
            {
                MessageBox.Show("Por favor, seleccione un Subrubro.", "Campo Requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.cmbRubro.Select();
                this.cmbRubro.Focus();
                if (this.cmbSector.DropDownStyle == ComboBoxStyle.DropDownList) this.cmbRubro.DroppedDown = true;
                return;
            }


            // ------------------------------------------------------------------------
            // 2. PREGUNTAS DE CONFIRMACIÓN (¿Está seguro?)
            // ------------------------------------------------------------------------

            // Confirmación de Unidad de Medida
            DialogResult resultUnidad = MessageBox.Show(
                $"¿Está seguro que desea elegir la unidad de medida '{this.cmbUnidadMedida.Text}'?",
                "Confirmar Unidad",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultUnidad == DialogResult.No)
            {
                this.cmbUnidadMedida.Focus();
                this.cmbUnidadMedida.Select(); // <-- Asegura el foco visual
                return;
            }

            // Confirmación de Subrubro
            DialogResult resultSubrubro = MessageBox.Show(
                $"¿Está seguro que el Subrubro seleccionado '{this.cmbSubrubro.Text}' es el correcto?",
                "Confirmar Subrubro",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultSubrubro == DialogResult.No)
            {
                // 1. Le asignamos la selección activa del control
                this.cmbSubrubro.Select();
                this.cmbSubrubro.Focus();

                // 2. OBLIGAMOS a que se abra la lista desplegable (Esencial para DropDownList)
                // Al abrirse, el usuario verá inmediatamente el cambio de foco y sabrá que debe corregirlo aquí
                this.cmbSubrubro.DroppedDown = true;

                return;
            }

            // ------------------------------------------------------------------------
            // 3. PROCESAMIENTO DE LOS DATOS (Tu código original optimizado)
            // ------------------------------------------------------------------------
            DPedido P = new DPedido();
            DVentas Ventas = new DVentas();
            DDetalle Detalle1 = new DDetalle();
            decimal Subtotal = 0;

            try
            {
                Ventas.Cantidad = Convert.ToInt32(this.txtCantidad.Text.Trim());
                Ventas.Unidad = this.cmbUnidadMedida.Text;
                Ventas.Concepto = this.txtConcepto.Text.Trim();
                Ventas.Precio_unitario = Convert.ToDecimal(this.txtPrecioUnitario.Text.Trim());

                Ventas.Rubro = this.cmbRubro.Text;
                Ventas.Subrubro = this.cmbSubrubro.Text;

                // Validamos que los SelectedValue no sean nulos antes de convertir
                if (this.cmbRubro.SelectedValue != null)
                    Ventas.Rubro_id = Convert.ToInt32(this.cmbRubro.SelectedValue);

                if (this.cmbSubrubro.SelectedValue != null)
                    Ventas.Subrubro_id = Convert.ToInt32(this.cmbSubrubro.SelectedValue);

                // Uso de InvariantCulture para evitar problemas con puntos y comas según la región de la PC
                decimal precio = decimal.Parse(this.txtPrecioUnitario.Text.Trim(), CultureInfo.InvariantCulture);
                Ventas.Subtotal = precio * Convert.ToInt32(this.txtCantidad.Text.Trim());

                lst.Add(Ventas);
                LlenarGrilla();

                MessageBox.Show("¡Detalle cargado con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Te agregué 'ex.Message' para que si falla el bloque, sepas exactamente por qué saltó el catch
                MessageBox.Show("Ocurrió un error al procesar los datos: " + ex.Message, "Error Interno", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        //Imprimir Pedido
        private void ImprimirPedido(int id_pedido)
        {//inicio Método imprimir pedido
            //NPedido nPedido = new NPedido();
            NReportes nReportes = new NReportes();
            //DPedido dPedido = new DPedido();
            DReportes dPedido = new DReportes();
            DDetalle dDetalle = new DDetalle();

            //DataTable pedidoxId = NPedido.BuscarxId(id_pedido);
            DataTable pedidoxId = NReportes.BuscarxId(id_pedido);
            DataTable nDetalle = NDetalle.BuscarDetalles(id_pedido);

            //MessageBox.Show("El caracacter de la compra es: " ) + " " + pedidoxId.Columns[1]


            // Generar PDF en memoria
            MemoryStream msOriginal = ReporteImprimirPedido.RepPdfInternosVinculados(iMprimirPedido, pedidoxId, nDetalle);

            // Clonar el stream para que PdfiumViewer pueda cerrarlo sin afectar el original
            MemoryStream ms = new MemoryStream(msOriginal.ToArray());

            PdfDocument pdfDocument = null;

            try
            {
                pdfDocument = PdfDocument.Load(ms);

                Form formVisor = new Form
                {
                    Text = "Vista previa PDF",
                    Width = 800,
                    Height = 600
                };

                PdfViewer pdfViewer = new PdfViewer
                {
                    Dock = DockStyle.Fill,
                    Document = pdfDocument
                };

                formVisor.Controls.Add(pdfViewer);

                formVisor.FormClosed += (s, args) =>
                {
                    // Liberar recursos al cerrar el visor
                    pdfViewer.Document.Dispose();
                    pdfViewer.Dispose();
                    formVisor.Dispose();
                    ms.Dispose();
                    pdfDocument = null;
                };

                formVisor.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar PDF: " + ex.Message);
                ms.Dispose();
                pdfDocument?.Dispose();
            }
        }//fin metodo imprimir pedido

        //Inicio metodo LlenarGrilla
        private void LlenarGrilla()
        {//inicio metodo llenar grilla

            Decimal SumaSubTotal = 0; Decimal SumaTotal = 0; Decimal SumaIva = 0; decimal Subtotal = 0;
            dgvAgregarNotaPedido.Rows.Clear();
            //contador = lst.Count;
            for (int i = 0; i < lst.Count; i++)
            //while (i <= lst.Count)
            {
                dgvAgregarNotaPedido.Rows.Add();
                dgvAgregarNotaPedido.Rows[i].Cells[0].Value = lst[i].Cantidad;
                dgvAgregarNotaPedido.Rows[i].Cells[1].Value = lst[i].Unidad;
                dgvAgregarNotaPedido.Rows[i].Cells[2].Value = lst[i].Concepto;
                dgvAgregarNotaPedido.Rows[i].Cells[3].Value = lst[i].Precio_unitario;
                dgvAgregarNotaPedido.Rows[i].Cells[4].Value = lst[i].Rubro;
                dgvAgregarNotaPedido.Rows[i].Cells[5].Value = lst[i].Subrubro;
                dgvAgregarNotaPedido.Rows[i].Cells[7].Value = lst[i].Rubro_id;
                dgvAgregarNotaPedido.Rows[i].Cells[8].Value = lst[i].Subrubro_id;
                //dgvAgregarNotaPedido.Rows[i].Cells[5].Value = lst[i].Subtotal;
                Subtotal = Convert.ToDecimal(lst[i].Precio_unitario) * Convert.ToDecimal(dgvAgregarNotaPedido.Rows[i].Cells[0].Value);
                dgvAgregarNotaPedido.Rows[i].Cells[6].Value = Subtotal;
                //SumaSubTotal += Convert.ToDecimal(dataVentas.Rows[i].Cells[4].Value);

                SumaSubTotal += Convert.ToDecimal(dgvAgregarNotaPedido.Rows[i].Cells[6].Value);
            }

            limpiarcomandos();
            SumaTotal += SumaSubTotal;
            this.txtPrecioTotalEstimado.Text = Convert.ToString(Convert.ToDecimal(SumaTotal));
            //dgvAgregarNotaPedido.ClearSelection();





            //MessageBox.Show("Ingreso al metodo LlenarGrilla()");
        }//fin metodo llenar grilla
        private void FrmNotaPedido_Load(object sender, EventArgs e)
        {
            this.LlenarComboOrganismo();

        }

        //metodos llenar combobox
        private void LlenarComboUnidadMedida()
        {
            this.cmbUnidadMedida.DataSource = NUnidadMedida.Mostrar();
            this.cmbUnidadMedida.ValueMember = "id_unidad_medida";
            this.cmbUnidadMedida.DisplayMember = "medida";
            this.cmbUnidadMedida.SelectedIndex = 1;
        }

        private void LlenarComboCaracterPedido()
        {
            this.cmbCaracterCompra.DataSource = NCaracterPedido.Mostrar();
            this.cmbCaracterCompra.ValueMember = "id_caracter_pedido";
            this.cmbCaracterCompra.DisplayMember = "caracter_pedido";
            this.cmbCaracterCompra.SelectedIndex = 1;
        }

        private void LlenarComboOrganismo()
        {
            //this.cmbOrganismoPedido.ValueMember = "id_organismo";
            //this.cmbOrganismoPedido.DisplayMember = "organismo";
            //this.cmbOrganismoPedido.DataSource = NOrganismo.Mostrar();
            //this.cmbOrganismoPedido.SelectedIndex = 1;

            DataTable dt = NOrganismo.Mostrar();

            // 2. Validamos que la base de datos no haya devuelto algo vacío
            if (dt != null && dt.Rows.Count > 0)
            {
                // 3. Asignamos primero la fuente de datos
                this.cmbOrganismoPedido.DataSource = dt;

                // 4. Mapeamos las columnas de tu tabla SQL
                this.cmbOrganismoPedido.ValueMember = "id_organismo";
                this.cmbOrganismoPedido.DisplayMember = "organismo";

                // 5. Arranca seleccionando el PRIMER elemento de la lista de forma segura
                this.cmbOrganismoPedido.SelectedIndex = 0;
            }
            else
            {
                // Opcional: Si no hay rubros, puedes limpiar el combo o dejarlo vacío
                this.cmbOrganismoPedido.DataSource = null;
                this.cmbOrganismoPedido.SelectedIndex = -1;
            }




        }

        private void LlenarComboSectores()
        {
            this.cmbSector.ValueMember = "id_sector";
            this.cmbSector.DisplayMember = "sector";
            this.cmbSector.DataSource = NSectores.Mostrar();
            this.cmbSector.SelectedIndex = 1;
        }

        private void LlenarComboRubro()
        {

            DataTable dt = NRubro.Mostrar();

            // 2. Validamos que la base de datos no haya devuelto algo vacío
            if (dt != null && dt.Rows.Count > 0)
            {
                // 3. Asignamos primero la fuente de datos
                this.cmbRubro.DataSource = dt;

                // 4. Mapeamos las columnas de tu tabla SQL
                this.cmbRubro.ValueMember = "id_rubro";
                this.cmbRubro.DisplayMember = "rubro";

                // 5. Arranca seleccionando el PRIMER elemento de la lista de forma segura
                this.cmbRubro.SelectedIndex = 0;
            }
            else
            {
                // Opcional: Si no hay rubros, puedes limpiar el combo o dejarlo vacío
                this.cmbRubro.DataSource = null;
                this.cmbRubro.SelectedIndex = -1;
            }
        }

        private void dgvAgregarNotaPedido_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void LimpiarPedido()
        {
            // dataCliente.Rows.Clear();
            txtObservaciones.Text = string.Empty;
            txtPedido.Clear();
            txtPrecioTotalEstimado.Clear();
            dgvAgregarNotaPedido.Rows.Clear();
            this.lst.Clear();
        }
        private void btnRegistrarPedido_Click(object sender, EventArgs e)
        {//inicio boton registrar pedido 

            ArrayList productos_cantidades = new ArrayList();
            int posicion;
            int l = 0;
            int mostrarArraylist = 0;
            int claveventa = 0;
            string rpta = "";
            int habilitado = 1;
            int tipo_pago = 0;
            string rpta_stock = "";
            string rpta_bitacora = "";
            string rptaFactura = "";
            int k = 0;

            // =========================================================================
            // 0. VALIDACIÓN DE SEGURIDAD: VERIFICAR QUE LA GRILLA TENGA PRODUCTOS
            // =========================================================================
            if (this.dgvAgregarNotaPedido.Rows.Count == 0)
            {
                MessageBox.Show("No se puede registrar el pedido porque la lista de pruductos está vacía. Por favor, cargue al menos un artículo antes de continuar.",
                                "Lista de Productos Vacía",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                // Mandamos el foco al primer campo de la carga para ayudar al usuario
                this.txtCantidad.Focus();
                return; // Frena y evita que el programa intente guardar nada
            }

            // =========================================================================
            // 1. PRIMERA VALIDACIÓN: CAMPOS VACÍOS O SELECCIONES INVÁLIDAS
            // =========================================================================

            // Validar Nombre/Número de Pedido
            if (string.IsNullOrWhiteSpace(this.txtPedido.Text))
            {
                MessageBox.Show("El campo de Pedido no puede estar vacío.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.txtPedido.Focus();
                return;
            }

            // Validar ComboBox del Sector (Asegura que haya seleccionado algo real)
            if (this.cmbSector.SelectedIndex == -1 || this.cmbSector.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar un Sector válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.cmbOrganismoPedido.Select();
                this.cmbOrganismoPedido.Focus();
                if (this.cmbOrganismoPedido.DropDownStyle == ComboBoxStyle.DropDownList) this.cmbOrganismoPedido.DroppedDown = true;
                return;
            }

            // Validar ComboBox del Carácter de Compra
            if (this.cmbCaracterCompra.SelectedIndex == -1 || this.cmbCaracterCompra.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar un Carácter de Compra válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.cmbCaracterCompra.Select();
                this.cmbCaracterCompra.Focus();
                if (this.cmbCaracterCompra.DropDownStyle == ComboBoxStyle.DropDownList) this.cmbCaracterCompra.DroppedDown = true;
                return;
            }

            // Validar Observaciones Vacías (Pregunta al usuario)
            if (string.IsNullOrWhiteSpace(this.txtObservaciones.Text))
            {
                DialogResult resultObs = MessageBox.Show(
                    "El campo de Observaciones está vacío. ¿Desea ingresar una observación?",
                    "Observaciones Vacías",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultObs == DialogResult.No)
                {
                    // Si elige NO, autocompletamos con "sin observaciones"
                    this.txtObservaciones.Text = "sin observaciones";
                }
                else
                {
                    // Si elige SÍ, mandamos el foco para que escriba y detenemos la ejecución
                    this.txtObservaciones.Focus();
                    return;
                }
            }

            // =========================================================================
            // 2. SEGUNDA VALIDACIÓN: CONFIRMACIÓN DE VALORES CORRECTOS (UX CON FOCO CORREGIDO)
            // =========================================================================

            // Confirmar Carácter de Compra
            DialogResult confCaracter = MessageBox.Show(
                $"¿Está seguro que el Carácter de Compra '{this.cmbCaracterCompra.Text}' es el correcto?",
                "Confirmar Carácter de Compra",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confCaracter == DialogResult.No)
            {
                this.cmbCaracterCompra.Select();
                this.cmbCaracterCompra.Focus();
                if (this.cmbCaracterCompra.DropDownStyle == ComboBoxStyle.DropDownList) this.cmbCaracterCompra.DroppedDown = true;
                return;
            }

            // Confirmar Sector
            DialogResult confSector = MessageBox.Show(
                $"¿Está seguro que el Sector seleccionado '{this.cmbSector.Text}' es el correcto?",
                "Confirmar Sector",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confSector == DialogResult.No)
            {
                this.cmbSector.Select();
                this.cmbSector.Focus();
                if (this.cmbSector.DropDownStyle == ComboBoxStyle.DropDownList) this.cmbSector.DroppedDown = true;
                return;
            }


            // =========================================================================
            // 3. PROCESAMIENTO GENERAL DE LA SOLICITUD (Tu código lógico original)
            // =========================================================================
            if (dgvAgregarNotaPedido.Rows.Count > 0)
            {//boton productos

                DateTime fechaEspecifica = new DateTime(2025, 12, 25); // Año, mes, día
                string id_pedido;
                int numero_transaccion_maxima = NPedido.BuscarNumeroTransaccion();
                int numero_transaccion = numero_transaccion_maxima + 1;

                MessageBox.Show("numero maximo de transaccion es: " + " " + numero_transaccion_maxima);

                id_pedido = Convert.ToString(this.txtPedido.Text);

                // Se envía el texto de observaciones (que si vino vacío, ya vale "sin observaciones")
                //rptaFactura = NPedido.Insertar(500, Convert.ToString(this.txtPedido.Text), "12/10/2005", 1, Convert.ToInt32(this.txtIdUsuario.Text), Convert.ToInt32(numero_transaccion), Convert.ToInt32(this.cmbCaracterCompra.SelectedValue), 1, Convert.ToInt32(this.cmbSector.SelectedValue), Convert.ToInt32(this.txtIdUsuario.Text), Convert.ToString(this.txtObservaciones.Text), Convert.ToInt32(this.cmbSector.SelectedValue), Convert.ToInt32(this.cmbOrganismoPedido.SelectedValue), Convert.ToInt32(this.cmbSector.SelectedValue));
                rptaFactura = NPedido.Insertar(500, Convert.ToString(this.txtPedido.Text), "12/10/2005", 1, Convert.ToInt32(this.txtIdUsuario.Text), Convert.ToInt32(numero_transaccion), Convert.ToInt32(this.cmbCaracterCompra.SelectedValue), 1, Convert.ToInt32(this.cmbSector.SelectedValue), Convert.ToInt32(this.txtIdUsuario.Text), Convert.ToString(this.txtObservaciones.Text), Convert.ToInt32(this.cmbSector.SelectedValue), Convert.ToInt32(this.cmbOrganismoPedido.SelectedValue), Convert.ToInt32(this.txtIdSectoresInternos.Text));

                int legajo_usuario = Convert.ToInt32(this.txtLegajo.Text);
                //MessageBox.Show("El id del organismo es: " + " " + Convert.ToInt32(this.cmbOrganismoPedido.SelectedValue));
                //MessageBox.Show("El id del sector es: " + " " + Convert.ToInt32(this.cmbSector.SelectedValue));
                //MessageBox.Show("La repuesta factura es : " + " " + rptaFactura);

                rpta_bitacora = NBitacora.Insertar_bitacora(legajo_usuario, 1, "Insertar pedido desde Procesamiento de Datos" + " " + rptaFactura);
                MessageBox.Show("La repuesta bitacora es : " + " " + rptaFactura);

                if (rptaFactura != "no_insertado")
                {
                    int renglon = 0;
                    for (int i = 0; i <= dgvAgregarNotaPedido.Rows.Count - 1; i++)
                    {
                        renglon = renglon + 1;
                        rpta = NDetalle.Insertar(Convert.ToString(dgvAgregarNotaPedido.Rows[i].Cells[2].Value), Convert.ToInt32(dgvAgregarNotaPedido.Rows[i].Cells[0].Value), 1, Convert.ToDecimal(dgvAgregarNotaPedido.Rows[i].Cells[3].Value), Convert.ToInt32(rptaFactura), Convert.ToInt32(renglon), Convert.ToInt32(renglon), Convert.ToInt32(renglon));
                        //MessageBox.Show("Valor del parametro i: " + " " + i);
                        //MessageBox.Show("Valor del renglon: " + " " + renglon);
                        //MessageBox.Show("Valor del parametro rubro en este caso detalle: " + " " + Convert.ToString(dgvAgregarNotaPedido.Rows[i].Cells[2].Value));
                        //MessageBox.Show("Valor del subrubro en este caso cantidad: " + " " + Convert.ToInt32(dgvAgregarNotaPedido.Rows[i].Cells[0].Value));
                    }

                    LimpiarPedido();
                    ImprimirPedido(Convert.ToInt32(rptaFactura));
                }
                else
                {
                    MessageBox.Show("No se guardo el pedido, pongase en contacto con el Administrador de base de datos de Procesamiento de Datos.");
                    LimpiarPedido();
                }
            }
            else
            {
                MessageBox.Show("Debe ingresar elementos en la tabla de notas de pedido antes de registrar.");
            }

        }//fin boton registrar pedido


        private void cmbUnidadMedida_TextChanged(object sender, EventArgs e)
        {
            //this.CargarUnidad_Medida();
        }

        private void btnCargarUnidadMedida_Click(object sender, EventArgs e)
        {
            this.CargarUnidad_Medida();
        }

        private void dgvAgregarNotaPedido_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnQuitarRenglon_Click(object sender, EventArgs e)
        {
            if (dgvAgregarNotaPedido.Rows.Count > 0)
            {
                if (dgvAgregarNotaPedido.Rows[dgvAgregarNotaPedido.CurrentRow.Index].Selected == true)
                {
                    if (Convert.ToString(dgvAgregarNotaPedido.CurrentRow.Cells[2].Value) != "")
                    {
                        lst.RemoveAt(dgvAgregarNotaPedido.CurrentRow.Index);
                        dgvAgregarNotaPedido.Rows.RemoveAt(dgvAgregarNotaPedido.CurrentRow.Index);
                        //lst.RemoveAt(dataVentas.CurrentRow.Index);
                        LlenarGrilla();
                        //DevComponents.DotNetBar.MessageBoxEx.Show("Producto Eliminado de la Lista Ok.", "Sistema de Ventas.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        MessageBox.Show("Producto Eliminado de la Lista Ok.", "Sistema de Ventas Industriales SPPS.");
                    }
                    else
                    {
                        //DevComponents.DotNetBar.MessageBoxEx.Show("No Existe Ningun Elemento en la Lista.", "Sistema de Ventas.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        MessageBox.Show("No Existe Ningun Elemento en la Lista.", "Sistema de Ventas Industriales SPPS.");
                        dgvAgregarNotaPedido.ClearSelection();
                    }
                }
                else
                {
                    //DevComponents.DotNetBar.MessageBoxEx.Show("Por Favor Seleccione Item a Eliminar de la Lista.", "Sistema de Ventas.", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    MessageBox.Show("Por Favor Seleccione Item a Eliminar de la Lista.", "Sistema de Ventas Industriales SPPS.");
                }
            }
            else
            {
                //DevComponents.DotNetBar.MessageBoxEx.Show("No Existe Ningun Elemento en la Lista", "Sistema de Ventas.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MessageBox.Show("No Existe Ningun Elemento en la Lista", "Sistema de Ventas Industriales SPPS.");
            }
        }

        private void btnImprimirComprobante_Click(object sender, EventArgs e)
        {

        }

        private void cmbOrganismoPedido_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Validamos que realmente haya un elemento seleccionado válido
            if (cmbOrganismoPedido.SelectedValue != null && int.TryParse(cmbOrganismoPedido.SelectedValue.ToString(), out int idOrganismo))
            {
                // Buscamos los subrubros de ese ID en específico
                //DataTable dtSubrubros = NSubrubro.BuscarSubrubroxRubro(idOrganismo);
                DataTable dtSectores = NSectores.BuscarSectoresxOrganismo(idOrganismo);

                cmbSector.DataSource = dtSectores;
                cmbSector.DisplayMember = "sector"; // Lo que el usuario VE
                cmbSector.ValueMember = "id_sector";       // El ID oculto
            }
            else
            {
                // Si el usuario deselecciona el rubro, limpiamos los subrubros anteriores
                cmbSubrubro.DataSource = null;
            }
        }

        private void cmbSector_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbRubro_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Validamos que realmente haya un elemento seleccionado válido
            if (cmbRubro.SelectedValue != null && int.TryParse(cmbRubro.SelectedValue.ToString(), out int idRubro))
            {
                // Buscamos los subrubros de ese ID en específico
                DataTable dtSubrubros = NSubrubro.BuscarSubrubroxRubro(idRubro);

                cmbSubrubro.DataSource = dtSubrubros;
                cmbSubrubro.DisplayMember = "subrubro"; // Lo que el usuario VE
                cmbSubrubro.ValueMember = "id_subrubro";       // El ID oculto
            }
            else
            {
                // Si el usuario deselecciona el rubro, limpiamos los subrubros anteriores
                cmbSubrubro.DataSource = null;
            }
        }

        private void btnExportarPlantillaExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog guardarDialogo = new SaveFileDialog();
            guardarDialogo.Filter = "Libro de Excel (*.xlsx)|*.xlsx";
            guardarDialogo.Title = "Guardar Plantilla Excel para Pedido";
            guardarDialogo.FileName = $"Plantilla_Pedido_SIGECO_{DateTime.Now:yyyyMMdd}.xlsx";

            if (guardarDialogo.ShowDialog() != DialogResult.OK)
                return;

            string rutaArchivo = guardarDialogo.FileName;

            try
            {
                if (File.Exists(rutaArchivo))
                    File.Delete(rutaArchivo);

                string cadenaConexion = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={rutaArchivo};Extended Properties='Excel 12.0 Xml;HDR=NO';";

                using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
                {
                    conn.Open();

                    // Creamos la hoja [Pedido] con exactamente las 6 columnas (A a F)
                    using (OleDbCommand cmdTabla = new OleDbCommand(
                        "CREATE TABLE [Pedido] ([F1] VARCHAR(255), [F2] VARCHAR(255), [F3] VARCHAR(255), [F4] VARCHAR(255), [F5] VARCHAR(255), [F6] VARCHAR(255))", conn))
                    {
                        cmdTabla.ExecuteNonQuery();
                    }

                    // Fila 1: Encabezados exactos (A: Cantidad, B: Medida, C: Concepto, D: Precio, E: Pedido, F: Extracto)
                    using (OleDbCommand cmdEncabezados = new OleDbCommand(
                        "INSERT INTO [Pedido] VALUES ('Cantidad', 'Medida', 'Concepto', 'Precio', 'Pedido', 'Extracto')", conn))
                    {
                        cmdEncabezados.ExecuteNonQuery();
                    }

                    // Fila 2: Ejemplo orientativo (E2 y F2 se completan una sola vez; de A a D se cargan todos los productos hacia abajo)
                    using (OleDbCommand cmdEjemplo = new OleDbCommand(
                        "INSERT INTO [Pedido] VALUES ('10', 'UNIDADES', 'EJEMPLO: RESMA DE PAPEL A4 X 500 HOJAS', '4500.00', 'EJEMPLO: COMPRA DE INSUMOS DE LIBRERIA', 'EJEMPLO: ENTREGAR EN DEPOSITO CENTRAL')", conn))
                    {
                        cmdEjemplo.ExecuteNonQuery();
                    }
                }

                DialogResult abrir = MessageBox.Show(
                    "Plantilla Excel (.xlsx) generada con éxito.\n\nEstructura:\n• Columnas A a D: Cantidad, Medida, Concepto y Precio (todos los productos hacia abajo).\n• Columnas E y F (Fila 2): Pedido y Extracto (se escriben una sola vez).\n\n¿Desea abrirla ahora?",
                    "Plantilla Generada",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (abrir == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start(rutaArchivo);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al generar la plantilla Excel:\n" + ex.Message,
                                "Error al Exportar Plantilla",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void btnImportarExcel_Click(object sender, EventArgs e)
        {
            if (this.cmbRubro.SelectedIndex == -1 || this.cmbSubrubro.SelectedIndex == -1 || this.cmbSubrubro.SelectedValue == null)
            {
                MessageBox.Show("Antes de importar el archivo Excel, seleccione el Rubro y el Subrubro correspondientes al pedido.",
                                "Rubro y Subrubro Requeridos",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                this.cmbRubro.Focus();
                return;
            }

            OpenFileDialog abrirDialogo = new OpenFileDialog();
            abrirDialogo.Filter = "Archivos de Excel (*.xlsx;*.xls)|*.xlsx;*.xls";
            abrirDialogo.Title = "Seleccionar Archivo Excel de Pedido";

            if (abrirDialogo.ShowDialog() != DialogResult.OK)
                return;

            string rutaArchivo = abrirDialogo.FileName;
            string extension = Path.GetExtension(rutaArchivo).ToLower();

            string cadenaConexion = extension == ".xlsx"
                ? $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={rutaArchivo};Extended Properties='Excel 12.0 Xml;HDR=NO;IMEX=1';"
                : $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={rutaArchivo};Extended Properties='Excel 8.0;HDR=NO;IMEX=1';";

            try
            {
                DataTable dtExcel = new DataTable();

                using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
                {
                    conn.Open();

                    DataTable dtEsquema = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                    if (dtEsquema == null || dtEsquema.Rows.Count == 0)
                    {
                        MessageBox.Show("El archivo Excel no contiene hojas válidas.", "Archivo Vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    DataRow primeraHojaRow = dtEsquema.Rows[0];
                    string nombreHoja = primeraHojaRow["TABLE_NAME"].ToString();

                    using (OleDbDataAdapter da = new OleDbDataAdapter($"SELECT * FROM [{nombreHoja}]", conn))
                    {
                        da.Fill(dtExcel);
                    }
                }

                if (dtExcel.Rows.Count == 0 || dtExcel.Columns.Count < 4)
                {
                    MessageBox.Show("El archivo Excel no tiene datos suficientes (se requieren al menos 4 columnas: Cantidad, Medida, Concepto y Precio).",
                                    "Formato Inválido",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                int rubroId = Convert.ToInt32(this.cmbRubro.SelectedValue);
                string rubroTexto = this.cmbRubro.Text;
                int subrubroId = Convert.ToInt32(this.cmbSubrubro.SelectedValue);
                string subrubroTexto = this.cmbSubrubro.Text;

                bool pedidoCargado = false;
                bool extractoCargado = false;
                int filasImportadas = 0;

                // Recorremos TODAS las filas (desde índice 0, saltando automáticamente si la fila 0 dice "Cantidad")
                for (int i = 0; i < dtExcel.Rows.Count; i++)
                {
                    object[] celdas = dtExcel.Rows[i].ItemArray;

                    string colA = celdas.Length > 0 && celdas.GetValue(0) != null ? celdas.GetValue(0).ToString().Trim() : "";
                    string colB = celdas.Length > 1 && celdas.GetValue(1) != null ? celdas.GetValue(1).ToString().Trim() : "";
                    string colC = celdas.Length > 2 && celdas.GetValue(2) != null ? celdas.GetValue(2).ToString().Trim() : "";
                    string colD = celdas.Length > 3 && celdas.GetValue(3) != null ? celdas.GetValue(3).ToString().Trim() : "";
                    string colE = celdas.Length > 4 && celdas.GetValue(4) != null ? celdas.GetValue(4).ToString().Trim() : "";
                    string colF = celdas.Length > 5 && celdas.GetValue(5) != null ? celdas.GetValue(5).ToString().Trim() : "";

                    // Si es la fila de encabezados ("Cantidad" / "Concepto"), la saltamos
                    if (colA.Equals("Cantidad", StringComparison.OrdinalIgnoreCase) ||
                        colC.Equals("Concepto", StringComparison.OrdinalIgnoreCase))
                        continue;

                    // 1. Columna E -> Pedido (se lee UNA SOLA VEZ de la primera celda con texto)
                    if (!pedidoCargado && !string.IsNullOrWhiteSpace(colE) &&
                        !colE.StartsWith("EJEMPLO:", StringComparison.OrdinalIgnoreCase))
                    {
                        this.txtPedido.Text = colE;
                        pedidoCargado = true;
                    }

                    // 2. Columna F -> Extracto / Observaciones (se lee UNA SOLA VEZ de la primera celda con texto)
                    if (!extractoCargado && !string.IsNullOrWhiteSpace(colF) &&
                        !colF.StartsWith("EJEMPLO:", StringComparison.OrdinalIgnoreCase))
                    {
                        this.txtObservaciones.Text = colF;
                        extractoCargado = true;
                    }

                    // 3. Columnas A, B, C, D -> Datos del producto
                    if (string.IsNullOrWhiteSpace(colC) ||
                        colC.StartsWith("EJEMPLO:", StringComparison.OrdinalIgnoreCase))
                        continue;

                    string cantStr = colA.Replace(",", ".");
                    if (!decimal.TryParse(cantStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal cantDecimal) || cantDecimal <= 0)
                        continue;

                    int cantidad = Convert.ToInt32(Math.Round(cantDecimal));

                    string precioStr = colD.Replace("$", "").Replace(" ", "");
                    if (precioStr.Contains(",") && !precioStr.Contains("."))
                        precioStr = precioStr.Replace(",", ".");
                    else if (precioStr.Contains(",") && precioStr.Contains("."))
                        precioStr = precioStr.Replace(".", "").Replace(",", ".");

                    if (!decimal.TryParse(precioStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal precioUnitario))
                        precioUnitario = 0;

                    string unidadTexto = string.IsNullOrWhiteSpace(colB) ? "UNIDADES" : colB.ToUpper();

                    DVentas Ventas = new DVentas();
                    Ventas.Cantidad = cantidad;
                    Ventas.Unidad = unidadTexto;
                    Ventas.Concepto = colC;
                    Ventas.Precio_unitario = precioUnitario;
                    Ventas.Rubro = rubroTexto;
                    Ventas.Rubro_id = rubroId;
                    Ventas.Subrubro = subrubroTexto;
                    Ventas.Subrubro_id = subrubroId;
                    Ventas.Subtotal = precioUnitario * cantidad;

                    lst.Add(Ventas);
                    filasImportadas++;
                }

                if (filasImportadas == 0)
                {
                    MessageBox.Show("No se encontraron productos válidos para importar.\nVerifique que haya completado Cantidad, Medida, Concepto y Precio.",
                                    "Sin Ítems Válidos",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                    return;
                }

                LlenarGrilla();

                MessageBox.Show($"¡Importación exitosa!\nSe cargaron {filasImportadas} productos en la grilla junto con el Pedido y Extracto.",
                                "Importación Completada",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al importar el archivo Excel:\n" + ex.Message,
                                "Error al Importar Excel",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void btnAgregarUnidadMedida_Click(object sender, EventArgs e)
        {
            FrmUnidadMedida unidadMedida = new FrmUnidadMedida();   
            unidadMedida.ShowDialog();
        }

        private void cmbUnidadMedida_DropDown(object sender, EventArgs e)
        {
            // Guardamos el ID seleccionado actualmente para no perderlo al refrescar la lista
            object valorActual = this.cmbUnidadMedida.SelectedValue;

            // Recargamos las unidades de medida actualizadas desde SQL Server
            this.cmbUnidadMedida.DataSource = NUnidadMedida.Mostrar();
            this.cmbUnidadMedida.ValueMember = "id_unidad_medida";
            this.cmbUnidadMedida.DisplayMember = "medida";

            // Restauramos la selección que tenía antes de desplegar (si existía)
            if (valorActual != null && valorActual != DBNull.Value)
            {
                this.cmbUnidadMedida.SelectedValue = valorActual;
            }
        }
    }

}

