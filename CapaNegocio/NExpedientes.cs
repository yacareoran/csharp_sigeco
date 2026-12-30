using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CapaDatos;


namespace CapaNegocio
{
    public class NExpedientes
    {
        public static string Insertar(string expediente_interno, string caratula, DateTime fecha_creacion,
                                      int sector_iniciador, int sector_destino, decimal monto_total,
                                      int usuario_iniciador, DataTable dtPedidos)
        {
            DExpedientes Obj = new DExpedientes();
            Obj.Expediente_interno = expediente_interno;
            Obj.Caratula = caratula;
            Obj.Fecha_creacion = fecha_creacion;
            Obj.Sector_iniciador = sector_iniciador;
            Obj.Sector_destino = sector_destino;
            Obj.Monto_total = monto_total;
            Obj.Usuario_iniciador = usuario_iniciador;

            List<DExpedientesPedido> detalles = new List<DExpedientesPedido>();
            foreach (DataRow row in dtPedidos.Rows)
            {
                DExpedientesPedido detalle = new DExpedientesPedido();
                detalle.Pedido_id = Convert.ToInt32(row["pedido_id"]);
                detalle.Fecha_expedientes_pedido = fecha_creacion;
                detalle.Is_activo = true; // Lo marcamos activo por defecto al crearlo
                detalles.Add(detalle);
            }

            return Obj.Insertar(Obj, detalles);
        }

        public static DataTable BuscarExpedientexNumero(string expedienteInterno)
        {
            DExpedientes Obj = new DExpedientes();
            return Obj.BuscarExpedientexNumero(expedienteInterno);
        }

        public static DataTable BuscarExpedientexCaratula(string caratula, int sectorDestinoId = 0)
        {
            return new DExpedientes().BuscarExpedientexCaratula(caratula, sectorDestinoId);
        }


        public static string InsertarSeguimientoExpediente(int expedienteId, int sectorDestinoId, int estadoId, int usuarioId, string sectorOrigenNombre, string comentario)
        {
            DExpedientes Obj = new DExpedientes();
            return Obj.InsertarSeguimientoExpediente(expedienteId, sectorDestinoId, estadoId, usuarioId, sectorOrigenNombre, comentario);
        }

        public static DataTable MostrarTrazabilidadExpediente(int expedienteId)
        {
            DExpedientes Obj = new DExpedientes();
            return Obj.MostrarTrazabilidadExpediente(expedienteId);
        }

        public static string RecibirSeguimientoExpediente(int expedienteId, int usuarioReceptorId)
        {
            DExpedientes Obj = new DExpedientes();
            return Obj.RecibirSeguimientoExpediente(expedienteId, usuarioReceptorId);
        }

        public static string GenerarProximoNumeroExpediente()
        {
            int maxActual = new DExpedientes().NumeroMaximoExpedientes();
            int siguiente = maxActual + 1;
            return $"04-{siguiente}";
        }

        public static int ObtenerNumeroMaximoExpedientes()
        {
            return new DExpedientes().NumeroMaximoExpedientes();
        }



    }
}
