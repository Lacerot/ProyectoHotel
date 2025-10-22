using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoHotel.Models
{
    public class Reserva
    {
        public int IdReserva { get; set; }
        public int IdPersona { get; set; }
        public int IdHabitacion { get; set; }
        public int IdCategoria { get; set; }
        public int IdPiso { get; set; }
        public int EstadoReserva { get; set; }
        public string Observacion { get; set; }
        public int IdUsuario { get; set; }
        public decimal Precio { get; set; }
        public string PrecioTexto { get; set; }

        public decimal PrecioRestante { get; set; }

        public int Personas { get; set; }

        public decimal Adelanto { get; set; }
        public string AdelantoTexto { get; set; }

        public DateTime FechaReserva { get; set; }
        public string FechaReservaTexto { get; set; }

        public DateTime FechaEntrada { get; set; }
        public string FechaEntradaTexto { get; set; }

        public DateTime FechaSalida { get; set; }
        public string FechaSalidaTexto { get; set; }

        public Persona oCliente { get; set; }
        public Habitacion oHabitacion { get; set; }


        public Recepcion oRecepcion { get; set; }

    }
}