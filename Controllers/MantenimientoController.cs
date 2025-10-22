using ProyectoHotel.Logica;
using ProyectoHotel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProyectoHotel.Controllers
{
    public class MantenimientoController : Controller
    {
        // GET: pantalla de habitaciones
        public ActionResult Habitaciones()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        // GET: pantalla de categorias
        public ActionResult Categoria()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        // GET: Pantalla de pisos
        public ActionResult Pisos()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }


        // lista de las categorias
        [HttpGet]
        public JsonResult ListarCategoria()
        {
            List<Categoria> oLista = new List<Categoria>();
            oLista = CategoriaLogica.Instancia.Listar();
            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        // guardar datos de una nueva categoria o guardar cambios
        [HttpPost]
        public JsonResult GuardarCategoria(Categoria objeto)
        {
            bool respuesta = false;
            respuesta = (objeto.IdCategoria == 0) ? CategoriaLogica.Instancia.Registrar(objeto) : CategoriaLogica.Instancia.Modificar(objeto);
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }

        // eliminar datos de una categoria seleccionada
        [HttpPost]
        public JsonResult EliminarCategoria(int id)
        {
            bool respuesta = false;
            respuesta = CategoriaLogica.Instancia.Eliminar(id);
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }

        // lista de los pisos registrados
        [HttpGet]
        public JsonResult ListarPiso()
        {
            List<Piso> oLista = new List<Piso>();
            oLista = PisoLogica.Instancia.Listar();
            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        // guardar datos de un piso o modificar datos
        [HttpPost]
        public JsonResult GuardarPiso(Piso objeto)
        {
            bool respuesta = false;
            respuesta = (objeto.IdPiso == 0) ? PisoLogica.Instancia.Registrar(objeto) : PisoLogica.Instancia.Modificar(objeto);
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }

        // eliminar datos del piso seleccionado
        [HttpPost]
        public JsonResult EliminarPiso(int id)
        {
            bool respuesta = false;
            respuesta = PisoLogica.Instancia.Eliminar(id);
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }

        // lista de habitaciones 
        [HttpGet]
        public JsonResult ListarHabitacion()
        {
            List<Habitacion> oLista = new List<Habitacion>();
            oLista = HabitacionLogica.Instancia.ListarHab();
            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        // guardar o modificar datos de una habitacion
        [HttpPost]
        public JsonResult GuardarHabitacion(Habitacion objeto)
        {
            bool respuesta = false;
            respuesta = (objeto.IdHabitacion == 0) ? HabitacionLogica.Instancia.Registrar(objeto) : HabitacionLogica.Instancia.Modificar(objeto);
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }

        // eliminar datos de una habitacion seleccionada
        [HttpPost]
        public JsonResult EliminarHabitacion(int id)
        {
            bool respuesta = false;

            if (HabitacionLogica.Instancia.EstaLibre(id))
            {
                respuesta = HabitacionLogica.Instancia.Eliminar(id);
            }

            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }
    }
}