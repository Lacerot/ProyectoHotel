using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoHotel.Models
{
    public class Habitacion
    {
        public int IdHabitacion { get; set; }
        public string Numero { get; set; }
        public string Detalle { get; set; }
        public decimal Precio { get; set; }
        public string PrecioTexto { get; set; }
        public Piso oPiso { get; set; }
        public Categoria oCategoria { get; set; }
        public EstadoHabitacion oEstadoHabitacion { get; set; }
        public bool Estado { get; set; }


        //public List<Recepcion> oRecepcion { get; set; }
        public DateTime FechaEntrada { get; set; }
        public string FechaEntradaTexto { get; set; }
        public DateTime FechaSalida { get; set; }
        public string FechaSalidaTexto { get; set; }
    }
}