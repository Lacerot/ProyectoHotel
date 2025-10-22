using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoHotel.Models
{
    public class Persona
    {
        public int IdPersona { get; set; }
        public int IdRecepcion { get; set;}

        public string TipoDocumento { get; set; }
        public string Documento { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }

        public DateTime? FechaNacimiento { get; set; }  // este permite que la fecha sea null:         public DateTime? FechaNacimiento { get; set; }
        public string FechaNacimientoTexto { get; set; }
        public string FechaNacimientoTextoLista { get; set; }

        public string EstadoCivil { get; set; }
        public string Procedencia { get; set; }
        public string Extension { get; set; }
        public string Nacionalidad { get; set; }
        public string FechaCreacion { get; set; }


        public int Ocupacion { get; set; }
        public string User { get; set; }



        public string Clave { get; set; }
        public TipoPersona oTipoPersona { get; set; }

        public bool Estado { get; set; }
        public string Pregunta { get; set; }
        public string Respuesta { get; set; }


    }
}