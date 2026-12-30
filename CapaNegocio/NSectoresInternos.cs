using CapaDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{
    public class NSectoresInternos
    {//inicio clase
     //metodo mostrar
        public static DataTable Mostrar()
        {
            DSectoresInternos Obj = new DSectoresInternos();
            return Obj.Mostrar();
        }
        public static string Insertar(string sectores_internos)
        {
            DSectoresInternos Obj = new DSectoresInternos();
            Obj.Sectores_internos = sectores_internos;
            return Obj.Insertar(Obj);
        }

        public static string Editar(int id_sectores_internos, string sectores_internos)
        {
            DSectoresInternos Obj = new DSectoresInternos();
            Obj.Id_sectores_internos = id_sectores_internos;
            Obj.Sectores_internos = sectores_internos;
            return Obj.Editar(Obj);
        }

        public static string Eliminar(int id_sectores_internos)
        {
            DSectoresInternos Obj = new DSectoresInternos();
            Obj.Id_sectores_internos = id_sectores_internos;
            return Obj.Eliminar(Obj);
        }

        public static DataTable Buscar(string textobuscar)
        {
            DSectoresInternos Obj = new DSectoresInternos();
            Obj.Sectores_internos = textobuscar;
            return Obj.Buscar(Obj);
        }

    }//fin clase

}
