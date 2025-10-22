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
using System.IO;
using iText.IO.Image;
using System.Web.Hosting;

namespace ProyectoHotel.Controllers
{
    public class ReservaController : Controller
    {
        // GET: Reservacion, ver pantalla de registrar reserva
        public ActionResult Reservacion()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        // ver pantalla de lista de reservas
        public ActionResult ListaReservacion()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }


        // registrar una reserva
        public ActionResult ReservacionRegistro(int idhabitacion, string fechaentrada, string fechasalida)
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            Habitacion objeto = HabitacionLogica.Instancia.ListarRegistroReserva(fechaentrada, fechasalida).Where(h => h.IdHabitacion == idhabitacion).FirstOrDefault();

            return View(objeto);
        }

        // Confirmar la reserva y habilitar en una habitacion
        [HttpPost]
        public ActionResult ReservaConfirmado(Recepcion objeto)
        {
            bool respuesta = false;
            objeto.Observacion = objeto.Observacion == null ? "" : objeto.Observacion;
            respuesta = RecepcionLogica.Instancia.ReservaConfirmado(objeto);
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }

        // lista de habitaciones aun no reservadas
        [HttpPost]
        public JsonResult ListarHabitacion(Reserva objeto)
        {
            if (objeto == null)
                return Json(new { data = new List<Habitacion>(), mensaje = "Objeto nulo" });

            List<Habitacion> oLista = ReservaLogica.Instancia.ListarDisponibilidad(objeto)
                .Where(x => (objeto.IdPiso == 0 || x.oPiso.IdPiso == objeto.IdPiso) &&
                            (objeto.IdCategoria == 0 || x.oCategoria.IdCategoria == objeto.IdCategoria))
                .OrderBy(o => o.Numero)
                .ToList();

            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        // lista de las reservas registradas
        [HttpGet]
        public JsonResult verReservacion()
        {
            List<Reserva> oLista = new List<Reserva>();
            oLista = ReservaLogica.Instancia.Listar();
            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        // Registro de una nueva reservacion
        [HttpPost]   // se esta usando en ReservacionRegistro
        public JsonResult RegistrarReservacion(Recepcion objeto)
        {
            bool respuesta = false;
            objeto.Observacion = objeto.Observacion == null ? "" : objeto.Observacion;
            respuesta = RecepcionLogica.Instancia.RegistrarReserva(objeto);
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }

        // modificar los datos de una reserva
        [HttpPost]
        public JsonResult ModificarReserva(Reserva objeto)
        {
            bool respuesta = false;
            if (HabitacionLogica.Instancia.ExisteYNoBorrada(objeto.IdHabitacion))
            {
                respuesta = ReservaLogica.Instancia.ModificarReserva(objeto);
            }
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }

        // eliminar los datos de una reserva
        [HttpPost]
        public JsonResult EliminarReserva(int id)
        {
            bool respuesta = false;
            respuesta = ReservaLogica.Instancia.eliminarReserva(id);
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }

        // Reporte en pdf de las reservas hechas
        [HttpPost]
        public FileResult ReporteReservasPdf(List<Reserva> reservas)
        {
            string fileName = $"Reporte_Reservas_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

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
                document.Add(new Paragraph("REPORTE DE RESERVAS")
                    .SetFont(fontBold)
                    .SetFontSize(14)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginBottom(15));

                string nombreCompleto = Session["NombreCompleto"]?.ToString() ?? "Usuario Desconocido";

                document.Add(new Paragraph($"\nGenerado Por: {nombreCompleto}")
                    .SetFont(font)
                    .SetFontSize(8)
                    .SetTextAlignment(TextAlignment.RIGHT));

                // --- Tabla ---
                float[] widths = { 20, 25, 25, 25, 25, 25, 25, 25, 25, 25 };
                Table table = new Table(UnitValue.CreatePercentArray(widths)).UseAllAvailableWidth();

                // Encabezados
                string[] headers = { "Documento", "Nombre y Apellido", "Habitacion", "Detalle", "Personas", "Estado", "Fecha Entrada", "Fecha Salida", "Precio", "Adelanto" };
                foreach (var h in headers)
                {
                    table.AddHeaderCell(
                        new Cell().Add(new Paragraph(h).SetFont(fontBold).SetFontSize(8))
                                  .SetBackgroundColor(iText.Kernel.Colors.ColorConstants.LIGHT_GRAY)
                                  .SetTextAlignment(TextAlignment.CENTER)
                    );
                }

                decimal totalPrecio = 0;

                // Filas
                byte size = 7;
                if (reservas != null)
                {
                    foreach (var o in reservas)
                    {
                        table.AddCell(new Cell().Add(new Paragraph(o.oCliente.Documento ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.oCliente.Nombre+" "+ o.oCliente.Apellido ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.oHabitacion.Numero ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.oHabitacion.Detalle ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.Personas.ToString()).SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));

                        string estado = "Finalizado";
                        if (o.EstadoReserva == 1) { estado = "Pendiente"; }
                        //else { estado = "Finalizado"; }

                        table.AddCell(new Cell().Add(new Paragraph(estado ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));

                        table.AddCell(new Cell().Add(new Paragraph(o.FechaEntradaTexto ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.FechaSalidaTexto ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.Precio.ToString()).SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.Adelanto.ToString()).SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));

                        totalPrecio += o.Adelanto;
                    }
                }

                int totalColumnas = headers.Length; // en tu caso = 9
                for (int i = 0; i < totalColumnas - 2; i++)
                {
                    table.AddCell(
                        new Cell()
                            .Add(new Paragraph("")) // sin texto
                            .SetBorder(iText.Layout.Borders.Border.NO_BORDER) // 👈 sin bordes
                    );
                }

                // Penúltima columna: texto "TOTAL"
                table.AddCell(new Cell().Add(new Paragraph("TOTAL")
                    .SetFont(fontBold).SetFontSize(8)
                    .SetTextAlignment(TextAlignment.RIGHT)));

                // Última columna: suma de precios
                table.AddCell(new Cell().Add(new Paragraph(totalPrecio.ToString("0.00"))
                    .SetFont(fontBold).SetFontSize(8)
                    .SetTextAlignment(TextAlignment.CENTER)));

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