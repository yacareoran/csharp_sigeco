using CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class FrmAsignarNumeroNota : Form
    {
        public FrmAsignarNumeroNota()
        {
            InitializeComponent();
            // Sacamos el boton restaurar del formulario
            this.barraTituloRibbon1.MostrarMaximizar = false;
                      
            // --- TU LÍNEA DE COLOR CONFIGURADA EN EL INICIO ---
            this.BackColor = Color.FromArgb(240, 244, 250);

            // --- BORDES ELEGANTES PARA TUS BOTONES ---
            Color colorGrisBorde = Color.FromArgb(160, 180, 210);

            // Botón Asignar número de nota
            this.btnAsignarNumeroNota.FlatStyle = FlatStyle.Flat;
            this.btnAsignarNumeroNota.FlatAppearance.BorderColor = colorGrisBorde;

        }

        private void txtBuscarPedido_TextChanged(object sender, EventArgs e)
        {
            try
            {
                // 1. Cargamos los datos limpios en la grilla
                DataTable dt = NPedido.BuscarConcepto(this.txtBuscarPedido.Text.Trim());

                if (dt == null)
                {
                    MessageBox.Show("Error al consultar la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                this.dgvPedidos.DataSource = dt;

                // 2. Ocultamos TODAS las columnas primero
                foreach (DataGridViewColumn col in this.dgvPedidos.Columns)
                {
                    col.Visible = false;
                }

                // 3. Recorremos y ordenamos las columnas visibles
                foreach (DataGridViewColumn col in this.dgvPedidos.Columns)
                {
                    string nombreColumna = col.Name.ToLower();

                    if (nombreColumna == "id_pedido")
                    {
                        col.Visible = true;
                        col.Width = 60;
                        col.HeaderText = "ID";
                        col.DisplayIndex = 0;
                    }
                    else if (nombreColumna == "num_transaccion")
                    {
                        col.Visible = true;
                        col.Width = 110;
                        col.HeaderText = "N° Transacción";
                        col.DisplayIndex = 1;
                    }
                    else if (nombreColumna == "numero_nota")
                    {
                        col.Visible = true;
                        col.Width = 130;
                        col.HeaderText = "N° Nota";
                        col.DisplayIndex = 2;
                    }
                    else if (nombreColumna == "pedido")
                    {
                        col.Visible = true;
                        col.Width = 720;
                        col.HeaderText = "Concepto";
                        col.DisplayIndex = 3;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al buscar el pedido: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnAsignarNumeroNota_Click(object sender, EventArgs e)
        {
            try
            {
                // -----------------------------------------------------------------
                // PASO 1: VALIDACIÓN Y CONFIRMACIÓN DE LA FILA SELECCIONADA
                // -----------------------------------------------------------------
                // Intentamos sacar el ID usando el método seguro
                int? idPedidoSeleccionado = ObtenerIdPedidoSeleccionado();

                if (idPedidoSeleccionado == null)
                {
                    MessageBox.Show("Por favor, seleccione un pedido de la lista.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.dgvPedidos.Focus();
                    return;
                }

                int idPedido = idPedidoSeleccionado.Value;

                // Sacamos el texto descriptivo del pedido (usando "pedido" que es el nombre real del campo de la BD)
                string detallePedido = "";
                if (dgvPedidos.CurrentRow != null)
                {
                    var celdaPedido = dgvPedidos.Columns.Contains("pedido")
                    ? dgvPedidos.CurrentRow.Cells["pedido"]
                    : dgvPedidos.CurrentRow.Cells[2]; // Respaldo: tu columna de concepto estaba en el índice 2


                    if (celdaPedido != null && celdaPedido.Value != null)
                    {
                        detallePedido = celdaPedido.Value.ToString();
                    }
                }

                // PREGUNTA 1: ¿Es este el pedido que quiere modificar?
                string mensajePregunta1 = $"¿Es este el pedido al que desea asignarle la nota?\n\n" +
                                          $"ID Pedido: {idPedido}\n" +
                                          $"Pedido: {detallePedido}";

                DialogResult resPregunta1 = MessageBox.Show(mensajePregunta1, "Confirmar Pedido Seleccionado", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                // Si el usuario se da cuenta de que no es la fila correcta y pone NO
                if (resPregunta1 == DialogResult.No)
                {
                    this.dgvPedidos.Focus(); // Mandamos el foco de vuelta a la grilla
                    return; // Detenemos todo para que elija otra fila
                }


                // -----------------------------------------------------------------
                // PASO 2: VALIDACIÓN DE LA CAJA DE TEXTO (NÚMERO DE NOTA)
                // -----------------------------------------------------------------
                // Como el usuario ya confirmó que el pedido es el correcto, ahora miramos la nota
                if (string.IsNullOrWhiteSpace(this.txtNumeroNota.Text))
                {
                    MessageBox.Show("Por favor, ingrese el número de nota para el pedido seleccionado (Ejemplo: 285/26).", "Falta completar datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.txtNumeroNota.Focus(); // Mandamos el foco a la caja de texto
                    return; // Detenemos la ejecución
                }

                string numeroNota = this.txtNumeroNota.Text.Trim();

                // VALIDACIÓN DE FORMATO EXACTO: Debe tener Número + '/' + 2 dígitos del año (Ej: 285/26)
                if (!Regex.IsMatch(numeroNota, @"^[0-9]+/[0-9]{2}$"))
                {
                    MessageBox.Show("El formato del número de nota no es válido.\nDebe ingresar el número seguido de la barra '/' y los 2 dígitos del año (Ejemplo: 285/26).",
                                    "Formato Incorrecto",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    this.txtNumeroNota.SelectAll();
                    this.txtNumeroNota.Focus();
                    return; // Detenemos la ejecución para que corrija el formato
                }


                // -----------------------------------------------------------------
                // PASO 3: PREGUNTA FINAL DE SEGURIDAD (OPCIONAL) O ENVÍO DIRECTO
                // -----------------------------------------------------------------
                // Si querés una última confirmación antes del impacto en BD:
                string mensajePregunta2 = $"Se va a registrar la Nota N° '{numeroNota}' para el Pedido ID {idPedido}.\n¿Desea continuar con el guardado?";
                DialogResult resPregunta2 = MessageBox.Show(mensajePregunta2, "Confirmar Guardado", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (resPregunta2 == DialogResult.No)
                {
                    return; // Cancela el guardado final
                }


                // -----------------------------------------------------------------
                // PASO 4: ENVÍO A LAS CAPAS INFERIORES (NEGOCIO -> DATOS -> SQL)
                // -----------------------------------------------------------------
                string rpta = NPedido.AsignarNumeroNotaPedido(idPedido, numeroNota);

                if (rpta == "OK")
                {
                    MessageBox.Show("El número de nota se asignó correctamente al pedido.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.txtNumeroNota.Clear(); // Limpiamos la caja
                    this.txtBuscarPedido.Focus(); // Devolvemos el foco a la búsqueda general
                }
                else
                {
                    MessageBox.Show("No se pudo asignar la nota: " + rpta, "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error inesperado en el programa: " + ex.Message, "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int? ObtenerIdPedidoSeleccionado()
        {
            if (this.dgvPedidos.CurrentRow != null && this.dgvPedidos.CurrentRow.Index >= 0)
            {
                // Buscamos el valor de la celda "id_pedido" de la fila seleccionada
                var valor = this.dgvPedidos.CurrentRow.Cells["id_pedido"].Value;

                if (valor != null && valor != DBNull.Value)
                {
                    return Convert.ToInt32(valor);
                }
            }
            return null;
        }

        private void txtNumeroNota_KeyPress(object sender, KeyPressEventArgs e)
        {
            // 1. Permitir únicamente números (0-9), tecla Borrar (Backspace) y la barra '/'
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '/')
            {
                e.Handled = true;
                MessageBox.Show("Teclas alfabéticas y símbolos bloqueados.\nIngrese únicamente números y la barra '/' (Ejemplo: 285/26).",
                                "Entrada no permitida",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            // 2. Evitar que escriban '/' al principio o pongan más de una barra '/'
            if (e.KeyChar == '/')
            {
                TextBox txt = sender as TextBox;
                if (txt.Text.Length == 0 || txt.Text.Contains("/"))
                {
                    e.Handled = true;
                    MessageBox.Show("La barra '/' solo puede ingresarse una vez y después del número de nota (Ejemplo: 285/26).",
                                    "Posición de barra incorrecta",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                }
            }
        }
        private void SugerirProximoNumeroNota()
        {
            this.txtNumeroNota.Text = NPedido.ObtenerProximoNumeroNota();
        }

        private void dgvPedidos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || this.dgvPedidos.CurrentRow == null)
                return;

            string notaExistente = "";
            if (this.dgvPedidos.Columns.Contains("numero_nota") &&
                this.dgvPedidos.CurrentRow.Cells["numero_nota"].Value != null)
            {
                notaExistente = this.dgvPedidos.CurrentRow.Cells["numero_nota"].Value.ToString().Trim();
            }

            if (!string.IsNullOrEmpty(notaExistente) && !notaExistente.Equals("SIN ASIGNAR", StringComparison.OrdinalIgnoreCase))
            {
                // El pedido YA tiene número de nota: lo mostramos y bloqueamos para no pisar el correlativo
                this.txtNumeroNota.Text = notaExistente;
                this.txtNumeroNota.ReadOnly = true;
                this.btnAsignarNumeroNota.Enabled = false;
            }
            else
            {
                // El pedido NO tiene número de nota: habilitamos y sugerimos el próximo correlativo disponible
                this.txtNumeroNota.ReadOnly = false;
                this.btnAsignarNumeroNota.Enabled = true;
                this.SugerirProximoNumeroNota();
            }
        }

        private void FormatearGrillaPedidos(DataTable dt)
        {
            this.dgvPedidos.DataSource = dt;

            // 1. Ocultamos todas las columnas primero
            foreach (DataGridViewColumn col in this.dgvPedidos.Columns)
            {
                col.Visible = false;
            }

            // 2. Mostramos y ordenamos las 4 columnas principales
            foreach (DataGridViewColumn col in this.dgvPedidos.Columns)
            {
                string nombreColumna = col.Name.ToLower();

                if (nombreColumna == "id_pedido")
                {
                    col.Visible = true;
                    col.Width = 60;
                    col.HeaderText = "ID";
                    col.DisplayIndex = 0;
                }
                else if (nombreColumna == "num_transaccion")
                {
                    col.Visible = true;
                    col.Width = 110;
                    col.HeaderText = "N° Transacción";
                    col.DisplayIndex = 1;
                }
                else if (nombreColumna == "numero_nota")
                {
                    col.Visible = true;
                    col.Width = 130;
                    col.HeaderText = "N° Nota";
                    col.DisplayIndex = 2;
                }
                else if (nombreColumna == "pedido")
                {
                    col.Visible = true;
                    col.Width = 720;
                    col.HeaderText = "Concepto";
                    col.DisplayIndex = 3;
                }

                this.dgvPedidos.ClearSelection();
                this.txtNumeroNota.Clear();
                this.txtNumeroNota.ReadOnly = false;
                this.btnAsignarNumeroNota.Enabled = true;

            }
        }

        private void btnBuscarNumeroTransaccion_Click(object sender, EventArgs e)
        {
            
                string textoTransaccion = this.txtBuscar.Text.Trim();

                if (string.IsNullOrEmpty(textoTransaccion))
                {
                    MessageBox.Show("Ingrese el Número de Transacción que desea buscar.",
                                    "Dato Requerido",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    this.txtBuscar.Focus();
                    return;
                }

                if (!int.TryParse(textoTransaccion, out int numTransaccion) || numTransaccion <= 0)
                {
                    MessageBox.Show("El Número de Transacción debe ser un valor numérico válido.",
                                    "Formato Inválido",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    this.txtBuscar.SelectAll();
                    this.txtBuscar.Focus();
                    return;
                }

                try
                {
                    DataTable dt = NPedido.BuscarPorTransaccion(numTransaccion);

                    if (dt == null)
                    {
                        MessageBox.Show("Error al consultar la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    this.FormatearGrillaPedidos(dt);

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show($"No se encontró ningún pedido con el Número de Transacción {numTransaccion}.",
                                        "Sin Resultados",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information);
                        this.txtBuscar.SelectAll();
                        this.txtBuscar.Focus();
                    }
                    else
                    {
                        // Disparamos automáticamente el chequeo de nota de la fila encontrada
                        this.dgvPedidos_CellClick(this.dgvPedidos, new DataGridViewCellEventArgs(0, 0));
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ocurrió un error al buscar por transacción: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            

        }
               
        private void dgvPedidos_SelectionChanged(object sender, EventArgs e)
        {
            if (this.dgvPedidos.CurrentRow == null || this.dgvPedidos.SelectedRows.Count == 0)
            {
                this.txtNumeroNota.Clear();
                this.txtNumeroNota.ReadOnly = false;
                this.btnAsignarNumeroNota.Enabled = true;
                return;
            }

            string notaExistente = "";
            if (this.dgvPedidos.Columns.Contains("numero_nota") &&
                this.dgvPedidos.CurrentRow.Cells["numero_nota"].Value != null)
            {
                notaExistente = this.dgvPedidos.CurrentRow.Cells["numero_nota"].Value.ToString().Trim();
            }

            if (!string.IsNullOrEmpty(notaExistente) && !notaExistente.Equals("SIN ASIGNAR", StringComparison.OrdinalIgnoreCase))
            {
                // El pedido seleccionado YA tiene número de nota: lo mostramos y bloqueamos el botón
                this.txtNumeroNota.Text = notaExistente;
                this.txtNumeroNota.ReadOnly = true;
                this.btnAsignarNumeroNota.Enabled = false;
            }
            else
            {
                // El pedido seleccionado NO tiene número de nota: limpiamos el número anterior y sugerimos el próximo correlativo
                this.txtNumeroNota.Clear();
                this.txtNumeroNota.ReadOnly = false;
                this.btnAsignarNumeroNota.Enabled = true;
                this.SugerirProximoNumeroNota();
            }
        }

    }
}
