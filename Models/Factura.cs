using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace ProyectoHotel.Models
{
    public class Factura
    {
        public int IdFactura { get; set; }
        public int NumeroFactura { get; set; }
        public int Numero { get; set; }
        public decimal Total { get; set; }
        public Recepcion oRecepcion { get; set; }

        public DateTime FechaCreacion { get; set; }
        public string FechaCreacionTexto { get; set; }

        public string Fecha { get; set; }
        public string Hora { get; set; }

        public int Estado { get; set; }

        public string Observacion { get; set; }
        public int IdUsuario { get; set; }
        public int nit { get; set; }
        public string Nombre { get; set; }

        public List<Venta> ListaTienda { get; set; }
        public List<Venta> ListaServicio { get; set; }
        public List<Penalidad> ListaPenalidad { get; set; }


    }
}