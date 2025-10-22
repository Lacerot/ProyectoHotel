using ClosedXML.Excel;
using ProyectoHotel.Logica;
using ProyectoHotel.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;


using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.IO.Font.Constants;
using iText.Kernel.Colors; // Para colores, si se usan
using iText.Kernel.Font;
using System.IO;

namespace ProyectoHotel.Controllers
{
    public class ReporteController : Controller
    {
        // Entrar en Reportes
        // GET: pantalla de productos
        public ActionResult Productos()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        // pantalla de servicios
        public ActionResult Servicios()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        // pantalla de penalidades
        public ActionResult Penalidades()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        // pantalla de ocupaciones
        public ActionResult Ocupaciones()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        //pantalla de reservas
        public ActionResult Reservas()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        //pantalla de facturas
        public ActionResult Facturas()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        // pantalla de caja // version beta
        //public ActionResult Caja()
        //{
        //    if (Session["Usuario"] == null)
        //        return RedirectToAction("Index", "Login");

        //    return View();
        //}


        // ver lista de las ocupaciones filtradas
        [HttpGet]
        public JsonResult verOcupacion(int estado, string documento, int IdHabitacion, string FechaEntradaTexto, string FechaSalidaTexto,
                                           int idpiso, int idcategoria, int idusuario)
        {
            List<Recepcion> oLista = new List<Recepcion>();
            oLista = ReporteLogica.Instancia.ListarOcupacion(estado, documento, IdHabitacion, FechaEntradaTexto, FechaSalidaTexto, idpiso, idcategoria, idusuario);
            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        // ver lista de las ventas de productos filtrado
        [HttpGet]
        public JsonResult verVenta(string estado, string documento, int IdHabitacion, string FechaEntradaTexto, string FechaSalidaTexto,
                                   int idcategoria , decimal MontoInicial, decimal MontoFinal, int idusuario)
        {
            List<Venta> oLista = new List<Venta>();
            oLista = ReporteLogica.Instancia.ListarVenta(estado, documento, IdHabitacion, FechaEntradaTexto, FechaSalidaTexto, idcategoria, MontoInicial, MontoFinal, idusuario);
            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        // ver lista de los servicios prestados bajo filtrado
        [HttpGet]
        public JsonResult verServicio(string estado, string documento, int IdHabitacion, string FechaEntradaTexto, string FechaSalidaTexto,
                           int idcategoria, decimal MontoInicial, decimal MontoFinal, int idusuario)
        {
            List<Venta> oLista = new List<Venta>();
            oLista = ReporteLogica.Instancia.ListarServicio(estado, documento, IdHabitacion, FechaEntradaTexto, FechaSalidaTexto, idcategoria, MontoInicial, MontoFinal, idusuario);
            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        //  ver lista de las penalidades bajo filtrado
        [HttpGet]
        public JsonResult verPenalidad(int IdHabitacion, string FechaEntradaTexto, string FechaSalidaTexto, int idusuario, string documento,
                           decimal MontoInicial, decimal MontoFinal, int idpiso)
        {
            List<Penalidad> oLista = new List<Penalidad>();
            oLista = ReporteLogica.Instancia.ListarPenalidad(IdHabitacion, FechaEntradaTexto, FechaSalidaTexto, idusuario, documento, MontoInicial, MontoFinal, idpiso);
            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        //  ver lista de las reservas bajo filtrado
        [HttpGet]
        public JsonResult verReservacion(int estado, string documento, int IdHabitacion, string FechaEntradaTexto, string FechaSalidaTexto,
                                           int idpiso, int idcategoria, int idusuario)
        {
            List<Reserva> oLista = new List<Reserva>();
            oLista = ReporteLogica.Instancia.ListarReservacion(estado, documento, IdHabitacion, FechaEntradaTexto, FechaSalidaTexto, idpiso, idcategoria, idusuario);
            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        //  ver lista de las facturas bajo filtrado
        [HttpGet]
        public JsonResult verFactura(int estado, string documento, int IdHabitacion, string FechaEntradaTexto, string FechaSalidaTexto,
                                           int monto, int nit, int idusuario)
        {
            List<Factura> oLista = new List<Factura>();
            oLista = ReporteLogica.Instancia.ListarFactura(estado, documento, IdHabitacion, FechaEntradaTexto, FechaSalidaTexto, monto, nit, idusuario);
            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        //  ver lista de la caja bajo filtrado       PENDIENTE
        //[HttpGet]
        //public JsonResult verCaja(string FechaEntradaTexto, string FechaSalidaTexto)
        //{
        //    List<Recepcion> oLista = new List<Recepcion>();
        //    oLista = ReporteLogica.Instancia.ListarCaja(FechaEntradaTexto, FechaSalidaTexto);
        //    return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        //}


        // emitir reporte en formato exel de los productos
        //[HttpPost]
        //public FileResult ExportarProductos(string estado,string fechainicio, string fechafin)
        //{

        //    DataTable dt = ReporteLogica.Instancia.Productos(estado,fechainicio,fechafin);

        //    dt.TableName = "Datos";
        //    using (XLWorkbook wb = new XLWorkbook())
        //    {
        //        wb.Worksheets.Add(dt);
        //        using (MemoryStream stream = new MemoryStream())
        //        {
        //            wb.SaveAs(stream);
        //            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Reporte Productos " + DateTime.Now.ToString() + ".xlsx");
        //        }
        //    }
        //}


        // emitir reporte en formato exel de los productos
        //[HttpPost]
        //public FileResult ExportarRecepciones(string idhabitacion, string fechainicio, string fechafin)
        //{

        //    DataTable dt = ReporteLogica.Instancia.Recepciones(idhabitacion, fechainicio, fechafin);

        //    dt.TableName = "Datos";
        //    using (XLWorkbook wb = new XLWorkbook())
        //    {
        //        wb.Worksheets.Add(dt);
        //        using (MemoryStream stream = new MemoryStream())
        //        {
        //            wb.SaveAs(stream);
        //            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Reporte Recepciones " + DateTime.Now.ToString() + ".xlsx");
        //        }
        //    }
        //}
    }
}