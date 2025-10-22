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
    public class GestionController : Controller
    {
        // GET: pantalla de recepcion
        public ActionResult Recepcion()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        // pantalla de lista de habitaciones ocupadas
        public ActionResult ListaOcupacion()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }


        // GET: registro de un cliente en una habitacion
        public ActionResult RecepcionRegistro(int idhabitacion)
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            Habitacion objeto = HabitacionLogica.Instancia.Listar().Where(h => h.IdHabitacion == idhabitacion).FirstOrDefault();

            return View(objeto);
        }



        // detalles sobre la habitacion ocupada
        public ActionResult DetalleRecepcion(int idhabitacion)
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            Recepcion oRecepcion = RecepcionLogica.Instancia.Listar().Where(h => h.oHabitacion.IdHabitacion == idhabitacion && h.Estado == true).FirstOrDefault();

            if (oRecepcion != null)
            {
                // productos vendidos
                List<Venta> oVenta = (from vn in VentaLogica.Instancia.Listar()
                                      where vn.oRecepcion.IdRecepcion == oRecepcion.IdRecepcion
                                      select new Venta()
                                      {
                                          IdVenta = vn.IdVenta,
                                          oRecepcion = new Recepcion() { IdRecepcion = vn.oRecepcion.IdRecepcion },
                                          Total = vn.Total,
                                          Estado = vn.Estado,
                                          oDetalleVenta = DetalleVentaLogica.Instancia.Listar().Where(dv => dv.IdVenta == vn.IdVenta).ToList()
                                      }).ToList();

                oRecepcion.oVenta = oVenta;

                // Aquí llenamos los servicios
                // Servicios
                List<Servicio> oServicio = VentaLogica.Instancia.ListarServicio(oRecepcion.IdRecepcion)
                    .Select(v => new Servicio() // mapear desde Venta a Servicio
                    {
                        IdServicio = v.oDetalleVent.oServicio.IdServicio,
                        oRecepcion = oRecepcion,
                        Nombre = v.oDetalleVent.oServicio.Nombre,
                        Detalle = v.oDetalleVent.oServicio.Detalle,
                        Precio = v.oDetalleVent.oServicio.Precio,
                        //Cantidad = 1, // si quiero puedo traer cantidad si la tengo en detalle
                        EstadoTexto = v.Estado,
                        //FechaCreacion = DateTime.Now // o traer la fecha real si lo tengo
                    }).ToList();

                oRecepcion.oServicio = oServicio;

                // Penalidades
                List<Penalidad> oPenalidad = RecepcionLogica.Instancia.ListarPenalidad()
                    .Where(p => p.IdRecepcion == oRecepcion.IdRecepcion)
                    .ToList();

                oRecepcion.oPenalidad = oPenalidad;

            }

            return View(oRecepcion);
        }

        // pantalla de habitaciones que pueden realizar check-out
        public ActionResult Salida()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        // confirmar check-out de la habitacion seleccionada
        public ActionResult SalidaRegistro(int idhabitacion)
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            Recepcion oRecepcion = RecepcionLogica.Instancia.Listar().Where(h => h.oHabitacion.IdHabitacion == idhabitacion && h.Estado == true).FirstOrDefault();

            if (oRecepcion != null) {

                List<Venta> oVenta = (from vn in VentaLogica.Instancia.Listar()
                                      where vn.oRecepcion.IdRecepcion == oRecepcion.IdRecepcion
                                      select new Venta()
                                      {
                                          IdVenta = vn.IdVenta,
                                          oRecepcion = new Recepcion() { IdRecepcion = vn.oRecepcion.IdRecepcion },
                                          Total = vn.Total,
                                          Estado = vn.Estado,
                                          oDetalleVenta = DetalleVentaLogica.Instancia.Listar().Where(dv => dv.IdVenta == vn.IdVenta).ToList()
                                      }).ToList();

                oRecepcion.oVenta = oVenta;
            }

            return View(oRecepcion);
        }

    
        // lista de ventas registradas en la habitacion seleccionada
        public ActionResult Venta(int idhabitacion)
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            Recepcion objeto = RecepcionLogica.Instancia.Listar().Where(h => h.oHabitacion.IdHabitacion == idhabitacion && h.Estado == true).FirstOrDefault();

            return View(objeto);
        }

        // lista de habitaciones 
        [HttpGet]
        public JsonResult ListarHabitacion(int idpiso)
        {
            List<Habitacion> oLista = new List<Habitacion>();
            oLista = HabitacionLogica.Instancia.Listar().Where(x => x.oPiso.IdPiso == (idpiso == 0 ? x.oPiso.IdPiso : idpiso) ).OrderBy(o => o.Numero).ToList();
            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        // lista de habitaciones bajo filtro
        [HttpGet]
        public JsonResult ListarHabitacionFiltro(int idpiso)
        {
            List<Habitacion> oLista = new List<Habitacion>();
            oLista = HabitacionLogica.Instancia.ListarHab().Where(x => x.oPiso.IdPiso == (idpiso == 0 ? x.oPiso.IdPiso : idpiso)).OrderBy(o => o.Numero).ToList();
            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        // prueba de disponibilidad
        [HttpGet]    // otra prueba
        public JsonResult ListarDisponibilidad2(int IdHabitacion)
        {
            List<Recepcion> oLista = new List<Recepcion>();
            oLista = RecepcionLogica.Instancia.ListarDisponibilidad2(IdHabitacion);
            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]       // es un listar opcional para pruebas
        public JsonResult ListarHabitacion2() // ¡Importante: SIN parámetros aquí!
        {
            List<Habitacion> oLista = new List<Habitacion>();
            // Llama a la lógica para obtener TODAS las habitaciones
            oLista = HabitacionLogica.Instancia.Listar();
            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        // ver lista de las recepciones registradas
        [HttpGet]
        public JsonResult verOcupacion(Recepcion ocupacion)
        {
            List<Recepcion> oLista = new List<Recepcion>();
            oLista = RecepcionLogica.Instancia.Listar();
            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        // para visualizar la cantidad de habitaciones en la que estuvo el cliente/ huesped
        [HttpGet]
        public JsonResult verHistorialPersona(int idPersona)
        {
            List<Ocupacion> oLista = new List<Ocupacion>();
            oLista = RecepcionLogica.Instancia.ListarHistorial(idPersona);
            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        // para seleccionar una de las personas que estuvieron en la habitacion
        [HttpGet]
        public JsonResult VerPersonasPorRecepcion(int idRecepcion)
        {
            var lista = FacturaLogica.Instancia.ListarPersonasPorRecepcion(idRecepcion);
            return Json(new { data = lista }, JsonRequestBehavior.AllowGet);
        }


        // modificar datos de una recepcion registrada
        [HttpPost]
        public JsonResult ModificarOcupacion(Recepcion objeto)
        {

            bool respuesta = false;
            string mensaje = "";

            if (objeto.Estado)
            {


                // Llamamos a la instancia para verificar la disponibilidad
                List<Recepcion> recepcionesEncontradas = ReservaLogica.Instancia.verificarDisponibilidadHabitacion(objeto);

                // Si se encuentra alguna reservación para las fechas seleccionadas, hay un conflicto.
                if (recepcionesEncontradas.Count > 0)
                {
                    respuesta = false;
                    mensaje = "Error: La habitación ya está ocupada para el rango de fechas seleccionado.";
                }
                else
                {
                    // Si la lista está vacía, no hay conflicto. Procedemos a modificar la ocupación.
                    respuesta = RecepcionLogica.Instancia.ModificarOcupacion(objeto);

                    if (!respuesta)
                    {
                        mensaje = "Error al modificar la ocupación en la base de datos.";
                    }
                    else
                    {
                        mensaje = "Ocupación modificada con éxito.";
                    }
                }
            }
            else // Si el estado es falso, la habitación se está desocupando, por lo que no hay necesidad de verificar la disponibilidad.
            {
                // Modificamos directamente la ocupación sin necesidad de consultar la disponibilidad.
                respuesta = RecepcionLogica.Instancia.ModificarOcupacion(objeto);
                if (!respuesta)
                {
                    mensaje = "Error al modificar la ocupación en la base de datos.";
                }
                else
                {
                    mensaje = "Ocupación modificada con éxito.";
                }
            }

            return Json(new { resultado = respuesta, mensaje = mensaje }, JsonRequestBehavior.AllowGet);
        }

        // Lista de penalidades registradas
        [HttpGet]
        public JsonResult verPenalidad() // Cambiado el nombre y el parámetro
        {
            List<Penalidad> oLista = new List<Penalidad>(); // Cambiado el tipo de la lista
            oLista = RecepcionLogica.Instancia.ListarPenalidad(); // Llama a PenalidadLogica para obtener las penalidades
            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        // Lista de ocupantes registrados
        [HttpGet]
        public JsonResult verOcupantes(int idRecepcion) // Cambiado el nombre y el parámetro
        {
            List<Persona> oLista = new List<Persona>(); // Cambiado el tipo de la lista
            oLista = RecepcionLogica.Instancia.ListarOcupantes( idRecepcion); // Llama a PenalidadLogica para obtener las personas
            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        // Guardar datos de una nueva penalidad
        [HttpPost] 
        public JsonResult GuardarPenalidad(Penalidad objeto) // Recibe un objeto Penalidad
        {
            bool respuesta = false;
            string mensaje = "";
            // Obtener el IdUsuario desde la sesión
            // Asume que "Usuario" en la sesión es un objeto Persona con una propiedad IdPersona
            ProyectoHotel.Models.Usuario oUsuarioEnSesion = Session["Usuario"] as ProyectoHotel.Models.Usuario;

            if (oUsuarioEnSesion == null)
            {
                mensaje = "Usuario no autenticado. Inicie sesión nuevamente.";
                return Json(new { resultado = false, mensaje = mensaje }, JsonRequestBehavior.AllowGet);
            }

            objeto.IdUsuario = oUsuarioEnSesion.IdUsuario; // Asigna el IdUsuario del usuario logueado

            // Validaciones en el servidor (importante por seguridad)
            if (objeto.Costo < 0)
            {
                mensaje = "El costo de penalidad no puede ser negativo.";
            }
            else if (string.IsNullOrWhiteSpace(objeto.Observacion))
            {
                mensaje = "La observación no puede estar vacía.";
            }
            else
            {
                // Llama a la lógica de negocio para registrar la penalidad
                respuesta = RecepcionLogica.Instancia.RegistrarPenalidad(objeto);
                if (!respuesta)
                {
                    mensaje = "Error al registrar la penalidad en la base de datos.";
                }
            }

            return Json(new { resultado = respuesta, mensaje = mensaje }, JsonRequestBehavior.AllowGet);
        }

        // Modificar datos de los pagos en la habitacion
        [HttpPost] // Usa POST para modificar datos de los pagos y fecha de salida
        public JsonResult ModificarPagos(Recepcion objeto) // Recibe un objeto Recepcion
        {
            bool resultado = false;
            string mensaje = "";

            // Validaciones en el servidor
            if (objeto.IdRecepcion == 0)
            {
                mensaje = "ID de Recepción no válido para la actualización de pagos.";
            }
            else if (objeto.PrecioInicial < 0 || objeto.Adelanto < 0 || objeto.PrecioRestante < 0)
            {
                mensaje = "Los montos de pago no pueden ser negativos.";
            }
            else
            {
                // Llama a la instancia para verificar la disponibilidad usando el objeto Recepcion
                List<Recepcion> recepcionesEncontradas = ReservaLogica.Instancia.verificarDisponibilidadHabitacion(objeto);

                // Verificamos si la lista tiene elementos.
                if (recepcionesEncontradas.Count > 0)
                {
                    // Si la lista no está vacía, se encontró un conflicto. Esto es "malo".
                    resultado = false;
                    mensaje = "Error: La habitación ya está ocupada para el rango de fechas seleccionado.";
                }
                else
                {
                    // Si la lista está vacía, la habitación está disponible. Esto es "bueno".
                    // Procedemos con la modificación de pagos.
                    resultado = RecepcionLogica.Instancia.ModificarPagos(objeto);
                    if (!resultado)
                    {
                        mensaje = "Error al actualizar los datos de pago en la base de datos.";
                    }
                }
            }

            return Json(new { resultado = resultado, mensaje = mensaje }, JsonRequestBehavior.AllowGet);
        }


        // Cambiar el estado de la habitacion
        [HttpGet]
        public JsonResult ActualizarEstadoHabitacion(int idhabitacion,int idestadohabitacion)
        {

            bool respuesta = false;
            respuesta = HabitacionLogica.Instancia.ActualizarEstado(idhabitacion, idestadohabitacion);
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }

        // Guardar datos de la persona 
        [HttpPost]
        public JsonResult GuardarPersona(Recepcion objeto)
        {
            bool respuesta = false;
            respuesta = RecepcionLogica.Instancia.Registrar(objeto);
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }

        // Registrar datos sobre la recepcion
        [HttpPost]
        public JsonResult RegistrarRecepcion(Recepcion objeto)
        {
            bool respuesta = false;
            objeto.Observacion = objeto.Observacion == null ? "" : objeto.Observacion;
            respuesta = RecepcionLogica.Instancia.Registrar(objeto);
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }

        
        //[HttpPost]
        //public JsonResult RegistrarVariasPersonas(List<Persona> personas)
        //{
        //    bool resultado = true;

        //    foreach (var p in personas)
        //    {
        //        bool exito = PersonaLogica.Instancia.RegistrarSiNoExiste(p);
        //        if (!exito) resultado = false;
        //    }

        //    return Json(new { resultado = resultado }, JsonRequestBehavior.AllowGet);
        //}



        // Funcion de cambiar el estado de la recepcion
        [HttpPost]
        public JsonResult CerrarRecepcion(Recepcion objeto)
        {
            bool respuesta = false;
            respuesta = RecepcionLogica.Instancia.Cerrar(objeto);
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }

        // Eliminar datos de la recepcion seleccionada
        [HttpPost]
        public JsonResult EliminarOcupacion(int id)
        {
            bool respuesta = false;
            respuesta = RecepcionLogica.Instancia.eliminarOcupacion(id);
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }

        // Eliminar datos de la Penalidad registrada
        [HttpPost]
        public JsonResult EliminarPenalidad(int id)
        {
            bool respuesta = false;
            respuesta = RecepcionLogica.Instancia.eliminarPenalidad(id);
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }

        // eliminar datos del servicio que se dio
        [HttpPost]
        public JsonResult EliminarServicio(int id)
        {
            bool respuesta = false;
            respuesta = RecepcionLogica.Instancia.eliminarServicio(id);
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }

        // eliminar datos del producto que se vendio
        [HttpPost]
        public JsonResult EliminarProducto(int id)
        {
            bool respuesta = false;
            respuesta = RecepcionLogica.Instancia.eliminarProducto(id);
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }

        // elimina al ocupante de una habitacion
        [HttpPost]
        public JsonResult EliminarOcupante(int id)
        {
            bool respuesta = false;
            respuesta = RecepcionLogica.Instancia.eliminarOcupante(id);
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }

        // Realizar reporte sobre las Recepciones registradas
        [HttpPost]
        public FileResult ReporteOcupacionesPdf(List<Recepcion> ocupaciones)
        {
            string fileName = $"Reporte_Recepcion_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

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
                document.Add(new Paragraph("REPORTE DE RECEPCIONES")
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
                string[] headers = { "Fecha Ingreso", "Fecha Salida", "Hora Ingreso", "Nombre y Apellido", "Documento", "Nacionalidad", "Estado Civil", "Habitacion", "Precio" };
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
                        table.AddCell(new Cell().Add(new Paragraph(o.FechaEntradaTexto ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.FechaSalidaTexto ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.HoraEntradaTexto ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.oCliente.Nombre +" "+ o.oCliente.Apellido ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));

                        
                        table.AddCell(new Cell().Add(new Paragraph(o.oCliente.Documento ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.oCliente.Nacionalidad ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.oCliente.EstadoCivil ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.oHabitacion.Numero ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));

                        table.AddCell(new Cell().Add(new Paragraph(o.oHabitacion.Precio.ToString()).SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));

                        totalPrecio += o.oHabitacion.Precio;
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

        // Recibir notificaciones sobre estadias que debe hacer check-out
        [HttpGet]
        public JsonResult verNotificacion()
        {
            List<Recepcion> oLista = new List<Recepcion>();
            oLista = RecepcionLogica.Instancia.ListarNotificacionRecepcion();
            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);


        }

        // Actualizar hora general de check-out
        [HttpPost]
        public JsonResult ActualizarHora(string horaSalida)
        {
            try
            {
                // Aquí guardas la hora en tu tabla HORARIO (solo un registro general)
                RecepcionLogica.Instancia.ActualizarHoraLimite(horaSalida);
                return Json(new { success = true });
            }
            catch
            {
                return Json(new { success = false });
            }
        }

        // obtiene la hora registrada del chech-out general
        [HttpGet]
        public JsonResult ObtenerHora()
        {
            try
            {
                // Solo hay un registro, id = 1
                string horaSalida = RecepcionLogica.Instancia.ObtenerHoraLimite();
                // ObtenerHoraLimite debería devolver un string con el formato "HH:mm"

                return Json(new { success = true, hora = horaSalida }, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                return Json(new { success = false, hora = "" }, JsonRequestBehavior.AllowGet);
            }
        }


    }
}