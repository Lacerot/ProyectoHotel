using ClosedXML.Excel;
using ProyectoHotel.Logica;
using ProyectoHotel.Models;
using System;
using System.Numerics;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Text;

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
using iText.IO.Image;

namespace ProyectoHotel.Controllers
{
    public class TiendaController : Controller
    {
        // GET: Ingreso a los productos
        public ActionResult Producto()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        // ingreso a los servicios
        public ActionResult Servicio()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        // ingreso a ofrecer o vender servicio o producto
        public ActionResult Vender()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        //Lista de todos los productos
        [HttpGet]
        public JsonResult ListarProducto()
        {
            List<Producto> oLista = new List<Producto>();
            oLista = ProductoLogica.Instancia.Listar().OrderBy(o => o.Nombre).ToList();
            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        // lista de todos los servicios
        [HttpGet]
        public JsonResult ListarServicio()
        {
            List<Servicio> oLista = new List<Servicio>();
            oLista = ServicioLogica.Instancia.Listar().OrderBy(o => o.Nombre).ToList();
            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        // guardar datos de un producto
        [HttpPost]
        public JsonResult GuardarProducto(Producto objeto)
        {
            bool respuesta = false;
            respuesta = (objeto.IdProducto == 0) ? ProductoLogica.Instancia.Registrar(objeto) : ProductoLogica.Instancia.Modificar(objeto);
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }

        // guardar datos de un servicio
        [HttpPost]
        public JsonResult GuardarServicio(Servicio objeto)
        {
            bool respuesta = false;
            respuesta = (objeto.IdServicio == 0) ? ServicioLogica.Instancia.Registrar(objeto) : ServicioLogica.Instancia.Modificar(objeto);
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }

        // eliminar producto seleccionado
        [HttpPost]
        public JsonResult EliminarProducto(int id)
        {
            bool respuesta = false;
            respuesta = ProductoLogica.Instancia.Eliminar(id);
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }

        // eliminar servicio seleccionado
        [HttpPost]
        public JsonResult EliminarServicio(int id)
        {
            bool respuesta = false;
            respuesta = ServicioLogica.Instancia.Eliminar(id);
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }

        // Se registra en los detalles del cliente el costo del producto o servicio
        [HttpPost]
        public JsonResult RegistrarVenta(Venta objeto)
        {
            bool respuesta = false;

            if (objeto.Tipo == 1) // Producto
            {
                respuesta = VentaLogica.Instancia.RegistrarProducto(objeto);
            }
            else if (objeto.Tipo == 0) // Servicio
            {
                respuesta = VentaLogica.Instancia.RegistrarServicio(objeto);
            }
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }


        // listado de productos vendidos
        [HttpGet]
        public JsonResult verVentas(int IdRecepcion) // Cambiado el nombre y el parámetro
        {
            List<Venta> oLista = new List<Venta>(); // Cambiado el tipo de la lista
            oLista = VentaLogica.Instancia.ListarVenta(IdRecepcion); // Llama a PenalidadLogica para obtener las penalidades
            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        // listado de servicios ofrecidos
        [HttpGet]
        public JsonResult verServicios(int IdRecepcion) // Cambiado el nombre y el parámetro
        {
            List<Venta> oLista = new List<Venta>(); // Cambiado el tipo de la lista
            oLista = VentaLogica.Instancia.ListarServicio(IdRecepcion); // Llama a PenalidadLogica para obtener las penalidades
            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        // reporte de los productos vendidos en pdf
        [HttpPost]
        public FileResult ReporteVentasPdf(List<Venta> ocupaciones)
        {
            string fileName = $"Reporte_Ventas_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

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
                document.Add(new Paragraph("REPORTE DE PRODUCTOS VENDIDOS")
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
                float[] widths = { 20, 25, 25, 25, 25, 25, 25, 25, 25 };
                Table table = new Table(UnitValue.CreatePercentArray(widths)).UseAllAvailableWidth();

                // Encabezados
                string[] headers = { "Documento", "Habitacion", "Producto", "Cantidad", "Total", "F. Creacion", "Usuario", "Estado", "Precio" };
                foreach (var h in headers)
                {
                    table.AddHeaderCell(
                        new Cell().Add(new Paragraph(h).SetFont(fontBold).SetFontSize(9))
                                  .SetBackgroundColor(iText.Kernel.Colors.ColorConstants.LIGHT_GRAY)
                                  .SetTextAlignment(TextAlignment.CENTER)
                    );
                }

                decimal totalPrecio = 0;

                // Filas
                byte size = 7;
                if (ocupaciones != null)
                {
                    foreach (var o in ocupaciones)
                    {
                        table.AddCell(new Cell().Add(new Paragraph(o.oRecepcion.oCliente.Documento ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.oRecepcion.oHabitacion.Numero ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.oDetalleVent.oProducto.Nombre ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        
                        table.AddCell(new Cell().Add(new Paragraph(o.oDetalleVent.Cantidad.ToString()).SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.Total.ToString()).SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.oDetalleVent.FechaCreacionTexto ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.oRecepcion.oUsuario.User ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.Estado ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.oDetalleVent.oProducto.Precio.ToString()).SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));

                        totalPrecio += o.oDetalleVent.oProducto.Precio;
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

        // reporte de los servicios ofrecidos en pdf
        [HttpPost]
        public FileResult ReporteServiciosPdf(List<Venta> servicios)
        {
            string fileName = $"Reporte_Ventas_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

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
                document.Add(new Paragraph("REPORTE DE SERVICIOS OFRECIDOS")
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
                float[] widths = { 20, 25, 25, 25, 25, 25, 25, 25 };
                Table table = new Table(UnitValue.CreatePercentArray(widths)).UseAllAvailableWidth();

                // Encabezados
                string[] headers = { "Documento", "Nombre y Apellido", "Habitacion", "Servicio", "F. Creacion", "Usuario", "Estado", "Precio" };
                foreach (var h in headers)
                {
                    table.AddHeaderCell(
                        new Cell().Add(new Paragraph(h).SetFont(fontBold).SetFontSize(9))
                                  .SetBackgroundColor(iText.Kernel.Colors.ColorConstants.LIGHT_GRAY)
                                  .SetTextAlignment(TextAlignment.CENTER)
                    );
                }

                decimal totalPrecio = 0;

                // Filas
                byte size = 7;
                if (servicios != null)
                {
                    foreach (var o in servicios)
                    {
                        table.AddCell(new Cell().Add(new Paragraph(o.oRecepcion.oCliente.Documento ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.oRecepcion.oCliente.Nombre +" "+ o.oRecepcion.oCliente.Apellido ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));

                        table.AddCell(new Cell().Add(new Paragraph(o.oRecepcion.oHabitacion.Numero ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.oDetalleVent.oServicio.Nombre ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));


                        //table.AddCell(new Cell().Add(new Paragraph(o.oDetalleVent.Cantidad.ToString()).SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        //table.AddCell(new Cell().Add(new Paragraph(o.Total.ToString()).SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.oDetalleVent.FechaCreacionTexto ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.oRecepcion.oUsuario.User ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.Estado ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.oDetalleVent.oServicio.Precio.ToString()).SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));

                        totalPrecio += o.oDetalleVent.oServicio.Precio;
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

        // reporte de las penalidades en pdf
        [HttpPost]
        public FileResult ReportePenalidadPdf(List<Penalidad> penalidades)
        {
            string fileName = $"Reporte_Penalidades_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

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
                document.Add(new Paragraph("REPORTE DE PENALIDADES")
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
                string[] headers = { "Documento", "Nombre y Apellido", "Habitacion" , "Observacion", "F. Creacion", "Usuario", "Costo" };
                foreach (var h in headers)
                {
                    table.AddHeaderCell(
                        new Cell().Add(new Paragraph(h).SetFont(fontBold).SetFontSize(9))
                                  .SetBackgroundColor(iText.Kernel.Colors.ColorConstants.LIGHT_GRAY)
                                  .SetTextAlignment(TextAlignment.CENTER)
                    );
                }

                decimal totalPrecio = 0;

                // Filas
                byte size = 7;
                if (penalidades != null)
                {
                    foreach (var o in penalidades)
                    {
                        table.AddCell(new Cell().Add(new Paragraph(o.oRecepcion.oCliente.Documento ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.oRecepcion.oCliente.Nombre +" "+ o.oRecepcion.oCliente.Apellido ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));

                        table.AddCell(new Cell().Add(new Paragraph(o.oRecepcion.oHabitacion.Numero ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.Observacion ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));

                        table.AddCell(new Cell().Add(new Paragraph(o.FechaCreacionTexto.ToString()).SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        //table.AddCell(new Cell().Add(new Paragraph(o.Total.ToString()).SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        //table.AddCell(new Cell().Add(new Paragraph(o.oDetalleVent.FechaCreacionTexto ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.oRecepcion.oUsuario.User ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        //table.AddCell(new Cell().Add(new Paragraph(o.Estado ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.Costo.ToString("F2")).SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));

                        totalPrecio += o.Costo;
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

        // reporte de los productos registrados
        [HttpPost]
        public FileResult ReporteProductoPdf(List<Producto> producto)
        {
            string fileName = $"Reporte_Productos_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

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
                document.Add(new Paragraph("REPORTE DE PRODUCTOS")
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
                float[] widths = { 20, 25, 25, 25, 25, 25 };
                Table table = new Table(UnitValue.CreatePercentArray(widths)).UseAllAvailableWidth();

                // Encabezados
                string[] headers = { "Nombre", "Detalle", "Precio", "Cantidad", "Estado", "F. Creacion" };
                foreach (var h in headers)
                {
                    table.AddHeaderCell(
                        new Cell().Add(new Paragraph(h).SetFont(fontBold).SetFontSize(9))
                                  .SetBackgroundColor(iText.Kernel.Colors.ColorConstants.LIGHT_GRAY)
                                  .SetTextAlignment(TextAlignment.CENTER)
                    );
                }

                // Filas
                byte size = 9;
                if (producto != null)
                {
                    foreach (var o in producto)
                    {
                        table.AddCell(new Cell().Add(new Paragraph(o.Nombre ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.Detalle ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.Precio.ToString("F2")).SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));

                        table.AddCell(new Cell().Add(new Paragraph(o.Cantidad.ToString()).SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));

                        string textoestado = "";
                        if(o.Estado) {  textoestado = "Activo"; }
                        else {   textoestado = "No Activo"; }

                        table.AddCell(new Cell().Add(new Paragraph(textoestado ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.FechaCreacionTexto ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));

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

        // reporte de los servicios registrados en pdf
        [HttpPost]
        public FileResult ReporteServicioPdf(List<Producto> producto)
        {
            string fileName = $"Reporte_Servicios_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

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
                document.Add(new Paragraph("REPORTE DE SERVICIOS")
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
                float[] widths = { 20, 35, 25, 25, 25 };
                Table table = new Table(UnitValue.CreatePercentArray(widths)).UseAllAvailableWidth();

                // Encabezados
                string[] headers = { "Nombre", "Detalle", "Precio", "Estado", "F. Creacion" };
                foreach (var h in headers)
                {
                    table.AddHeaderCell(
                        new Cell().Add(new Paragraph(h).SetFont(fontBold).SetFontSize(9))
                                  .SetBackgroundColor(iText.Kernel.Colors.ColorConstants.LIGHT_GRAY)
                                  .SetTextAlignment(TextAlignment.CENTER)
                    );
                }

                // Filas
                byte size = 9;
                if (producto != null)
                {
                    foreach (var o in producto)
                    {
                        table.AddCell(new Cell().Add(new Paragraph(o.Nombre ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.Detalle ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.Precio.ToString("F2")).SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));

                        string textoestado = "";
                        if (o.Estado) { textoestado = "Activo"; }
                        else { textoestado = "No Activo"; }

                        table.AddCell(new Cell().Add(new Paragraph(textoestado ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.FechaCreacionTexto ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));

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