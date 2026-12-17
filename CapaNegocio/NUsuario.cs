using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using CapaDatos;


namespace CapaNegocio
{
    public class NUsuario
    {
        /*public static DataTable Login(string nombre_usuario, string pasword)
        {
            DUsuario Obj = new DUsuario();
            Obj.Nombre_usuario = nombre_usuario;
            Obj.Password = pasword;

            return Obj.Login(Obj);
        }*/

        public static DataTable Login(string nombre_usuario, string pasword)
        {
            DUsuario Obj = new DUsuario();
            Obj.Nombre_usuario = nombre_usuario;
            Obj.Password = pasword;
            

            return Obj.Login(Obj);
        }


        //metodo Mostrar que llama al metodo Mostrar de la clase DCliente

        public static DataTable Mostrar()
        {
            DUsuario Obj = new DUsuario();
            return Obj.Mostrar();
        }

        //metodo Buscar que llama al metodo Buscar de la clase DCliente

        public static DataTable Buscar(string textobuscar)
        {
            DUsuario Obj = new DUsuario();
            Obj.Textobuscar = textobuscar;
            return Obj.Buscar(Obj);
        }

        public static DataTable BuscarLegajo(int legajo)
        {
            DUsuario Obj = new DUsuario();
            return Obj.BuscarLegajo(legajo);
        }

        //se lo pone aqui por el nivel de proteccion de la conexion cn
        public static DataTable MostrarRoles()
        {
            DUsuario Obj = new DUsuario();
            return Obj.MostrarRoles();
        }

        //inicio metodos con auditoria
        public static string Insertar(string nombreUsuario, string pasword, int dni, int rolesId, int legajo, int sectorId, byte activo, int usuarioEjecutorId)
        {
            return new DUsuario().InsertarCompleto(nombreUsuario, pasword, dni, rolesId, legajo, sectorId, activo, usuarioEjecutorId);
        }

        public static string Editar(int idUsuario, string nombreUsuario, string pasword, int dni, int rolesId, int legajo, int sectorId, byte activo, int usuarioEjecutorId)
        {
            return new DUsuario().Editar(idUsuario, nombreUsuario, pasword, dni, rolesId, legajo, sectorId, activo, usuarioEjecutorId);
        }

        public static string Eliminar(int idUsuario, int usuarioEjecutorId)
        {
            return new DUsuario().Eliminar(idUsuario, usuarioEjecutorId);
        }
        //fin metodos con auditoria
    }
}
