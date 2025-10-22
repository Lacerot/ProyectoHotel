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
    public class InicioController : Controller
    {
        // GET: pantalla de Inicio
        public ActionResult Index()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        // GET: pantalla de usuarios
        public ActionResult Usuario()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        // GET: pantalla de los clientes
        public ActionResult Cliente()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        // lista de los tipos de persona
        [HttpGet]
        public JsonResult ListarTipoPersona()
        {
            List<TipoPersona> oLista = new List<TipoPersona>();
            oLista = PersonaLogica.Instancia.ListarTipoPersona();
            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        // lista de las personas
        [HttpGet]
        public JsonResult ListarPersona()
        {
            List<Persona> oLista = new List<Persona>();

            oLista = PersonaLogica.Instancia.Listar();

            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        // lista de los usuarios
        [HttpGet]
        public JsonResult ListarUsuario()
        {
            List<Usuario> oLista = new List<Usuario>();

            oLista = UsuarioLogica.Instancia.Listar();

            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }


        // guardar o modificar datos de una persona 
        [HttpPost]
        public JsonResult GuardarPersona(Persona objeto)
        {
            bool exito = false;
            string mensaje = "";

            objeto.Clave = objeto.Clave ?? "";
            objeto.TipoDocumento = objeto.TipoDocumento ?? "";

            if (objeto.IdPersona == 0) // Nuevo registro
            {
                exito = PersonaLogica.Instancia.Registrar(objeto, out mensaje);
            }
            else // Modificación
            {
                exito = PersonaLogica.Instancia.Modificar(objeto);
            }

            return Json(new { resultado = exito, mensaje = mensaje }, JsonRequestBehavior.AllowGet);
        }


        // eliminar los datos de una persona
        [HttpPost]
        public JsonResult EliminarPersona(int id)
        {
            bool respuesta = false;
            respuesta = PersonaLogica.Instancia.Eliminar(id);
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }

        // funcion para cerrar la sesion
        public ActionResult CerrarSesion()
        {
            Session["Usuario"] = null;
            return RedirectToAction("Index", "Login");
        }

        // validar informacion del usuario
        [HttpPost]
        public JsonResult ValidarUsuario(string nombreUsuario)
        {
            Persona existe = PersonaLogica.Instancia.UsuarioExiste(nombreUsuario);
            return Json(new { existe }, JsonRequestBehavior.AllowGet);
        }

        // verificar existencia de datos
        [HttpGet]
        public JsonResult BuscarCliente(string Documento)
        {
            Persona cliente = PersonaLogica.Instancia.BuscarUsuario(Documento);

            if (cliente == null)
            {
                return Json(new { cliente = (object)null }, JsonRequestBehavior.AllowGet);
            }

            // Si la fecha viene como MinValue, la anulamos
            if (cliente.FechaNacimiento == DateTime.MinValue)
            {
                cliente.FechaNacimiento = null;
            }

            return Json(new { cliente }, JsonRequestBehavior.AllowGet);
        }



        // reporte el formato pdf de los datos de los clientes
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
                document.Add(new Paragraph("REPORTE DE CLIENTES" )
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
                float[] widths = { 20, 25, 25, 25, 25, 25, 25 };
                Table table = new Table(UnitValue.CreatePercentArray(widths)).UseAllAvailableWidth();

                // Encabezados
                string[] headers = { "Tipo", "Documento", "Nombre Apellido", "F. Nacimiento", "Estado Civil", "Nacionalidad", "Extension" };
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
                        table.AddCell(new Cell().Add(new Paragraph(o.TipoDocumento.ToString()).SetFont(font).SetFontSize(8).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.Documento ?? "").SetFont(font).SetFontSize(8).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.Nombre + " " + o.Apellido ?? "").SetFont(font).SetFontSize(8).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.FechaNacimientoTexto ?? "").SetFont(font).SetFontSize(8).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.EstadoCivil ?? "").SetFont(font).SetFontSize(8).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.Nacionalidad ?? "").SetFont(font).SetFontSize(8).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.Extension ?? "").SetFont(font).SetFontSize(8).SetTextAlignment(TextAlignment.CENTER)));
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

                // Guardar en servidor (opcional, igual que en facturas)
                //try
                //{
                //    string folderPath = HostingEnvironment.MapPath("~/Reportes/");
                //    if (!Directory.Exists(folderPath))
                //        Directory.CreateDirectory(folderPath);

                //    string filePath = Path.Combine(folderPath, fileName);
                //    System.IO.File.WriteAllBytes(filePath, bytes);
                //    System.Diagnostics.Debug.WriteLine($"Reporte guardado en servidor: {filePath}");
                //}
                //catch (Exception ex)
                //{
                //    System.Diagnostics.Debug.WriteLine($"Error guardando reporte: {ex.Message}");
                //}

                // Descargar PDF
                return File(bytes, "application/pdf", fileName);
            }
        }


    }
}