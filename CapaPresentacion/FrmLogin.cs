using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using CapaNegocio;
using static System.Collections.Specialized.BitVector32;
using static CapaPresentacion.FrmLogin;
using CapaDatos;




namespace CapaPresentacion
{
    public partial class FrmLogin : Form
    {
        //public static User usuario;
        //public static Sesion ses;

        public FrmLogin()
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

            // Botón Acceder
            this.btnAcceder.FlatStyle = FlatStyle.Flat;
            this.btnAcceder.FlatAppearance.BorderColor = colorGrisBorde;

            // Botón Caneclar
            this.btnCancelar.FlatStyle = FlatStyle.Flat;
            this.btnCancelar.FlatAppearance.BorderColor = colorGrisBorde;

        }

        private void btnAcceder_Click(object sender, EventArgs e)
        {
            string usuarioIngresado = this.txtUsuario.Text.Trim();
            string paswordIngresado = this.txtPasword.Text.Trim();

            if (string.IsNullOrEmpty(usuarioIngresado) || string.IsNullOrEmpty(paswordIngresado))
            {
                MessageBox.Show("Ingrese su Usuario y Contraseña para acceder al sistema.",
                                "Datos Requeridos",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                this.txtUsuario.Focus();
                return;
            }

            try
            {
                DataTable Datos = NUsuario.Login(usuarioIngresado, paswordIngresado);

                if (Datos == null)
                {
                    MessageBox.Show("No se pudo conectar con la base de datos. Verifique la conexión de red.",
                                    "Error de Conexión",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                    return;
                }

                if (Datos.Rows.Count == 0)
                {
                    MessageBox.Show("El Usuario no existe o los datos están mal ingresados.",
                                    "Sistema SIGECO - S.P.P.S",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                    this.txtUsuario.Text = string.Empty;
                    this.txtPasword.Text = string.Empty;
                    this.txtUsuario.Focus();
                    return;
                }

                // VALIDACIÓN CRÍTICA DE BAJA LÓGICA: Si activo == 0, bloqueamos el acceso
                byte activo = Convert.ToByte(Datos.Rows[0]["activo"]);
                if (activo == 0)
                {
                    MessageBox.Show($"El usuario \"{usuarioIngresado}\" se encuentra DADO DE BAJA (Inactivo) y no tiene permiso para ingresar al sistema.\n\nComuníquese con el Administrador.",
                                    "Acceso Denegado - Usuario Inactivo",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Stop);
                    this.txtUsuario.Text = string.Empty;
                    this.txtPasword.Text = string.Empty;
                    this.txtUsuario.Focus();
                    return;
                }

                // Si está activo (activo == 1), abrimos FrmPrincipal normalmente
                FrmPrincipal principal = new FrmPrincipal();
                principal.txtUsuario.Text = Datos.Rows[0]["nombre_usuario"].ToString();
                principal.txtSector.Text = Datos.Rows[0]["sector"].ToString();
                principal.txtIdUsuario.Text = Datos.Rows[0]["id_usuario"].ToString();
                principal.txtLegajoUsuario.Text = Datos.Rows[0]["legajo"].ToString();
                principal.txtIdSectoresInternos.Text = Datos.Rows[0]["sectores_internos_id"].ToString();

                int idSectoresInternos = Datos.Rows[0].Field<int>("sectores_internos_id");

                switch (idSectoresInternos)
                {
                    case 8:
                        MessageBox.Show("Ingreso por División Tesorería");
                        principal.btnCompras.Enabled = false;
                        principal.btnTransporte.Enabled = false;
                        principal.btnContable.Enabled = false;
                        principal.btnIndustriales.Enabled = false;
                        principal.btnComunicaciones.Enabled = false;
                        principal.btnProcesamiento.Enabled = false;
                        principal.btnIntendencia.Enabled = false;
                        principal.btnUsuarios.Enabled = false;
                        principal.btnDireccion.Enabled = false;
                        principal.btnTeneduriaLibros.Enabled = false;
                        principal.btnProcesamientoDatos.Enabled = false;
                        break;

                    case 15:
                        MessageBox.Show("Ingreso por Procesamiento de Datos");
                        principal.btnCompras.Enabled = false;
                        principal.btnProcesamiento.Enabled = false;
                        principal.btnTransporte.Enabled = false;
                        principal.btnContable.Enabled = false;
                        principal.btnIndustriales.Enabled = false;
                        principal.btnComunicaciones.Enabled = false;
                        principal.btnIntendencia.Enabled = false;
                        principal.btnUsuarios.Enabled = false;
                        principal.btnDireccion.Enabled = false;
                        principal.btnTesoreria.Enabled = false;
                        principal.btnTeneduriaLibros.Enabled = false;
                        break;

                    case 16:
                        MessageBox.Show("Ingreso por Comunicaciones");
                        principal.btnCompras.Enabled = false;
                        principal.btnTransporte.Enabled = false;
                        principal.btnProcesamiento.Enabled=false;
                        principal.btnTesoreria.Enabled=false;
                        principal.btnContable.Enabled = false;
                        principal.btnIndustriales.Enabled = false;
                        principal.btnProcesamientoDatos.Enabled = false;
                        principal.btnIntendencia.Enabled = false;
                        principal.btnUsuarios.Enabled = false;
                        principal.btnDireccion.Enabled = false;
                        principal.btnTeneduriaLibros.Enabled = false;
                        break;

                    case 17:
                        MessageBox.Show("Ingreso por Intendencia");
                        principal.btnCompras.Enabled = false;
                        principal.btnTransporte.Enabled = false;
                        principal.btnContable.Enabled = false;
                        principal.btnProcesamiento.Enabled = false;
                        principal.btnIndustriales.Enabled = false;
                        principal.btnComunicaciones.Enabled = false;
                        principal.btnTesoreria.Enabled = false;
                        principal.btnProcesamientoDatos.Enabled = false;
                        principal.btnUsuarios.Enabled=false;
                        principal.btnDireccion.Enabled = false;
                        principal.btnTeneduriaLibros.Enabled = false;
                        break;

                    case 18:
                        MessageBox.Show("Ingreso por Transporte");
                        principal.btnCompras.Enabled = false;
                        principal.btnIntendencia.Enabled = false;
                        principal.btnContable.Enabled = false;
                        principal.btnIndustriales.Enabled = false;
                        principal.btnTesoreria.Enabled = false;
                        principal.btnProcesamientoDatos.Enabled = false;
                        principal.btnComunicaciones.Enabled = false;
                        principal.btnProcesamiento.Enabled = false;
                        principal.btnUsuarios.Enabled = false;
                        principal.btnDireccion.Enabled = false;
                        principal.btnTeneduriaLibros.Enabled = false;
                        break;
                    
                    case 3:
                        MessageBox.Show("Ingreso por División Compras");
                        principal.btnCompras.Enabled = true;
                        principal.btnIntendencia.Enabled = false;
                        principal.btnContable.Enabled = false;
                        principal.btnTransporte.Enabled = false;
                        principal.btnIndustriales.Enabled = false;
                        principal.btnTesoreria.Enabled = false;
                        principal.btnProcesamientoDatos.Enabled = false;
                        principal.btnComunicaciones.Enabled = false;
                        principal.btnProcesamiento.Enabled = false;
                        principal.btnUsuarios.Enabled = true;
                        principal.btnDireccion.Enabled = false;
                        principal.btnTeneduriaLibros.Enabled = false;
                        break;

                    case 19:
                        MessageBox.Show("Ingreso por Industriales");
                        principal.btnCompras.Enabled = false;
                        principal.btnIntendencia.Enabled = false;
                        principal.btnTransporte.Enabled = false;
                        principal.btnContable.Enabled = false;
                        principal.btnProcesamientoDatos.Enabled = false;
                        principal.btnIndustriales.Enabled = true;
                        principal.btnTesoreria.Enabled = false;
                        principal.btnComunicaciones.Enabled = false;
                        principal.btnProcesamiento.Enabled = false;
                        principal.btnUsuarios.Enabled = false;
                        principal.btnDireccion.Enabled = false;
                        principal.btnTeneduriaLibros.Enabled = false;
                        break;

                    case 9:
                        MessageBox.Show("Ingreso por Dirección");
                        principal.btnCompras.Enabled = false;
                        principal.btnIntendencia.Enabled = false;
                        principal.btnTransporte.Enabled = false;
                        principal.btnContable.Enabled = false;
                        principal.btnProcesamientoDatos.Enabled = false;
                        principal.btnIndustriales.Enabled = false;
                        principal.btnTesoreria.Enabled = false;
                        principal.btnComunicaciones.Enabled = false;
                        principal.btnProcesamiento.Enabled = false;
                        principal.btnUsuarios.Enabled = false;
                        principal.btnDireccion.Enabled = true;
                        principal.btnTeneduriaLibros.Enabled = false;
                        break;

                    case 5:
                        MessageBox.Show("Ingreso por Teneduría de Libros");
                        principal.btnCompras.Enabled = false;
                        principal.btnIntendencia.Enabled = false;
                        principal.btnTransporte.Enabled = false;
                        principal.btnContable.Enabled = false;
                        principal.btnProcesamientoDatos.Enabled = false;
                        principal.btnIndustriales.Enabled = false;
                        principal.btnTesoreria.Enabled = false;
                        principal.btnComunicaciones.Enabled = false;
                        principal.btnProcesamiento.Enabled = false;
                        principal.btnUsuarios.Enabled = false;
                        principal.btnDireccion.Enabled = false;
                        principal.btnTeneduriaLibros.Enabled = true;
                        break;

                    default:
                        break;
                }

                principal.StartPosition = FormStartPosition.CenterScreen;
                principal.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al intentar iniciar sesión: " + ex.Message,
                                "Error del Sistema",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }


        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
