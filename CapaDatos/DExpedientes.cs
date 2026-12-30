using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class DExpedientes
    {
        // Propiedades completas según tu tabla "expedientes"
        public int Id_expediente { get; set; }
        public string Expediente_interno { get; set; }
        public string Caratula { get; set; }
        public DateTime Fecha_creacion { get; set; }
        public int Sector_iniciador { get; set; }
        public int Sector_destino { get; set; }
        public decimal Monto_total { get; set; }
        public int Usuario_iniciador { get; set; }

        public DExpedientes() { }

        // Método Insertar con Transacción (Cabecera Expediente + Pedidos vinculados)
        public string Insertar(DExpedientes Expediente, List<DExpedientesPedido> DetallesPedidos)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                SqlCon.ConnectionString = Conexion.Cn;
                SqlCon.Open();

                SqlTransaction SqlTra = SqlCon.BeginTransaction();

                SqlCommand SqlCmd = new SqlCommand();
                SqlCmd.Connection = SqlCon;
                SqlCmd.Transaction = SqlTra;
                SqlCmd.CommandText = "sp_insertarExpedientes";
                SqlCmd.CommandType = CommandType.StoredProcedure;

                SqlParameter ParIdExpediente = new SqlParameter();
                ParIdExpediente.ParameterName = "@id_expediente";
                ParIdExpediente.SqlDbType = SqlDbType.Int;
                ParIdExpediente.Direction = ParameterDirection.Output;
                SqlCmd.Parameters.Add(ParIdExpediente);

                SqlCmd.Parameters.Add("@expediente_interno", SqlDbType.VarChar, 50).Value = Expediente.Expediente_interno;
                SqlCmd.Parameters.Add("@caratula", SqlDbType.VarChar, 250).Value = Expediente.Caratula;
                SqlCmd.Parameters.Add("@fecha_creacion", SqlDbType.Date).Value = Expediente.Fecha_creacion;
                SqlCmd.Parameters.Add("@sector_iniciador", SqlDbType.Int).Value = Expediente.Sector_iniciador;
                SqlCmd.Parameters.Add("@sector_destino", SqlDbType.Int).Value = Expediente.Sector_destino;

                // Parámetro @monto_total con precisión (18, 2) para no perder los centavos
                SqlParameter ParMontoTotal = new SqlParameter("@monto_total", SqlDbType.Decimal);
                ParMontoTotal.Precision = 18;
                ParMontoTotal.Scale = 2;
                ParMontoTotal.Value = Expediente.Monto_total;
                SqlCmd.Parameters.Add(ParMontoTotal);

                SqlCmd.Parameters.Add("@usuario_iniciador", SqlDbType.Int).Value = Expediente.Usuario_iniciador;

                SqlCmd.ExecuteNonQuery();

                Expediente.Id_expediente = Convert.ToInt32(SqlCmd.Parameters["@id_expediente"].Value);
                rpta = "OK";

                // Insertamos cada pedido acumulado en la tabla intermedia expedientes_pedido
                foreach (DExpedientesPedido item in DetallesPedidos)
                {
                    item.Expediente_id = Expediente.Id_expediente;
                    rpta = item.Insertar(item, ref SqlCon, ref SqlTra);
                    if (rpta != "OK")
                    {
                        break;
                    }
                }

                if (rpta == "OK")
                {
                    SqlTra.Commit();
                }
                else
                {
                    SqlTra.Rollback();
                }
            }
            catch (Exception ex)
            {
                rpta = ex.Message;
            }
            finally
            {
                if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
            }
            return rpta;
        }

        // Conservamos tu método BuscarxId original
        public DataTable BuscarxId(DExpedientes Expedientes)
        {
            DataTable DtResultado = new DataTable("expedientes");
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                SqlCon.ConnectionString = Conexion.Cn;
                SqlCommand SqlCmd = new SqlCommand();
                SqlCmd.Connection = SqlCon;
                SqlCmd.CommandType = CommandType.StoredProcedure;
                SqlCmd.CommandText = "sp_buscarExpedientesxId";

                SqlParameter ParIdexpedientes = new SqlParameter();
                ParIdexpedientes.ParameterName = "@id_expediente";
                ParIdexpedientes.SqlDbType = SqlDbType.Int;
                ParIdexpedientes.Value = Expedientes.Id_expediente;
                SqlCmd.Parameters.Add(ParIdexpedientes);

                SqlDataAdapter SqlDat = new SqlDataAdapter(SqlCmd);
                SqlDat.Fill(DtResultado);
            }
            catch (Exception)
            {
                return null;
            }
            return DtResultado;
        }

        // Buscar expediente por Número Interno
        public DataTable BuscarExpedientexNumero(string expedienteInterno)
        {
            DataTable DtResultado = new DataTable("expedientes");
            using (SqlConnection SqlCon = new SqlConnection(Conexion.Cn))
            {
                try
                {
                    using (SqlCommand SqlCmd = new SqlCommand("buscar_ExpedientesxNumero", SqlCon))
                    {
                        SqlCmd.CommandType = CommandType.StoredProcedure;
                        SqlCmd.Parameters.Add("@expediente_interno", SqlDbType.VarChar, 50).Value = expedienteInterno;

                        SqlDataAdapter SqlDat = new SqlDataAdapter(SqlCmd);
                        SqlDat.Fill(DtResultado);
                    }
                }
                catch (Exception)
                {
                    DtResultado = null;
                }
            }
            return DtResultado;
        }

        // Buscar expediente por Carátula (para búsqueda mientras escribe)
        public DataTable BuscarExpedientexCaratula(string caratula, int sectorDestinoId = 0)
        {
            DataTable DtResultado = new DataTable("expedientes");
            using (SqlConnection SqlCon = new SqlConnection(Conexion.Cn))
            {
                try
                {
                    using (SqlCommand SqlCmd = new SqlCommand("buscar_ExpedientesxCaratula", SqlCon))
                    {
                        SqlCmd.CommandType = CommandType.StoredProcedure;
                        SqlCmd.Parameters.Add("@caratula", SqlDbType.VarChar, 250).Value = caratula;
                        SqlCmd.Parameters.Add("@sector_destino_id", SqlDbType.Int).Value = sectorDestinoId;

                        SqlDataAdapter SqlDat = new SqlDataAdapter(SqlCmd);
                        SqlDat.Fill(DtResultado);
                    }
                }
                catch (Exception)
                {
                    DtResultado = null;
                }
            }
            return DtResultado;
        }


        // Registrar un pase / movimiento de expediente
        public string InsertarSeguimientoExpediente(int expedienteId, int sectorDestinoId, int estadoId, int usuarioId, string sectorOrigenNombre, string comentario)
        {
            string rpta = "";
            using (SqlConnection SqlCon = new SqlConnection(Conexion.Cn))
            {
                try
                {
                    SqlCon.Open();
                    using (SqlCommand SqlCmd = new SqlCommand("sp_InsertarSeguimientoExpediente", SqlCon))
                    {
                        SqlCmd.CommandType = CommandType.StoredProcedure;

                        SqlCmd.Parameters.Add("@expediente_id", SqlDbType.Int).Value = expedienteId;
                        SqlCmd.Parameters.Add("@sector_destino_id", SqlDbType.Int).Value = sectorDestinoId;
                        SqlCmd.Parameters.Add("@estado_id", SqlDbType.Int).Value = estadoId;
                        SqlCmd.Parameters.Add("@usuario_id", SqlDbType.Int).Value = usuarioId;
                        SqlCmd.Parameters.Add("@sector_origen_nombre", SqlDbType.VarChar, 150).Value =
                            string.IsNullOrWhiteSpace(sectorOrigenNombre) ? (object)DBNull.Value : sectorOrigenNombre.Trim();
                        SqlCmd.Parameters.Add("@comentario", SqlDbType.VarChar, 500).Value =
                            string.IsNullOrWhiteSpace(comentario) ? (object)DBNull.Value : comentario.Trim();

                        SqlCmd.ExecuteNonQuery();
                        rpta = "OK";
                    }
                }
                catch (Exception ex)
                {
                    rpta = ex.Message;
                }
            }
            return rpta;
        }

        // Mostrar toda la trazabilidad histórica de un expediente
        public DataTable MostrarTrazabilidadExpediente(int expedienteId)
        {
            DataTable DtResultado = new DataTable("seguimiento_expediente");
            using (SqlConnection SqlCon = new SqlConnection(Conexion.Cn))
            {
                try
                {
                    using (SqlCommand SqlCmd = new SqlCommand("sp_MostrarTrazabilidadExpediente", SqlCon))
                    {
                        SqlCmd.CommandType = CommandType.StoredProcedure;
                        SqlCmd.Parameters.Add("@expediente_id", SqlDbType.Int).Value = expedienteId;

                        SqlDataAdapter SqlDat = new SqlDataAdapter(SqlCmd);
                        SqlDat.Fill(DtResultado);
                    }
                }
                catch (Exception)
                {
                    DtResultado = null;
                }
            }
            return DtResultado;
        }

        //Para recepción de expedientes
        public string RecibirSeguimientoExpediente(int expedienteId, int usuarioReceptorId)
        {
            string rpta = "";
            using (SqlConnection SqlCon = new SqlConnection(Conexion.Cn))
            {
                try
                {
                    SqlCon.Open();
                    using (SqlCommand SqlCmd = new SqlCommand("sp_RecibirSeguimientoExpediente", SqlCon))
                    {
                        SqlCmd.CommandType = CommandType.StoredProcedure;
                        SqlCmd.Parameters.Add("@expediente_id", SqlDbType.Int).Value = expedienteId;
                        SqlCmd.Parameters.Add("@usuario_receptor_id", SqlDbType.Int).Value = usuarioReceptorId;
                        SqlCmd.ExecuteNonQuery();
                        rpta = "OK";
                    }
                }
                catch (Exception ex)
                {
                    rpta = ex.Message;
                }
            }
            return rpta;
        }

        //Para obtener el numero mas grande para generar número de exediente
        public int NumeroMaximoExpedientes()
        {
            int maxNumero = 0;
            using (SqlConnection SqlCon = new SqlConnection(Conexion.Cn))
            {
                try
                {
                    SqlCon.Open();
                    using (SqlCommand SqlCmd = new SqlCommand("NumeroMaximoExpedientes", SqlCon))
                    {
                        SqlCmd.CommandType = CommandType.StoredProcedure;

                        SqlParameter parMax = new SqlParameter("@MaxNumero", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        SqlCmd.Parameters.Add(parMax);

                        SqlCmd.ExecuteNonQuery();

                        if (parMax.Value != null && parMax.Value != DBNull.Value)
                        {
                            maxNumero = Convert.ToInt32(parMax.Value);
                        }
                    }
                }
                catch (Exception)
                {
                    maxNumero = -1;
                }
            }
            return maxNumero;
        }


    }
}
