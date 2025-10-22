using ClosedXML.Excel;
using ProyectoHotel.Logica;
using ProyectoHotel.Models;
using System;
using System.Globalization;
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
using iText.IO.Image;

namespace ProyectoHotel.Controllers
{
    public class FacturaController : Controller
    {
        //  Pantalla de emitir factura
        public ActionResult Emitir()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        // Pantalla de lista de facturas
        public ActionResult ListaFactura()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }



        // Emitir factura en formato pdf
        [HttpPost]
        public FileResult DescargarFacturaPdf(Factura objeto)
        {
            int cantidad = obtenerCantidad(objeto.oRecepcion.FechaEntradaTexto, objeto.oRecepcion.FechaSalidaTexto);
            decimal precioTotal = objeto.oRecepcion.oHabitacion.Precio * cantidad;
            decimal descuento = 0;



            // Valores clave de la institucion
            int nit = objeto.nit;
            int numeroFactura = objeto.NumeroFactura;

            int casaMatriz = 0;
            int modalidad = 1;
            int tipoEmision = 2;
            int tipoFactura = 1;
            int tipoDocumentoSector = 1;
            int POS = 0;

            string fecha = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            string nitStr = nit.ToString().PadLeft(13, '0');
            string sucursalStr = casaMatriz.ToString().PadLeft(4, '0');
            string modalidadStr = modalidad.ToString();
            string tipoEmisionStr = tipoEmision.ToString();
            string tipoFacturaStr = tipoFactura.ToString();
            string tipoDocSectorStr = tipoDocumentoSector.ToString().PadLeft(2, '0');
            string numeroFacturaStr = numeroFactura.ToString().PadLeft(8, '0');
            string posStr = POS.ToString().PadLeft(4, '0');

            string cadena = nitStr + fecha + sucursalStr + modalidadStr +
                tipoEmisionStr + tipoFacturaStr + tipoDocSectorStr +
                numeroFacturaStr + posStr;

            int digitoVerificador = CalcularModulo11(cadena);
            cadena += digitoVerificador.ToString();

            string cuf = ConvertirHexadecimal(cadena) ?? string.Empty;

            // Divide cuf en 3 partes lo más parecidas posible
            string cuf1 = string.Empty, cuf2 = string.Empty, cuf3 = string.Empty;
            if (!string.IsNullOrEmpty(cuf))
            {
                int partLen = (int)Math.Ceiling(cuf.Length / 3.0);
                cuf1 = cuf.Substring(0, Math.Min(partLen, cuf.Length));
                if (cuf.Length > partLen)
                    cuf2 = cuf.Substring(partLen, Math.Min(partLen, cuf.Length - partLen));
                if (cuf.Length > 2 * partLen)
                    cuf3 = cuf.Substring(2 * partLen, Math.Min(partLen, cuf.Length - 2 * partLen));
            }

            // Nombre del archivo (igual que antes)
            string fileName = $"{objeto.oRecepcion.IdRecepcion}_{objeto.NumeroFactura}.pdf";

            using (MemoryStream ms = new MemoryStream())
            {
                PdfWriter writer = new PdfWriter(ms);
                PdfDocument pdf = new PdfDocument(writer);
                Document document = new Document(pdf);

                // Fuente base
                PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
                PdfFont fontBold = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);

                // --- Encabezado: tabla 2 columnas (empresa a la izquierda, datos de factura a la derecha) ---
                Table headerTable = new Table(UnitValue.CreatePercentArray(new float[] { 60, 40 })).UseAllAvailableWidth();

                // Columna izquierda: datos de la empresa (tal como están en el Word)
                Cell left = new Cell().SetBorder(Border.NO_BORDER);
                left.Add(new Paragraph("LASVIÑAS S.R.L.").SetFont(fontBold).SetFontSize(9));
                left.Add(new Paragraph("CASA MATRIZ").SetFont(font).SetFontSize(9));
                left.Add(new Paragraph("No. Punto de Venta 0").SetFont(font).SetFontSize(9));
                left.Add(new Paragraph("AVENIDA 2 NRO. SN ZONA/BARRIO:").SetFont(font).SetFontSize(9));
                left.Add(new Paragraph("TORRECILLAS").SetFont(font).SetFontSize(9));
                left.Add(new Paragraph("Telefono: 67993931").SetFont(font).SetFontSize(9));
                left.Add(new Paragraph("TARIJA").SetFont(font).SetFontSize(9));
                headerTable.AddCell(left);

                // Columna derecha: FACTURA N y COD. AUTORIZACION -> aquí colocamos el CUF dividido en 3 líneas
                Cell right = new Cell().SetBorder(Border.NO_BORDER).SetTextAlignment(TextAlignment.RIGHT);
                right.Add(new Paragraph().Add(new Text("NIT:\t\t").SetFont(fontBold)).Add(new Text("374790029").SetFont(font)).SetFontSize(9));
                right.Add(new Paragraph().Add(new Text("FACTURA N:\t\t").SetFont(fontBold)).Add(new Text(objeto.NumeroFactura.ToString()).SetFont(font)).SetFontSize(9));
                // Etiqueta COD. AUTORIZACION
                right.Add(new Paragraph("COD. AUTORIZACION:").SetFont(fontBold).SetFontSize(9));
                // Las 3 líneas del CUF (si están presentes)
                if (!string.IsNullOrEmpty(cuf1))
                    right.Add(new Paragraph(cuf1).SetFont(font).SetFontSize(9));
                if (!string.IsNullOrEmpty(cuf2))
                    right.Add(new Paragraph(cuf2).SetFont(font).SetFontSize(9));
                if (!string.IsNullOrEmpty(cuf3))
                    right.Add(new Paragraph(cuf3).SetFont(font).SetFontSize(9));

                headerTable.AddCell(right);

                document.Add(headerTable);

                // --- Imagen centrada arriba ---
                string imagePath = HostingEnvironment.MapPath("~/Imagenes/lasvinas.jpg");
                ImageData imageData = ImageDataFactory.Create(imagePath);
                Image logo = new Image(imageData);
                logo.ScaleToFit(300, 140);

                // Centramos horizontalmente
                logo.SetHorizontalAlignment(iText.Layout.Properties.HorizontalAlignment.CENTER);

                // Agregamos logo antes del título
                document.Add(logo);

                // Línea separadora

                document.Add(new Paragraph("FACTURA").SetFont(fontBold).SetFontSize(24).SetTextAlignment(TextAlignment.CENTER));
                document.Add(new Paragraph("(Con Derecho a Credito Fiscal)").SetFont(font).SetFontSize(10).SetTextAlignment(TextAlignment.CENTER));
                document.Add(new Paragraph("\n"));

                // --- Datos de factura / cliente ---
                Table clientTable = new Table(UnitValue.CreatePercentArray(new float[] { 50, 50 })).UseAllAvailableWidth();
                Cell c1 = new Cell().SetBorder(Border.NO_BORDER);
                c1.Add(new Paragraph().Add(new Text("Fecha:\t").SetFont(fontBold)).Add(new Text(DateTime.Now.ToString("dd/MM/yyyy HH:mm")).SetFont(font)).SetFontSize(10));
                c1.Add(new Paragraph().Add(new Text("Nombre/Razon Social:\t").SetFont(fontBold)).Add(new Text(objeto.Nombre.ToString()).SetFont(font)).SetFontSize(10));
                clientTable.AddCell(c1);
                
                Cell c2 = new Cell().SetBorder(Border.NO_BORDER);
                c2.Add(new Paragraph().Add(new Text("NIT/CI/CEX:\t").SetFont(fontBold)).Add(new Text(objeto.nit.ToString()).SetFont(font)).SetFontSize(10));
                c2.Add(new Paragraph().Add(new Text("Cod. Cliente:\t").SetFont(fontBold)).Add(new Text(objeto.oRecepcion.oCliente.Documento.ToString()).SetFont(font)).SetFontSize(10));


                clientTable.AddCell(c2);

                document.Add(clientTable);
                document.Add(new Paragraph("\n"));

                // --- Tabla de items (cabecera igual al Word) ---
                float[] widths = { 10, 12, 8, 35, 10, 10, 10 };
                Table itemsTable = new Table(UnitValue.CreatePercentArray(widths)).UseAllAvailableWidth();

                string[] headers = new string[] { "CODIGO SERVICIO", "CANTIDAD", "UNIDAD DE MEDIDA", "DESCRIPCION", "PRECIO UNITARIO", "DESCUENTO", "SUBTOTAL" };
                foreach (var h in headers)
                {
                    itemsTable.AddHeaderCell(new Cell().Add(new Paragraph(h).SetFont(fontBold).SetFontSize(9)).SetBackgroundColor(DeviceGray.WHITE));
                }

                decimal totalfacturacompleta = precioTotal;

                // Fila de ejemplo igual al Word (NHST-001, NOCHE DE HOSPEDAJE..., 80.00)
                itemsTable.AddCell(new Cell().Add(new Paragraph(objeto.oRecepcion.oHabitacion.IdHabitacion.ToString()).SetTextAlignment(TextAlignment.CENTER).SetFont(font).SetFontSize(9)));
                itemsTable.AddCell(new Cell().Add(new Paragraph(cantidad.ToString("F2")).SetTextAlignment(TextAlignment.CENTER).SetFont(font).SetFontSize(9)));
                itemsTable.AddCell(new Cell().Add(new Paragraph("Otro").SetTextAlignment(TextAlignment.CENTER).SetFont(font).SetFontSize(9)));
                itemsTable.AddCell(new Cell().Add(new Paragraph($"NOCHE DE HOSPEDAJE HAB. {objeto.oRecepcion.oHabitacion.Numero} \n {objeto.oRecepcion.oHabitacion.Detalle}\n{objeto.oRecepcion.oCliente.Nombre} – {objeto.oRecepcion.oCliente.Documento} ").SetFont(font).SetFontSize(8)));
                itemsTable.AddCell(new Cell().Add(new Paragraph(objeto.oRecepcion.oHabitacion.Precio.ToString("F2")).SetTextAlignment(TextAlignment.RIGHT).SetFont(font).SetFontSize(9)));
                itemsTable.AddCell(new Cell().Add(new Paragraph(descuento.ToString("F2")).SetTextAlignment(TextAlignment.RIGHT).SetFont(font).SetFontSize(9)));
                itemsTable.AddCell(new Cell().Add(new Paragraph(precioTotal.ToString("F2")).SetTextAlignment(TextAlignment.RIGHT).SetFont(font).SetFontSize(9)));

                if (objeto.ListaTienda != null && objeto.ListaTienda.Count > 0)
                {
                    foreach (var item in objeto.ListaTienda)
                    {
                        //decimal subtotal = item.Cantidad * item.Precio;
                        itemsTable.AddCell(new Cell().Add(new Paragraph(item.oDetalleVent.oProducto.IdProducto.ToString()).SetTextAlignment(TextAlignment.CENTER).SetFont(font).SetFontSize(8)));
                        itemsTable.AddCell(new Cell().Add(new Paragraph(item.oDetalleVent.Cantidad.ToString()).SetTextAlignment(TextAlignment.CENTER).SetFont(font).SetFontSize(8)));
                        itemsTable.AddCell(new Cell().Add(new Paragraph("Otro").SetTextAlignment(TextAlignment.CENTER).SetFont(font).SetFontSize(9)));
                        itemsTable.AddCell(new Cell().Add(new Paragraph($"Venta del producto \n {item.oDetalleVent.oProducto.Nombre} - {item.oDetalleVent.oProducto.Detalle} ").SetFont(font).SetFontSize(8)));
                        itemsTable.AddCell(new Cell().Add(new Paragraph(item.oDetalleVent.oProducto.Precio.ToString("F2")).SetTextAlignment(TextAlignment.RIGHT).SetFont(font).SetFontSize(8)));
                        itemsTable.AddCell(new Cell().Add(new Paragraph(descuento.ToString("F2")).SetTextAlignment(TextAlignment.RIGHT).SetFont(font).SetFontSize(9)));
                        itemsTable.AddCell(new Cell().Add(new Paragraph(item.oDetalleVent.SubTotal.ToString("F2")).SetTextAlignment(TextAlignment.RIGHT).SetFont(font).SetFontSize(8)));

                        totalfacturacompleta += item.oDetalleVent.SubTotal;
                    }
                }

                if (objeto.ListaServicio != null && objeto.ListaServicio.Count > 0)
                {
                    foreach (var item in objeto.ListaServicio)
                    {
                        //decimal subtotal = item.Cantidad * item.Precio;
                        itemsTable.AddCell(new Cell().Add(new Paragraph(item.oDetalleVent.oServicio.IdServicio.ToString()).SetTextAlignment(TextAlignment.CENTER).SetFont(font).SetFontSize(8)));
                        itemsTable.AddCell(new Cell().Add(new Paragraph("1").SetTextAlignment(TextAlignment.CENTER).SetFont(font).SetFontSize(8)));
                        itemsTable.AddCell(new Cell().Add(new Paragraph("Otro").SetTextAlignment(TextAlignment.CENTER).SetFont(font).SetFontSize(9)));
                        itemsTable.AddCell(new Cell().Add(new Paragraph($"Se ofrecio el servicio de \n {item.oDetalleVent.oServicio.Nombre} - {item.oDetalleVent.oServicio.Detalle} ").SetFont(font).SetFontSize(8)));
                        itemsTable.AddCell(new Cell().Add(new Paragraph(item.oDetalleVent.oServicio.Precio.ToString("F2")).SetTextAlignment(TextAlignment.RIGHT).SetFont(font).SetFontSize(8)));
                        itemsTable.AddCell(new Cell().Add(new Paragraph(descuento.ToString("F2")).SetTextAlignment(TextAlignment.RIGHT).SetFont(font).SetFontSize(9)));
                        itemsTable.AddCell(new Cell().Add(new Paragraph(item.oDetalleVent.Total.ToString("F2")).SetTextAlignment(TextAlignment.RIGHT).SetFont(font).SetFontSize(8)));

                        totalfacturacompleta += item.oDetalleVent.Total;
                    }
                }

                if (objeto.ListaPenalidad != null && objeto.ListaPenalidad.Count > 0)
                {
                    foreach (var p in objeto.ListaPenalidad)
                    {
                        itemsTable.AddCell(new Cell().Add(new Paragraph(p.IdPenalidad.ToString()).SetTextAlignment(TextAlignment.CENTER).SetFont(font).SetFontSize(8)));
                        itemsTable.AddCell(new Cell().Add(new Paragraph("1").SetTextAlignment(TextAlignment.CENTER).SetFont(font).SetFontSize(8)));
                        itemsTable.AddCell(new Cell().Add(new Paragraph("Otro").SetTextAlignment(TextAlignment.CENTER).SetFont(font).SetFontSize(9)));
                        itemsTable.AddCell(new Cell().Add(new Paragraph($"Coste de penalidad debido al siguiente motivo \n {p.Observacion} ").SetFont(font).SetFontSize(8)));
                        itemsTable.AddCell(new Cell().Add(new Paragraph(p.Costo.ToString("F2")).SetTextAlignment(TextAlignment.RIGHT).SetFont(font).SetFontSize(8)));
                        itemsTable.AddCell(new Cell().Add(new Paragraph("0.00").SetFont(font).SetTextAlignment(TextAlignment.RIGHT).SetFontSize(8)));
                        itemsTable.AddCell(new Cell().Add(new Paragraph(p.Costo.ToString("F2")).SetTextAlignment(TextAlignment.RIGHT).SetFont(font).SetFontSize(8)));

                        totalfacturacompleta += p.Costo;
                    }
                }
                



                // --- Fila de totales parcial ---
                // 1–3: celdas vacías sin borde
                // === FILAS DE TOTALES DENTRO DE LA MISMA TABLA ===
                void AddTotalRow(string label, string value, bool bold = false)
                {
                    // 1–3: vacías sin borde
                    for (int i = 0; i < 3; i++)
                    {
                        itemsTable.AddCell(new Cell()
                            .SetBorder(Border.NO_BORDER)
                            .Add(new Paragraph(" ")));
                    }

                    // 4–6: texto (con bordes)
                    itemsTable.AddCell(new Cell(1, 3)
                        .Add(new Paragraph(label)
                            .SetFont(bold ? fontBold : font)
                            .SetFontSize(8))
                    // sin SetBorder => bordes normales visibles
                    );

                    // 7: monto (con bordes, alineado a la derecha)
                    itemsTable.AddCell(new Cell()
                        .Add(new Paragraph(value)
                            .SetTextAlignment(TextAlignment.RIGHT)
                            .SetFont(font)
                            .SetFontSize(bold ? 9 : 8))
                    );
                }


                // Agregar cada fila
                AddTotalRow("SUBTOTAL Bs", totalfacturacompleta.ToString("F2"));
                AddTotalRow("DESCUENTO Bs", descuento.ToString("F2"));
                AddTotalRow("TOTAL Bs", (totalfacturacompleta - descuento).ToString("F2"));
                //AddTotalRow("MONTO GIF CARD Bs", "0.00");
                AddTotalRow("MONTO A PAGAR Bs", (totalfacturacompleta - descuento).ToString("F2"), true);
                AddTotalRow("IMPORTE BASE CREDITO FISCAL", (totalfacturacompleta - descuento).ToString("F2"), true);

                document.Add(itemsTable);

                // Registrar la factura (como ya lo hacia)
                objeto.Total = (totalfacturacompleta - descuento);
                FacturaLogica.Instancia.Registrar(objeto);

                string texto = NumeroEnLetras((totalfacturacompleta - descuento));

                document.Add(new Paragraph($"Son: {texto.ToString()} Bolivianos").SetFont(font).SetFontSize(9).SetMarginTop(10));

                // --- Numero de la factura / otros (dejamos solo la línea del número para no duplicar CUF) ---
                Table misc = new Table(UnitValue.CreatePercentArray(new float[] { 50, 50 })).UseAllAvailableWidth();
                misc.AddCell(new Cell().SetBorder(Border.NO_BORDER)); // celda vacía a la izquierda (antes iba CUF)
                //misc.AddCell(new Cell().SetBorder(Border.NO_BORDER).Add(new Paragraph($"Numero de la factura : {objeto.IdFactura}").SetFont(font).SetFontSize(8).SetTextAlignment(TextAlignment.RIGHT)));
                document.Add(misc);

                // --- Pie / Leyenda legal (texto exactamente como en el Word) ---
                document.Add(new Paragraph("\n"));
                document.Add(new Paragraph("ESTA FACTURA CONTRIBUYE AL DESARROLLO DEL PAIS, EL USO ILICITO SERA SANCIONADO PENALMENTE DE ACUERDO A LEY").SetFont(font).SetFontSize(7).SetTextAlignment(TextAlignment.CENTER));
                document.Add(new Paragraph("Ley N 453: El proveedor deberá suministrar el servicio en las modalidades y términos ofertados o convenidos.").SetFont(font).SetFontSize(7).SetTextAlignment(TextAlignment.CENTER));
                document.Add(new Paragraph("“Este documento es la Representacion Grafica de un Documento Fiscal Digital emitido en una modalidad de facturación en linea”").SetFont(font).SetFontSize(7).SetTextAlignment(TextAlignment.CENTER));



                // Cerrar documento para escribir al MemoryStream
                document.Close();

                // Obtener bytes
                byte[] bytes = ms.ToArray();

                // Guardar copia en servidor (igual que antes)
                try
                {
                    string folderPath = HostingEnvironment.MapPath("~/Facturas/");

                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    string filePath = Path.Combine(folderPath, fileName);
                    System.IO.File.WriteAllBytes(filePath, bytes);
                    System.Diagnostics.Debug.WriteLine($"Invoice saved on server: {filePath}");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error saving invoice: {ex.Message}");
                }

                return File(bytes, "application/pdf", fileName);
            }
        }


        // Funcion para ontener la cantidad de dias que se quedo hopsedado un huesped
        public int obtenerCantidad(string fechaEntradaTexto, string fechaSalidaTexto)
        {
            // Intentar convertir las fechas a DateTime usando el formato dd/MM/yyyy
            if (DateTime.TryParseExact(fechaEntradaTexto, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fechaEntrada) &&
                DateTime.TryParseExact(fechaSalidaTexto, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fechaSalida))
            {
                // Calcular la diferencia en días
                int dias = (fechaSalida - fechaEntrada).Days;

                // Si quiero incluir el día de entrada como completo, puedo sumar 1
                // dias += 1;

                return dias;
            }
            else
            {
                // Si alguna fecha no es válida, devuelvo 0 o puedo lanzar excepción
                return 0;
            }
        }


        // Funcion para escribir el monto facturado en texto
        public static string NumeroEnLetras(decimal numero)
        {
            // Redondeamos a 2 decimales (por si necesito centavos)
            long entero = (long)Math.Floor(numero);
            int centavos = (int)((numero - entero) * 100);

            string letras = NumeroALetras(entero);

            if (centavos > 0)
                letras += $" con {centavos:00}/100";

            else
                letras += $" 00/100";

            return letras;
        }

        // Funcion para interpretar el numero en letra
        private static string NumeroALetras(long value)
        {
            if (value == 0) return "Cero";
            if (value == 100) return "Cien";

            string[] unidades = { "", "Uno", "Dos", "Tres", "Cuatro", "Cinco", "Seis", "Siete", "Ocho", "Nueve",
                          "Diez", "Once", "Doce", "Trece", "Catorce", "Quince", "Dieciséis", "Diecisiete",
                          "Dieciocho", "Diecinueve" };
            string[] decenas = { "", "", "Veinte", "Treinta", "Cuarenta", "Cincuenta", "Sesenta",
                          "Setenta", "Ochenta", "Noventa" };
            string[] centenas = { "", "Ciento", "Doscientos", "Trescientos", "Cuatrocientos",
                           "Quinientos", "Seiscientos", "Setecientos", "Ochocientos", "Novecientos" };

            if (value < 20)
                return unidades[value];
            if (value < 100)
                return decenas[value / 10] + ((value % 10 > 0) ? " y " + unidades[value % 10] : "");
            if (value < 1000)
                return centenas[value / 100] + ((value % 100 > 0) ? " " + NumeroALetras(value % 100) : "");
            if (value < 1000000)
                return (value / 1000 == 1 ? "Mil" : NumeroALetras(value / 1000) + " Mil") +
                       ((value % 1000 > 0) ? " " + NumeroALetras(value % 1000) : "");
            if (value < 1000000000000)
                return (value / 1000000 == 1 ? "Un Millón" : NumeroALetras(value / 1000000) + " Millones") +
                       ((value % 1000000 > 0) ? " " + NumeroALetras(value % 1000000) : "");

            return "Número demasiado grande";
        }




        // Funcion para obtener Codigo de funcionamiento
        static int CalcularModulo11(string cadena)
        {
            int suma = 0;
            int factor = 2;
            for (int i = cadena.Length - 1; i >= 0; i--)
            {
                suma += (cadena[i] - '0') * factor;
                factor = (factor == 9) ? 2 : factor + 1;
            }
            int resto = suma % 11;
            if (resto == 0 || resto == 1)
                return 0;
            if (resto == 10)
                return 1;
            return 11 - resto;
        }

        // Funcion para convertir en hexadecimal el codigo de funcionamiento
        static string ConvertirHexadecimal(string cadena)
        {   BigInteger valor = BigInteger.Parse(cadena);
            return valor.ToString("X");   }


        // Listar facturas emitidas
        [HttpGet]
        public JsonResult verFactura(Factura ocupacion)
        {
            List<Factura> oLista = new List<Factura>();
            oLista = FacturaLogica.Instancia.Listar();
            return Json(new { data = oLista }, JsonRequestBehavior.AllowGet);
        }

        // Funcion para obtener el numero de la factura
        [HttpGet]
        public JsonResult ObtenerUltimosDatosFactura(int idRecepcion)
        {
            // Ahora usamos el nuevo método que devuelve Factura
            Factura factura = FacturaLogica.Instancia.ObtenerUltimosDatosFactura(idRecepcion);

            return Json(new
            {
                ultimoNumeroFactura = factura.NumeroFactura
                //ultimoIdFactura = factura.IdFactura
            }, JsonRequestBehavior.AllowGet);
        }

        // Modificar datos de la factura emitida
        [HttpPost]
        public JsonResult ModificarFactura(Factura objeto)
        {
            bool respuesta = false;
            respuesta = FacturaLogica.Instancia.ModificarFactura(objeto);
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }

        // Eliminar datos de la factura emitida
        [HttpPost]
        public JsonResult EliminarFactura(int id)
        {
            bool respuesta = false;
            respuesta = FacturaLogica.Instancia.eliminarFactura(id);
            return Json(new { resultado = respuesta }, JsonRequestBehavior.AllowGet);
        }

        // Realizar reporte en formato pdf de las facturas emitidas
        [HttpPost]
        public FileResult ReporteFacturasPdf(List<Factura> facturas)
        {
            string fileName = $"Reporte_Facturas_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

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
                document.Add(new Paragraph("REPORTE DE FACTURAS")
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
                string[] headers = { "N Factura", "Fecha", "Documento", "Cliente", "Habitacion", "Fecha Entrada", "Fecha Salida", "NIT", "Total Facturado" };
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
                if (facturas != null)
                {
                    foreach (var o in facturas)
                    {
                        table.AddCell(new Cell().Add(new Paragraph(o.IdFactura.ToString()).SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.Fecha ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.oRecepcion.oCliente.Documento ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.oRecepcion.oCliente.Nombre +" "+ o.oRecepcion.oCliente.Apellido ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.oRecepcion.oHabitacion.Numero ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.oRecepcion.FechaEntradaTexto ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.oRecepcion.FechaSalidaTexto ?? "").SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.nit.ToString()).SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));
                        table.AddCell(new Cell().Add(new Paragraph(o.Total.ToString()).SetFont(font).SetFontSize(size).SetTextAlignment(TextAlignment.CENTER)));

                        totalPrecio += o.Total;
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