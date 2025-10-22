using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoHotel.Models
{
    public class Servicio
    {
        public int IdServicio { get; set; }
        public Recepcion oRecepcion { get; set; }
        public string Nombre { get; set; }
        public string Detalle { get; set; }
        public decimal Precio { get; set; }
        public string PrecioTexto { get; set; }
        public int Cantidad { get; set; }
        public bool Estado { get; set; }
        public string EstadoTexto { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string FechaCreacionTexto { get; set; }

        //public List<DetalleVenta> oDetalleVenta { get; set; }
        //public DetalleVenta oDetalleVent { get; set; }
    }

}