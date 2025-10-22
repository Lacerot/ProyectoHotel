using ProyectoHotel.Logica;
using ProyectoHotel.Models;
using System;
using System.Collections.Generic;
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
using iText.Layout.Borders;

using System.Web.Hosting;
using Newtonsoft.Json;
using System.IO;
using iText.IO.Image;

namespace ProyectoHotel.Controllers
{
    public class UsuarioController : Controller
    {
        // GET: Inicio
        public ActionResult Index()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        // GET: Usuario
        public ActionResult Usuario()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        // GET: Cliente
        public ActionResult Cliente()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        // obtener la lista de tipo de usuarios
        [HttpGet]
        public JsonResult ListarTipoPersona()
        {
            List<TipoPersona> oLista = new List<TipoPersona>();
            oLista = PersonaLogica.Instancia.ListarTipoPersona();
            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        // lista de todas las personas que hay
        [HttpGet]
        public JsonResult ListarPersona()
        {
            List<Persona> oLista = new List<Persona>();

            oLista = PersonaLogica.Instancia.Listar();

            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        // lista de todos los usuarios que hay
        [HttpGet]
        public JsonResult ListarUsuario()
        {
            List<Usuario> oLista = new List<Usuario>();

            oLista = UsuarioLogica.Instancia.Listar();

            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        // Para guardar nuevo usuario o para guardar cambios
        [HttpPost]
        public JsonResult GuardarUsuario(Usuario objeto)
        {
            bool respuesta = false;
            objeto.Clave = objeto.Clave == null ? "" : objeto.Clave;
            respuesta = (objeto.IdUsuario == 0) ? UsuarioLogica.Instancia.Registrar(objeto) : UsuarioLogica.Instancia.Modificar(objeto);
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }

        // Para eliminar el usuario
        [HttpPost]
        public JsonResult EliminarUsuario(int id)
        {
            bool respuesta = false;
            respuesta = UsuarioLogica.Instancia.Eliminar(id);
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }

        // para el boton de Cerrar sesion
        public ActionResult CerrarSesion()
        {
            Session["Usuario"] = null;
            return RedirectToAction("Index", "Login");
        }

        // para validar credenciales del usuario
        [HttpPost]
        public JsonResult ValidarUsuario(string nombreUsuario, string documentoUsuario)
        {
            Usuario existe = UsuarioLogica.Instancia.UsuarioExiste(nombreUsuario, documentoUsuario);
            return Json(new { existe }, JsonRequestBehavior.AllowGet);
        }

        // para buscar al Usuario que coincida para la validacion
        [HttpGet]
        public JsonResult BuscarCliente(string Documento)
        {
            Persona cliente = PersonaLogica.Instancia.BuscarUsuario(Documento);
            Console.WriteLine("Este es un mensaje en consola  " + cliente.Nacionalidad );
            return Json(new { cliente }, JsonRequestBehavior.AllowGet);
        }

        // Para cambiar la clave del usuario
        [HttpPost]
        public JsonResult CambiarClave(int IdUsuario, string NuevaClave)
        {
            bool clave = UsuarioLogica.Instancia.ClaveCambiada(IdUsuario, NuevaClave);
            return Json(new { clave }, JsonRequestBehavior.AllowGet);
        }

        // Para exportar los reportes en pdf
        [HttpPost]
        public FileResult ReporteClientesPdf(List<Persona> personas)
        {
            string fileName = $"Reporte_Clientes_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

            using (MemoryStream ms = new MemoryStream())
            {
                PdfWriter writer = new PdfWriter(ms);
                PdfDocument pdf = new PdfDocument(writer);
                Document document = new Document(pdf, iText.Kernel.Geom.PageSize.A4.Rotate());


                // Fuentes
                PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
                PdfFont fontBold = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);

                // --- Imagen en la parte superior izquierda ---
                string imagePath = HostingEnvironment.MapPath("~/Imagenes/lasvinas.jpg");
                ImageData imageData = ImageDataFactory.Create(imagePath);
                Image logo = new Image(imageData);
                logo.ScaleToFit(80, 80);
                logo.SetFixedPosition(1, 20, pdf.GetDefaultPageSize().GetHeight() - 90);
                document.Add(logo);

                // --- Título ---
                document.Add(new Paragraph("REPORTE DE CLIENTES")
                    .SetFont(fontBold)
                    .SetFontSize(14)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginBottom(15));

                // nombre del usuario
                string nombreCompleto = Session["NombreCompleto"]?.ToString() ?? "Usuario Desconocido";
                document.Add(new Paragraph($"\nGenerado Por: {nombreCompleto}")
                    .SetFont(font)
                    .SetFontSize(8)
                    .SetTextAlignment(TextAlignment.RIGHT));

                // --- Tabla ---
                float[] widths = { 20, 25, 25, 25 };
                Table table = new Table(UnitValue.CreatePercentArray(widths)).UseAllAvailableWidth();

                // Encabezados
                string[] headers = { "ID Persona", "TipoDocumento", "Documento", "Nombre" };
                foreach (var h in headers)
                {
                    table.AddHeaderCell(
                        new Cell().Add(new Paragraph(h).SetFont(fontBold).SetFontSize(9))
                                  .SetBackgroundColor(iText.Kernel.Colors.ColorConstants.LIGHT_GRAY)
                                  .SetTextAlignment(TextAlignment.CENTER)
                    );
                }

                // Filas
                if (personas != null)
                {
                    foreach (var o in personas)
                    {
                        table.AddCell(new Cell().Add(new Paragraph(o.IdPersona.ToString()).SetFont(font).SetFontSize(9).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.TipoDocumento ?? "").SetFont(font).SetFontSize(9).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.Documento ?? "").SetFont(font).SetFontSize(9).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.Nombre ?? "").SetFont(font).SetFontSize(9).SetTextAlignment(TextAlignment.CENTER)));
                    }
                }

                document.Add(table);

                // --- Pie de página con fecha ---
                document.Add(new Paragraph($"\nGenerado el: {DateTime.Now:dd/MM/yyyy HH:mm}")
                    .SetFont(font)
                    .SetFontSize(8)
                    .SetTextAlignment(TextAlignment.RIGHT));

                document.Close();

                byte[] bytes = ms.ToArray();

                // Descargar PDF
                return File(bytes, "application/pdf", fileName);
            }
        }


    }
}