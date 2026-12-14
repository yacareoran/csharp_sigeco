using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CapaDatos;

namespace CapaNegocio
{
    public class NUnidadMedida
    {

        //metodo mostrar
        public static DataTable Mostrar()
        {
            DUnidadMedida Obj = new DUnidadMedida();
            return Obj.Mostrar();
        }
        public static string Insertar(string unidadMedida)
        {
            DUnidadMedida Obj = new DUnidadMedida();
            Obj.Unidad_medida = unidadMedida;
            return Obj.Insertar(Obj);
        }

        public static string Editar(int idUnidadMedida, string unidadMedida)
        {
            DUnidadMedida Obj = new DUnidadMedida();
            Obj.Id_unidad_medida = idUnidadMedida;
            Obj.Unidad_medida = unidadMedida;
            return Obj.Editar(Obj);
        }

        public static string Eliminar(int idUnidadMedida)
        {
            DUnidadMedida Obj = new DUnidadMedida();
            Obj.Id_unidad_medida = idUnidadMedida;
            return Obj.Eliminar(Obj);
        }
    }
}
