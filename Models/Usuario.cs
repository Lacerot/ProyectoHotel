using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoHotel.Models
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public Persona oPersona { get; set; }

        public string FechaCreacion { get; set; }

        public string User { get; set; }

        public string Clave { get; set; }
        public TipoUsuario oTipoUsuario { get; set; }
        public TipoPersona oTipoPersona { get; set; }

        public bool Estado { get; set; }
        public string Pregunta { get; set; }
        public string Respuesta { get; set; }


    }
}