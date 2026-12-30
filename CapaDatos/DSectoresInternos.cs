using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class DSectoresInternos
    {//inicio clase
        private int _Id_sectores_internos;
        private string _Sectores_internos;
       
        public int Id_sectores_internos
        {
            get
            {
                return _Id_sectores_internos;
            }

            set
            {
                _Id_sectores_internos = value;
            }
        }

        public string Sectores_internos
        {
            get
            {
                return _Sectores_internos; 
            }

            set
            {
                _Sectores_internos = value;
            }
        }

        public DSectoresInternos()
        {

        }

        public DSectoresInternos(int id_sectores_internos, string sectores_internos)
        {
            this.Id_sectores_internos = id_sectores_internos;
            this.Sectores_internos = sectores_internos;
        }

       

        //metodo mostrar
        public DataTable Mostrar()
        {//inicio mostrar
            DataTable DtResultado = new DataTable("sectores_internos");
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                SqlCon.ConnectionString = Conexion.Cn;
                SqlCommand SqlCmd = new SqlCommand();
                SqlCmd.Connection = SqlCon;
                SqlCmd.CommandType = CommandType.StoredProcedure;
                SqlCmd.CommandText = "spMostrarSectoresInternos";
                //spmostrar_tipo_cliente

                SqlDataAdapter SqlDat = new SqlDataAdapter(SqlCmd);
                SqlDat.Fill(DtResultado);




            }
            catch (Exception)
            {

                return null;
            }
            return DtResultado;
        }//fin mostrar

        // Método Insertar
        public string Insertar(DSectoresInternos Sector)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                SqlCon.ConnectionString = Conexion.Cn;
                SqlCon.Open();
                SqlCommand SqlCmd = new SqlCommand("spInsertarSectorInterno", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;

                SqlParameter ParNombre = new SqlParameter("@sectores_internos", SqlDbType.VarChar, 100);
                ParNombre.Value = Sector.Sectores_internos;
                SqlCmd.Parameters.Add(ParNombre);

                SqlCmd.ExecuteNonQuery();
                rpta = "OK";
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

        // Método Editar
        public string Editar(DSectoresInternos Sector)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                SqlCon.ConnectionString = Conexion.Cn;
                SqlCon.Open();
                SqlCommand SqlCmd = new SqlCommand("spEditarSectorInterno", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;

                SqlParameter ParId = new SqlParameter("@id_sectores_internos", SqlDbType.Int);
                ParId.Value = Sector.Id_sectores_internos;
                SqlCmd.Parameters.Add(ParId);

                SqlParameter ParNombre = new SqlParameter("@sectores_internos", SqlDbType.VarChar, 100);
                ParNombre.Value = Sector.Sectores_internos;
                SqlCmd.Parameters.Add(ParNombre);

                SqlCmd.ExecuteNonQuery();
                rpta = "OK";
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

        // Método Eliminar
        public string Eliminar(DSectoresInternos Sector)
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                SqlCon.ConnectionString = Conexion.Cn;
                SqlCon.Open();
                SqlCommand SqlCmd = new SqlCommand("spEliminarSectorInterno", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;

                SqlParameter ParId = new SqlParameter("@id_sectores_internos", SqlDbType.Int);
                ParId.Value = Sector.Id_sectores_internos;
                SqlCmd.Parameters.Add(ParId);

                SqlCmd.ExecuteNonQuery();
                rpta = "OK";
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

        // Método Buscar
        public DataTable Buscar(DSectoresInternos Sector)
        {
            DataTable DtResultado = new DataTable("sectores_internos");
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                SqlCon.ConnectionString = Conexion.Cn;
                SqlCommand SqlCmd = new SqlCommand("spBuscarSectorInterno", SqlCon);
                SqlCmd.CommandType = CommandType.StoredProcedure;

                SqlParameter ParTexto = new SqlParameter("@textobuscar", SqlDbType.VarChar, 100);
                ParTexto.Value = Sector.Sectores_internos;
                SqlCmd.Parameters.Add(ParTexto);

                SqlDataAdapter SqlDat = new SqlDataAdapter(SqlCmd);
                SqlDat.Fill(DtResultado);
            }
            catch (Exception)
            {
                return null;
            }
            return DtResultado;
        }

    }//fin clase
}
