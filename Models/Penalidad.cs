using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoHotel.Models
{
    public class Penalidad
    {
        public int IdPenalidad { get; set; }
        public int IdRecepcion { get; set; }
        public decimal Costo { get; set; }
        public string Observacion { get; set; }

        public Recepcion oRecepcion { get; set; }

        public DateTime FechaCreacion { get; set; }
        public DateTime Fecha { get; set; }
        public string FechaCreacionTexto { get; set; }

        public int IdUsuario { get; set; }

        public bool Estado { get; set; }
    }
}