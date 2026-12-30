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
    public partial class FrmSeguimientoExpedientes : Form
    {
        private int idExpedienteSeleccionado = 0;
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

            this.LlenarComboSectoresInternos();
            this.LlenarComboEstado();
        }

        private void FrmSeguimientoExpedientes_Load(object sender, EventArgs e)
        {
            EstiloGrilla.Aplicar(this.dgvExpedientes);
            EstiloGrilla.Aplicar(this.dgvTrazabilidadExpedientes);
            this.MostrarExpedientes();

            EstiloGrilla.Aplicar(this.dgvExpedientes);
            EstiloGrilla.Aplicar(this.dgvTrazabilidadExpedientes);

            // Conectamos el pintado automático de filas pendientes de recepción
            this.dgvExpedientes.RowPrePaint -= this.dgvExpedientes_RowPrePaint;
            this.dgvExpedientes.RowPrePaint += this.dgvExpedientes_RowPrePaint;

            this.MostrarExpedientes();


        }

        //metodo para pintar de naranja los expedientes pendientes de recepción
        private void dgvExpedientes_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = this.dgvExpedientes.Rows[e.RowIndex];

            if (this.dgvExpedientes.Columns.Contains("Pendiente_Recepcion") &&
                fila.Cells["Pendiente_Recepcion"].Value != null &&
                fila.Cells["Pendiente_Recepcion"].Value != DBNull.Value)
            {
                int pendiente = Convert.ToInt32(fila.Cells["Pendiente_Recepcion"].Value);
                if (pendiente == 1)
                {
                    // Naranja suave para los expedientes pendientes de recibir en esta oficina
                    fila.DefaultCellStyle.BackColor = Color.FromArgb(255, 224, 178);
                    fila.DefaultCellStyle.ForeColor = Color.Black;
                }
                else
                {
                    fila.DefaultCellStyle.BackColor = Color.White;
                    fila.DefaultCellStyle.ForeColor = Color.Black;
                }
            }
        }
        //fin metodo
        private void LlenarComboSectoresInternos()
        {
            this.cmbSectoresInternos.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbSectoresInternos.DisplayMember = "sectores_internos";
            this.cmbSectoresInternos.ValueMember = "id_sectores_internos";
            this.cmbSectoresInternos.DataSource = NSectoresInternos.Mostrar();
            this.cmbSectoresInternos.SelectedIndex = -1;
        }

        private void LlenarComboEstado()
        {
            this.cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbEstado.DisplayMember = "estado";
            this.cmbEstado.ValueMember = "id_estado";
            this.cmbEstado.DataSource = NEstado.Mostrar();
            this.cmbEstado.SelectedIndex = -1;
        }
        private void btnBuscarExpediente_Click(object sender, EventArgs e)
        {
            string nro = this.txtBuscarExpedientes.Text.Trim();
            this.dgvExpedientes.DataSource = NExpedientes.BuscarExpedientexNumero(nro);
            OcultarColumnasExpedientes();
        }

        private void txtBuscarCaratula_TextChanged(object sender, EventArgs e)
        {
            string texto = this.txtBuscarCaratula.Text.Trim();
            this.dgvExpedientes.DataSource = NExpedientes.BuscarExpedientexCaratula(texto);
            OcultarColumnasExpedientes();
        }

        // Cargar todos los expedientes al abrir el formulario (en FrmSeguimientoExpedientes_Load)
        private void MostrarExpedientes()
        {
            int idSectorUsuario = this.ObtenerSectorUsuario();
            this.dgvExpedientes.DataSource = NExpedientes.BuscarExpedientexCaratula("", idSectorUsuario);
            OcultarColumnasExpedientes();
        }
        //private void MostrarExpedientes()
        //{
        //    this.dgvExpedientes.DataSource = NExpedientes.BuscarExpedientexCaratula("");
        //    OcultarColumnasExpedientes();
        //}

        private void OcultarColumnasExpedientes()
        {
            if (this.dgvExpedientes.Columns.Contains("id_expediente"))
            {
                this.dgvExpedientes.Columns["id_expediente"].Visible = false;
            }
            if (this.dgvExpedientes.Columns.Contains("id_expediente"))
                this.dgvExpedientes.Columns["id_expediente"].Visible = false;

            if (this.dgvExpedientes.Columns.Contains("sector_iniciador_id"))
                this.dgvExpedientes.Columns["sector_iniciador_id"].Visible = false;

            if (this.dgvExpedientes.Columns.Contains("sector_destino_id"))
                this.dgvExpedientes.Columns["sector_destino_id"].Visible = false;
        }
        
        // 1. Al hacer clic en cualquier fila de dgvExpedientes, cargamos al instante su trazabilidad a la derecha 
        private void dgvExpedientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
                if (e.RowIndex < 0 || this.dgvExpedientes.CurrentRow == null)
                    return;

                CargarExpedienteSeleccionado();
        }
        private void CargarExpedienteSeleccionado()
        {
            if (this.dgvExpedientes.CurrentRow == null) return;

            object valorId = this.dgvExpedientes.CurrentRow.Cells["id_expediente"].Value;
            if (valorId != null && int.TryParse(valorId.ToString(), out int idExp))
            {
                this.idExpedienteSeleccionado = idExp;
                MostrarTrazabilidad(idExp);
            }
        }


        //nuevos metodos para mostrar solo lo que cada unidad tiene que visualizar en la grillaa
        private int ObtenerSectorUsuario()
        {
            int.TryParse(this.txtIdSectoresInternos.Text, out int idSector);
            return idSector;
        }

       //fin nuevois metodos

        private void MostrarTrazabilidad(int expedienteId)
        {
            this.dgvTrazabilidadExpedientes.DataSource = NExpedientes.MostrarTrazabilidadExpediente(expedienteId);

            if (this.dgvTrazabilidadExpedientes.Columns.Contains("id_seguimiento"))
            {
                this.dgvTrazabilidadExpedientes.Columns["id_seguimiento"].Visible = false;
            }

            this.ActualizarEstadoBotonesPase();
        }

        private void ActualizarEstadoBotonesPase()
        {
            if (this.dgvExpedientes.CurrentRow == null || this.idExpedienteSeleccionado <= 0)
            {
                this.btnRecibirExpediente.Enabled = false;
                this.btnEnviarPase.Enabled = false;
                return;
            }

            int.TryParse(this.txtIdSectoresInternos.Text.Trim(), out int idSectorUsuario);
            string nombreSectorUsuario = this.txtSector.Text.Trim();

            // Si no llegó ni el ID ni el nombre del sector de sesión, bloqueamos por seguridad
            if (idSectorUsuario <= 0 && string.IsNullOrEmpty(nombreSectorUsuario))
            {
                this.btnRecibirExpediente.Enabled = false;
                this.btnEnviarPase.Enabled = false;
                return;
            }

            DataTable dtTrazabilidad = this.dgvTrazabilidadExpedientes.DataSource as DataTable;

            // CASO 1: Expediente recién creado (aún sin ningún movimiento en seguimiento_expediente)
            if (dtTrazabilidad == null || dtTrazabilidad.Rows.Count == 0)
            {
                int idSectorIniciador = 0;
                if (this.dgvExpedientes.Columns.Contains("sector_iniciador_id") &&
                    this.dgvExpedientes.CurrentRow.Cells["sector_iniciador_id"].Value != null)
                {
                    int.TryParse(this.dgvExpedientes.CurrentRow.Cells["sector_iniciador_id"].Value.ToString(), out idSectorIniciador);
                }

                string nombreSectorIniciador = this.dgvExpedientes.Columns.Contains("Sector_Iniciador")
                    ? (this.dgvExpedientes.CurrentRow.Cells["Sector_Iniciador"].Value?.ToString().Trim() ?? "")
                    : "";

                bool esMiSectorIniciador = (idSectorUsuario > 0 && idSectorIniciador == idSectorUsuario) ||
                                           (idSectorUsuario <= 0 && !string.IsNullOrEmpty(nombreSectorUsuario) &&
                                            nombreSectorIniciador.Equals(nombreSectorUsuario, StringComparison.OrdinalIgnoreCase));

                this.btnRecibirExpediente.Enabled = false;
                this.btnEnviarPase.Enabled = esMiSectorIniciador;
                return;
            }

            // CASO 2: Expediente que ya tiene movimientos -> verificamos si está en la oficina del usuario actual
            int idSectorUbicacion = 0;
            if (this.dgvExpedientes.Columns.Contains("sector_destino_id") &&
                this.dgvExpedientes.CurrentRow.Cells["sector_destino_id"].Value != null)
            {
                int.TryParse(this.dgvExpedientes.CurrentRow.Cells["sector_destino_id"].Value.ToString(), out idSectorUbicacion);
            }

            string nombreSectorUbicacion = this.dgvExpedientes.Columns.Contains("Sector_Destino")
                ? (this.dgvExpedientes.CurrentRow.Cells["Sector_Destino"].Value?.ToString().Trim() ?? "")
                : "";

            bool estaEnMiSector = (idSectorUsuario > 0 && idSectorUbicacion == idSectorUsuario) ||
                                  (idSectorUsuario <= 0 && !string.IsNullOrEmpty(nombreSectorUsuario) &&
                                   nombreSectorUbicacion.Equals(nombreSectorUsuario, StringComparison.OrdinalIgnoreCase));

            MessageBox.Show(
                            $"Usuario Sector ID: [{idSectorUsuario}] | Nombre: [{nombreSectorUsuario}]\n" +
                            $"Expte Ubicación ID: [{idSectorUbicacion}] | Nombre: [{nombreSectorUbicacion}]\n" +
                            $"Filas Trazabilidad: {dtTrazabilidad?.Rows.Count ?? 0}\n" +
                            $"Valor Recibido_Por: [{(dtTrazabilidad != null && dtTrazabilidad.Rows.Count > 0 && dtTrazabilidad.Columns.Contains("Recibido_Por") ? dtTrazabilidad.Rows[0]["Recibido_Por"] : "COLUMNA NO EXISTE")}]"
                            );


            if (!estaEnMiSector)
            {
                this.btnRecibirExpediente.Enabled = false;
                this.btnEnviarPase.Enabled = false;
                return;
            }

            // Revisamos el último movimiento (fila 0, ordenada DESC)
            string recibidoPor = dtTrazabilidad.Rows[0]["Recibido_Por"]?.ToString().Trim() ?? "";
            bool pendienteDeRecepcion = recibidoPor.Equals("PENDIENTE DE RECEPCIÓN", StringComparison.OrdinalIgnoreCase);

            this.btnRecibirExpediente.Enabled = pendienteDeRecepcion;
            this.btnEnviarPase.Enabled = !pendienteDeRecepcion;
        }



        private void btnEnviarPase_Click(object sender, EventArgs e)
        {
            // Validaciones antes de guardar
            if (this.idExpedienteSeleccionado <= 0)
            {
                MessageBox.Show("Seleccione primero un expediente de la grilla superior para registrar el pase.",
                                "Expediente Requerido",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            if (this.cmbSectoresInternos.SelectedIndex == -1 || this.cmbSectoresInternos.SelectedValue == null)
            {
                MessageBox.Show("Seleccione el Sector Destino al cual desea enviar el expediente.",
                                "Sector Requerido",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                this.cmbSectoresInternos.Focus();
                return;
            }

            if (this.cmbEstado.SelectedIndex == -1 || this.cmbEstado.SelectedValue == null)
            {
                MessageBox.Show("Seleccione el Estado del Trámite.",
                                "Estado Requerido",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                this.cmbEstado.Focus();
                return;
            }

            int idSectorDestinoActual = Convert.ToInt32(this.cmbSectoresInternos.SelectedValue);
            string sectorDestinoNombre = this.cmbSectoresInternos.Text.Trim();
            //string sectorUsuarioActual = this.txtSector.Text.Trim();
            string sectorUsuarioActual = this.txtIdSectoresInternos.Text.Trim();
            string sectorUbicacionExpediente = this.dgvExpedientes.Columns.Contains("Sector_Destino")
                ? (this.dgvExpedientes.CurrentRow?.Cells["Sector_Destino"].Value?.ToString().Trim() ?? "")
                : "";

            // 1A. Validación exacta por ID del sector del usuario (inmune a errores de tipeo en texto)
            if (int.TryParse(this.txtIdSectoresInternos.Text.Trim(), out int idSectorUsuarioActual) &&
                idSectorUsuarioActual > 0 &&
                idSectorDestinoActual == idSectorUsuarioActual)
            {
                MessageBox.Show($"No puede enviar el expediente a su propio sector ({sectorDestinoNombre}). Seleccione un sector destino diferente.",
                                "Validación de Pase",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                this.cmbSectoresInternos.Focus();
                return;
            }

            // 1B. Validación de respaldo por nombre de texto libre (por si algún menú no envió el ID)
            if (!string.IsNullOrEmpty(sectorUsuarioActual) &&
                sectorDestinoNombre.Equals(sectorUsuarioActual, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show($"No puede enviar el expediente a su mismo sector ({sectorUsuarioActual}). Seleccione un sector destino diferente.",
                                "Validación de Pase",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                this.cmbSectoresInternos.Focus();
                return;
            }

            // 2. Validar que no se envíe al mismo sector donde ya se encuentra actualmente el expediente
            if (!string.IsNullOrEmpty(sectorUbicacionExpediente) &&
                sectorDestinoNombre.Equals(sectorUbicacionExpediente, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show($"El expediente ya se encuentra actualmente en el sector {sectorUbicacionExpediente}.",
                                "Validación de Pase",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                this.cmbSectoresInternos.Focus();
                return;
            }



            if (!int.TryParse(this.txtIdUsuario.Text.Trim(), out int idUsuario) || idUsuario <= 0)
            {
                MessageBox.Show("No se pudo identificar el usuario de la sesión actual.",
                                "Sesión Inválida",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }

            int idSectorDestino = Convert.ToInt32(this.cmbSectoresInternos.SelectedValue);
            int idEstado = Convert.ToInt32(this.cmbEstado.SelectedValue);
            string sectorOrigenNombre = this.txtIdSectoresInternos.Text.Trim();
            string comentario = this.txtComentarioExpediente.Text.Trim();

            string rpta = NExpedientes.InsertarSeguimientoExpediente(
                this.idExpedienteSeleccionado,
                idSectorDestino,
                idEstado,
                idUsuario,
                sectorOrigenNombre,
                comentario);

            if (rpta.Equals("OK", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Pase de expediente registrado correctamente.",
                                "Seguimiento SIGECO",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                // Limpiamos los campos del pase y refrescamos tanto la trazabilidad como la grilla superior
                this.txtComentarioExpediente.Clear();
                this.cmbSectoresInternos.SelectedIndex = -1;
                this.cmbEstado.SelectedIndex = -1;

                MostrarTrazabilidad(this.idExpedienteSeleccionado);
                MostrarExpedientes();
            }
            else
            {
                MessageBox.Show("No se pudo registrar el pase:\n" + rpta,
                                "Error al Registrar Pase",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (this.idExpedienteSeleccionado <= 0 || this.dgvExpedientes.CurrentRow == null)
            {
                MessageBox.Show("Seleccione primero un expediente de la grilla superior.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(this.txtIdUsuario.Text.Trim(), out int idUsuarioReceptor) || idUsuarioReceptor <= 0)
            {
                MessageBox.Show("No se pudo identificar el usuario de la sesión.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validación rápida en pantalla: verificar que el sector destino del expediente coincida con la oficina del usuario
            string sectorDestinoExpediente = this.dgvExpedientes.Columns.Contains("Sector_Destino")
                ? (this.dgvExpedientes.CurrentRow.Cells["Sector_Destino"].Value?.ToString().Trim() ?? "")
                : "";
            string sectorUsuarioSesion = this.txtSector.Text.Trim();

            if (!string.IsNullOrEmpty(sectorDestinoExpediente) &&
                !string.IsNullOrEmpty(sectorUsuarioSesion) &&
                !sectorDestinoExpediente.Equals(sectorUsuarioSesion, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show($"No puede recibir este expediente porque está dirigido al sector \"{sectorDestinoExpediente}\" y usted pertenece a \"{sectorUsuarioSesion}\".",
                                "Recepción No Autorizada",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            string rpta = NExpedientes.RecibirSeguimientoExpediente(this.idExpedienteSeleccionado, idUsuarioReceptor);

            if (rpta == "OK")
            {
                MessageBox.Show("Recepción del expediente registrada a su nombre.", "Recepción Confirmada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MostrarTrazabilidad(this.idExpedienteSeleccionado);
            }
            else
            {
                MessageBox.Show(rpta, "Aviso de Recepción", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            //this.ActualizarEstadoBotonesPase();
        }

        private void btnImprimirTrazabilidad_Click(object sender, EventArgs e)
        {
            if (this.idExpedienteSeleccionado <= 0 || this.dgvExpedientes.CurrentRow == null)
            {
                MessageBox.Show("Seleccione primero un expediente de la grilla superior para imprimir su trazabilidad.",
                                "Expediente Requerido",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            DataTable dtTrazabilidad = this.dgvTrazabilidadExpedientes.DataSource as DataTable;
            if (dtTrazabilidad == null || dtTrazabilidad.Rows.Count == 0)
            {
                MessageBox.Show("El expediente seleccionado no tiene movimientos registrados para imprimir.",
                                "Sin Movimientos",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow filaExp = this.dgvExpedientes.CurrentRow;
            string nroExpte = filaExp.Cells["Expte_Nro"].Value?.ToString() ?? "";
            string caratula = filaExp.Cells["Caratula"].Value?.ToString() ?? "";
            string sectorIniciador = filaExp.Cells["Sector_Iniciador"].Value?.ToString() ?? "";
            string sectorActual = filaExp.Cells["Sector_Destino"].Value?.ToString() ?? "";
            string notasPedido = this.dgvExpedientes.Columns.Contains("Notas_Pedido")
                ? (filaExp.Cells["Notas_Pedido"].Value?.ToString() ?? "Sin pedidos")
                : "";

            ReporteImprimirTrazabilidad reporte = new ReporteImprimirTrazabilidad(
                nroExpte,
                caratula,
                sectorIniciador,
                sectorActual,
                notasPedido,
                dtTrazabilidad);

            reporte.MostrarVistaPrevia();

        }

    }
}
