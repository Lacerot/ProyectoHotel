using System;
using System.Collections.Generic;
using ProyectoHotel.Logica;
using ProyectoHotel.Models;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;

namespace ProyectoHotel.Logica
{
    public class ReporteLogica
    {

        private static ReporteLogica instancia = null;

        public ReporteLogica()
        {

        }

        public static ReporteLogica Instancia
        {
            get
            {
                if (instancia == null)
                {
                    instancia = new ReporteLogica();
                }

                return instancia;
            }
        }

        public DataTable Productos(string estado,string fechainicio,string fechafin) {

            DataTable dt = new DataTable();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder sb = new StringBuilder();

                    sb.AppendLine("SET DATEFORMAT dmy;");
                    sb.AppendLine("select Nombre, Detalle, Precio, Cantidad, iif(Estado = 1, 'Activo', 'No Activo')[Estado],CONVERT(char(10),FechaCreacion,103)[Fecha Creacion] from producto");
                    sb.AppendLine("where estado = iif(@estado = 2, estado, @estado) and convert(date,FechaCreacion) between @fechainicio and @fechafin");

                    SqlCommand cmd = new SqlCommand(sb.ToString(), oConexion);
                    cmd.Parameters.AddWithValue("@estado", estado);
                    cmd.Parameters.AddWithValue("@fechainicio", fechainicio);
                    cmd.Parameters.AddWithValue("@fechafin", fechafin);
                    cmd.CommandType = CommandType.Text;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                }
                catch (Exception ex)
                {
                    dt = new DataTable();
                }

            }
            return dt;

        }

        public DataTable Recepciones(string idhabitacion, string fechainicio, string fechafin)
        {

            DataTable dt = new DataTable();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder sb = new StringBuilder();

                    sb.AppendLine("SET DATEFORMAT dmy;");
                    sb.AppendLine("select h.Numero[Numero Habitacion],h.Detalle[Detalle Habitacion] ,c.Descripcion[Categoria Habitacion],");
                    sb.AppendLine("(p.Nombre + ' ' + p.Apellido)[Cliente],p.Correo[Correo Cliente],");
                    sb.AppendLine("CONVERT(char(10), r.FechaEntrada, 103)[Fecha Entrada],CONVERT(char(10), r.FechaSalida, 103)[Fecha Salida],CONVERT(char(10), r.FechaSalidaConfirmacion, 103)[Fecha Salida Confirmacion],");
                    sb.AppendLine("r.PrecioInicial[Precio Inicial],r.Adelanto,r.CostoPenalidad[Costo Penalidad],r.TotalPagado[Total Pagado]");
                    sb.AppendLine("from RECEPCION r");
                    sb.AppendLine("inner join HABITACION h on h.IdHabitacion = r.IdHabitacion");
                    sb.AppendLine("inner join CATEGORIA c on c.IdCategoria = h.IdCategoria");
                    sb.AppendLine("inner join PERSONA p on p.IdPersona = r.IdCliente");
                    sb.AppendLine("where convert(date, r.FechaEntrada) between @fechainicio and @fechafin");
                    sb.AppendLine("and h.IdHabitacion = iif(@idhabitacion = 0, h.IdHabitacion,@idhabitacion)");
                    
                    SqlCommand cmd = new SqlCommand(sb.ToString(), oConexion);
                    cmd.Parameters.AddWithValue("@idhabitacion", idhabitacion);
                    cmd.Parameters.AddWithValue("@fechainicio", fechainicio);
                    cmd.Parameters.AddWithValue("@fechafin", fechafin);
                    cmd.CommandType = CommandType.Text;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                }
                catch (Exception ex)
                {
                    dt = new DataTable();
                }

            }
            return dt;

        }



        public List<Recepcion> ListarOcupacion(int estado, string documento, int IdHabitacion, string FechaEntradaTexto, string FechaSalidaTexto,
                                      int idpiso, int idcategoria, int idusuario)
        {
            List<Recepcion> Lista = new List<Recepcion>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder query = new StringBuilder();

                    query.AppendLine("SELECT ");
                    query.AppendLine("    r.IdRecepcion,");
                    query.AppendLine("    h.IdHabitacion,");
                    query.AppendLine("    h.Numero,");
                    query.AppendLine("    h.Detalle,");
                    query.AppendLine("    ps.Descripcion AS DesPiso,");
                    query.AppendLine("    c.Descripcion AS DesCategoria,");
                    query.AppendLine("    r.PrecioInicial,");
                    query.AppendLine("    r.Adelanto,");
                    query.AppendLine("    r.PrecioRestante,");
                    query.AppendLine("    r.Observacion,");
                    query.AppendLine("    r.Estado,");
                    query.AppendLine("    r.Personas,");
                    query.AppendLine("    CONVERT(VARCHAR(5), r.HoraEntrada, 108) AS HoraEntradaTexto,");
                    query.AppendLine("    CONVERT(CHAR(10), r.FechaEntrada, 103) AS FechaEntrada,");
                    query.AppendLine("    CONVERT(CHAR(10), r.FechaSalidaConfirmacion, 103) AS FechaSalidaConfirmacion,");
                    query.AppendLine("    CONVERT(CHAR(10), r.FechaSalida, 103) AS FechaSalida,");

                    // Concatenar los campos de todos los ocupantes
                    query.AppendLine("    STRING_AGG(per.TipoDocumento, ', ') AS TipoDocumento,");
                    query.AppendLine("    STRING_AGG(per.Documento, ', ') AS Documento,");
                    query.AppendLine("    STRING_AGG(per.Nombre + ' ' + per.Apellido, ', ') AS NombreCompleto,");
                    query.AppendLine("    STRING_AGG(CONVERT(VARCHAR(10), per.FechaNacimiento, 103), ', ') AS FechaNacimientoTexto,");
                    query.AppendLine("    STRING_AGG(per.EstadoCivil, ', ') AS EstadoCivil,");
                    query.AppendLine("    STRING_AGG(per.Procedencia, ', ') AS Procedencia,");
                    query.AppendLine("    STRING_AGG(per.Extension, ', ') AS Extension,");
                    query.AppendLine("    STRING_AGG(per.Nacionalidad, ', ') AS Nacionalidad");

                    query.AppendLine("FROM OCUPACION o");
                    query.AppendLine("INNER JOIN PERSONA per ON per.IdPersona = o.IdPersona");
                    query.AppendLine("INNER JOIN RECEPCION r ON r.IdRecepcion = o.IdRecepcion");
                    query.AppendLine("INNER JOIN HABITACION h ON h.IdHabitacion = r.IdHabitacion");
                    query.AppendLine("INNER JOIN PISO ps ON ps.IdPiso = h.IdPiso");
                    query.AppendLine("INNER JOIN CATEGORIA c ON c.IdCategoria = h.IdCategoria");
                    query.AppendLine("WHERE o.FechaBorrado IS NULL");
                    query.AppendLine("  AND r.FechaBorrado IS NULL");
                    query.AppendLine("  AND (r.FechaEntrada <= @FechaSalida AND r.FechaSalida >= @FechaEntrada)");

                    // Filtros opcionales
                    if (estado != 2) query.AppendLine(" AND r.Estado = @Estado");
                    if (!string.IsNullOrEmpty(documento))
                    {
                        query.AppendLine(@"
                        AND r.IdRecepcion IN (
                            SELECT o2.IdRecepcion
                            FROM OCUPACION o2
                            INNER JOIN PERSONA p2 ON p2.IdPersona = o2.IdPersona
                            WHERE o2.FechaBorrado IS NULL
                              AND p2.Documento LIKE @Documento
                        )");
                    }

                    if (IdHabitacion != 0) query.AppendLine(" AND r.IdHabitacion = @IdHabitacion");
                    if (idpiso != 0) query.AppendLine(" AND h.IdPiso = @idpiso");
                    if (idcategoria != 0) query.AppendLine(" AND h.IdCategoria = @idcategoria");
                    if (idusuario != 0) query.AppendLine(" AND r.IdUsuario = @idusuario");

                    query.AppendLine("GROUP BY r.IdRecepcion, h.IdHabitacion, h.Numero, h.Detalle, ps.Descripcion, c.Descripcion,");
                    query.AppendLine("         r.PrecioInicial, r.Adelanto, r.PrecioRestante, r.Observacion, r.Estado, r.Personas, r.HoraEntrada, r.FechaEntrada, r.FechaSalidaConfirmacion, r.FechaSalida");

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);

                    // Parámetros
                    cmd.Parameters.AddWithValue("@Estado", estado);
                    cmd.Parameters.AddWithValue("@Documento", string.IsNullOrEmpty(documento) ? "" : documento + "%");
                    cmd.Parameters.AddWithValue("@IdHabitacion", IdHabitacion);
                    cmd.Parameters.AddWithValue("@FechaEntrada", Convert.ToString(FechaEntradaTexto, new CultureInfo("es-PE")));
                    cmd.Parameters.AddWithValue("@FechaSalida", Convert.ToString(FechaSalidaTexto, new CultureInfo("es-PE")));
                    cmd.Parameters.AddWithValue("@idpiso", idpiso);
                    cmd.Parameters.AddWithValue("@idcategoria", idcategoria);
                    cmd.Parameters.AddWithValue("@idusuario", idusuario);

                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Lista.Add(new Recepcion()
                            {
                                IdRecepcion = Convert.ToInt32(dr["IdRecepcion"]),
                                FechaEntradaTexto = dr["FechaEntrada"].ToString(),
                                FechaSalidaTexto = dr["FechaSalida"].ToString(),
                                FechaSalidaConfirmacionTexto = dr["FechaSalidaConfirmacion"].ToString(),
                                PrecioInicial = Convert.ToDecimal(dr["PrecioInicial"]),
                                Adelanto = Convert.ToDecimal(dr["Adelanto"]),
                                PrecioRestante = Convert.ToDecimal(dr["PrecioRestante"]),
                                Observacion = dr["Observacion"].ToString(),
                                Estado = Convert.ToBoolean(dr["Estado"]),
                                Personas = Convert.ToInt32(dr["Personas"]),
                                HoraEntradaTexto = dr["HoraEntradaTexto"].ToString(),

                                // Todos los ocupantes concatenados en un objeto Persona
                                oCliente = new Persona()
                                {
                                    TipoDocumento = dr["TipoDocumento"].ToString(),
                                    Documento = dr["Documento"].ToString(),
                                    Nombre = dr["NombreCompleto"].ToString(),
                                    //Apellido = dr["Apellido"].ToString(),
                                    FechaNacimientoTexto = dr["FechaNacimientoTexto"].ToString(),
                                    EstadoCivil = dr["EstadoCivil"].ToString(),
                                    Procedencia = dr["Procedencia"].ToString(),
                                    Extension = dr["Extension"].ToString(),
                                    Nacionalidad = dr["Nacionalidad"].ToString()
                                },

                                oHabitacion = new Habitacion()
                                {
                                    IdHabitacion = Convert.ToInt32(dr["IdHabitacion"]),
                                    Numero = dr["Numero"].ToString(),
                                    Detalle = dr["Detalle"].ToString(),
                                    oPiso = new Piso() { Descripcion = dr["DesPiso"].ToString() },
                                    oCategoria = new Categoria() { Descripcion = dr["DesCategoria"].ToString() },
                                    Precio = Convert.ToDecimal(dr["PrecioInicial"])
                                }
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    Lista = new List<Recepcion>();
                }
            }
            return Lista;
        }




        public List<Venta> ListarVenta(string estado, string documento, int IdHabitacion, string FechaEntradaTexto, string FechaSalidaTexto,
                               int idcategoria, decimal MontoInicial, decimal MontoFinal, int idusuario)
        {
            List<Venta> Lista = new List<Venta>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT v.IdVenta, v.IdRecepcion, d.SubTotal, d.IdUsuario,");
                    query.AppendLine("       STRING_AGG(per.Documento, ', ') AS Documentos,");
                    query.AppendLine("       STRING_AGG(per.Nombre + ' ' + per.Apellido, ', ') AS NombreCompleto,");
                    query.AppendLine("       h.IdHabitacion, h.Numero,");
                    query.AppendLine("       d.IdProducto, p.Nombre AS NombreProducto, p.Detalle, p.Precio,");
                    query.AppendLine("       d.Cantidad, v.Total, v.Estado, CONVERT(VARCHAR(10), d.FechaCreacion, 103) AS FechaCreacionTexto,");
                    query.AppendLine("       u.IdUsuario, (perU.Nombre + ' ' + perU.Apellido) AS Usuario");
                    query.AppendLine("FROM VENTA v");
                    query.AppendLine("INNER JOIN DETALLE_VENTA d ON v.IdVenta = d.IdVenta");
                    query.AppendLine("INNER JOIN PRODUCTO p ON d.IdProducto = p.IdProducto");
                    query.AppendLine("INNER JOIN RECEPCION r ON v.IdRecepcion = r.IdRecepcion");
                    query.AppendLine("INNER JOIN HABITACION h ON r.IdHabitacion = h.IdHabitacion");
                    query.AppendLine("INNER JOIN USUARIO u ON d.IdUsuario = u.IdUsuario");
                    query.AppendLine("INNER JOIN PERSONA perU ON u.IdPersona = perU.IdPersona ");
                    query.AppendLine("INNER JOIN OCUPACION o ON o.IdRecepcion = r.IdRecepcion");
                    query.AppendLine("INNER JOIN PERSONA per ON per.IdPersona = o.IdPersona");
                    query.AppendLine("WHERE o.FechaBorrado IS NULL AND r.FechaBorrado IS NULL AND d.FechaBorrado IS NULL");
                    query.AppendLine("  AND CAST(d.FechaCreacion AS DATE) BETWEEN CAST(@FechaEntrada AS DATE) AND CAST(@FechaSalida AS DATE)");

                    //query.AppendLine(" AND r.FechaSalidaConfirmacion BETWEEN @FechaEntrada AND @FechaSalida");

                    // ---- FILTROS ----
                    if (!string.IsNullOrEmpty(estado))  // filtrar por estado
                    {
                        query.AppendLine(" AND v.Estado = @Estado ");
                    }
                    if (!string.IsNullOrEmpty(documento)) // filtrar por documento
                    {
                        query.AppendLine(" AND EXISTS (SELECT 1 FROM OCUPACION o2");
                        query.AppendLine("             INNER JOIN PERSONA per2 ON o2.IdPersona = per2.IdPersona");
                        query.AppendLine("             WHERE o2.IdRecepcion = r.IdRecepcion AND per2.Documento LIKE @Documento)");
                    }
                    if (IdHabitacion != 0) // filtrar por Habitación
                    {
                        query.AppendLine(" AND r.IdHabitacion = @IdHabitacion ");
                    }
                    //if (idpiso != 0) //filtrar por Piso
                    //{
                    //    query.AppendLine(" and h.IdPiso = @idpiso ");
                    //}
                    if (idcategoria != 0) // filtrar por categoría (producto)
                    {
                        query.AppendLine(" AND d.IdProducto = @idcategoria ");
                    }
                    if (MontoInicial != 0 && MontoFinal != 0) // filtrar por rango de montos
                    {
                        query.AppendLine(" AND v.Total >= @MontoInicial AND v.Total <= @MontoFinal ");
                    }
                    // version 2 del monto
                    //if (MontoInicial != 0)
                    //    query.AppendLine(" AND v.Total >= @MontoInicial ");
                    //if (MontoFinal != 0)
                    //    query.AppendLine(" AND v.Total <= @MontoFinal ");


                    if (idusuario != 0) // filtrar por usuario
                    {
                        query.AppendLine(" AND d.IdUsuario = @idusuario ");
                    }

                    // ---- AGRUPACIÓN ----
                    query.AppendLine("GROUP BY v.IdVenta, v.IdRecepcion, d.SubTotal, d.IdUsuario, h.IdHabitacion, h.Numero,");
                    query.AppendLine("         d.IdProducto, p.Nombre, p.Detalle, p.Precio, d.Cantidad, v.Total, v.Estado,");
                    query.AppendLine("         d.FechaCreacion, u.IdUsuario, perU.Nombre, perU.Apellido");

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.Parameters.AddWithValue("@Estado", estado);
                    cmd.Parameters.AddWithValue("@Documento", "%" + documento + "%");
                    cmd.Parameters.AddWithValue("@IdHabitacion", IdHabitacion);
                    //cmd.Parameters.AddWithValue("@Documento", documento + "%");  filtrar por coincidencia
                    cmd.Parameters.AddWithValue("@FechaEntrada", Convert.ToString(FechaEntradaTexto, new CultureInfo("es-PE")));
                    cmd.Parameters.AddWithValue("@FechaSalida", Convert.ToString(FechaSalidaTexto, new CultureInfo("es-PE")));
                    //cmd.Parameters.AddWithValue("@idpiso", idpiso);
                    cmd.Parameters.AddWithValue("@idcategoria", idcategoria);
                    cmd.Parameters.AddWithValue("@MontoInicial", MontoInicial);
                    cmd.Parameters.AddWithValue("@MontoFinal", MontoFinal);
                    cmd.Parameters.AddWithValue("@idusuario", idusuario);
                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Lista.Add(new Venta()
                            {
                                IdVenta = Convert.ToInt32(dr["IdVenta"]),
                                Total = Convert.ToDecimal(dr["Total"]),
                                Estado = dr["Estado"].ToString(),

                                oRecepcion = new Recepcion()
                                {
                                    IdRecepcion = Convert.ToInt32(dr["IdRecepcion"]),
                                    IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                                    oCliente = new Persona()
                                    {
                                        Documento = dr["Documentos"].ToString(),
                                        Nombre = dr["NombreCompleto"].ToString()
                                    },
                                    oHabitacion = new Habitacion()
                                    {
                                        IdHabitacion = Convert.ToInt32(dr["IdHabitacion"]),
                                        Numero = dr["Numero"].ToString(),
                                    },
                                    oUsuario = new Usuario()
                                    {
                                        IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                                        User = dr["Usuario"].ToString(),
                                    }
                                },

                                oDetalleVent = new DetalleVenta()
                                {
                                    Cantidad = Convert.ToInt32(dr["Cantidad"]),
                                    FechaCreacionTexto = dr["FechaCreacionTexto"].ToString(),
                                    SubTotal = Convert.ToDecimal(dr["SubTotal"]),
                                    oProducto = new Producto()
                                    {
                                        IdProducto = Convert.ToInt32(dr["IdProducto"]),
                                        Nombre = dr["NombreProducto"].ToString(),
                                        Detalle = dr["Detalle"].ToString(),
                                        Precio = Convert.ToDecimal(dr["Precio"])
                                    }
                                }
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    Lista = new List<Venta>();
                }
            }
            return Lista;
        }



        public List<Venta> ListarServicio(string estado, string documento, int IdHabitacion, string FechaEntradaTexto, string FechaSalidaTexto,
                                 int idcategoria, decimal MontoInicial, decimal MontoFinal, int idusuario)
        {
            List<Venta> Lista = new List<Venta>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT v.IdVenta, v.IdRecepcion, d.Total, d.IdUsuario,");
                    query.AppendLine("       STRING_AGG(per.Documento, ', ') AS Documentos,");
                    query.AppendLine("       STRING_AGG(per.Nombre + ' ' + per.Apellido, ', ') AS NombreCompleto,");
                    query.AppendLine("       h.IdHabitacion, h.Numero,");
                    query.AppendLine("       d.IdServicio, s.Nombre AS NombreServicio, s.Detalle, s.Precio,");
                    query.AppendLine("       v.Total, v.Estado, CONVERT(VARCHAR(10), d.FechaCreacion, 103) AS FechaCreacionTexto,");
                    query.AppendLine("       u.IdUsuario, perU.Nombre + ' ' + perU.Apellido AS NombreUsuario");
                    query.AppendLine("FROM VENTA v");
                    query.AppendLine("INNER JOIN DETALLE_SERVICIO d ON v.IdVenta = d.IdVenta");
                    query.AppendLine("INNER JOIN SERVICIO s ON d.IdServicio = s.IdServicio");
                    query.AppendLine("INNER JOIN RECEPCION r ON v.IdRecepcion = r.IdRecepcion");
                    query.AppendLine("INNER JOIN HABITACION h ON r.IdHabitacion = h.IdHabitacion");
                    query.AppendLine("INNER JOIN USUARIO u ON d.IdUsuario = u.IdUsuario");
                    query.AppendLine("INNER JOIN PERSONA perU ON u.IdPersona = perU.IdPersona");
                    query.AppendLine("INNER JOIN OCUPACION o ON o.IdRecepcion = r.IdRecepcion");
                    query.AppendLine("INNER JOIN PERSONA per ON per.IdPersona = o.IdPersona");
                    query.AppendLine("WHERE o.FechaBorrado IS NULL AND r.FechaBorrado IS NULL AND d.FechaBorrado IS NULL");
                    query.AppendLine("  AND CAST(d.FechaCreacion AS DATE) BETWEEN CAST(@FechaEntrada AS DATE) AND CAST(@FechaSalida AS DATE)");

                    // ---- FILTROS ----
                    if (!string.IsNullOrEmpty(estado))
                        query.AppendLine(" AND v.Estado = @Estado");

                    if (!string.IsNullOrEmpty(documento))
                    {
                        query.AppendLine(" AND EXISTS (SELECT 1 FROM OCUPACION o2");
                        query.AppendLine("             INNER JOIN PERSONA per2 ON o2.IdPersona = per2.IdPersona");
                        query.AppendLine("             WHERE o2.IdRecepcion = r.IdRecepcion AND per2.Documento LIKE @Documento)");
                    }

                    if (IdHabitacion != 0)
                        query.AppendLine(" AND r.IdHabitacion = @IdHabitacion");

                    if (idcategoria != 0)
                        query.AppendLine(" AND d.IdServicio = @idcategoria");

                    if (MontoInicial != 0 && MontoFinal != 0)
                        query.AppendLine(" AND v.Total >= @MontoInicial AND v.Total <= @MontoFinal");

                    if (idusuario != 0)
                        query.AppendLine(" AND d.IdUsuario = @idusuario");

                    // ---- AGRUPACIÓN ----
                    query.AppendLine("GROUP BY v.IdVenta, v.IdRecepcion, d.Total, d.IdUsuario, h.IdHabitacion, h.Numero,");
                    query.AppendLine("         d.IdServicio, s.Nombre, s.Detalle, s.Precio, v.Total, v.Estado, d.FechaCreacion,");
                    query.AppendLine("         u.IdUsuario, perU.Nombre, perU.Apellido");

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.Parameters.AddWithValue("@Estado", estado);
                    cmd.Parameters.AddWithValue("@Documento", "%" + documento + "%");
                    cmd.Parameters.AddWithValue("@IdHabitacion", IdHabitacion);
                    cmd.Parameters.AddWithValue("@FechaEntrada", Convert.ToString(FechaEntradaTexto, new CultureInfo("es-PE")));
                    cmd.Parameters.AddWithValue("@FechaSalida", Convert.ToString(FechaSalidaTexto, new CultureInfo("es-PE")));
                    cmd.Parameters.AddWithValue("@idcategoria", idcategoria);
                    cmd.Parameters.AddWithValue("@MontoInicial", MontoInicial);
                    cmd.Parameters.AddWithValue("@MontoFinal", MontoFinal);
                    cmd.Parameters.AddWithValue("@idusuario", idusuario);
                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Lista.Add(new Venta()
                            {
                                IdVenta = Convert.ToInt32(dr["IdVenta"]),
                                Total = Convert.ToDecimal(dr["Total"]),
                                Estado = dr["Estado"].ToString(),
                                oRecepcion = new Recepcion()
                                {
                                    IdRecepcion = Convert.ToInt32(dr["IdRecepcion"]),
                                    IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                                    oCliente = new Persona()
                                    {
                                        Documento = dr["Documentos"].ToString(),
                                        Nombre = dr["NombreCompleto"].ToString()
                                    },
                                    oHabitacion = new Habitacion()
                                    {
                                        IdHabitacion = Convert.ToInt32(dr["IdHabitacion"]),
                                        Numero = dr["Numero"].ToString()
                                    },
                                    oUsuario = new Usuario()
                                    {
                                        IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                                        User = dr["NombreUsuario"].ToString()
                                    }
                                },
                                oDetalleVent = new DetalleVenta()
                                {
                                    FechaCreacionTexto = dr["FechaCreacionTexto"].ToString(),
                                    oServicio = new Servicio()
                                    {
                                        IdServicio = Convert.ToInt32(dr["IdServicio"]),
                                        Nombre = dr["NombreServicio"].ToString(),
                                        Detalle = dr["Detalle"].ToString(),
                                        Precio = Convert.ToDecimal(dr["Precio"])
                                    }
                                }
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    Lista = new List<Venta>();
                }
            }
            return Lista;
        }


        public List<Penalidad> ListarPenalidad(int IdHabitacion, string FechaEntradaTexto, string FechaSalidaTexto,
                                       int idusuario, string documento, decimal MontoInicial,
                                       decimal MontoFinal, int idpiso)
        {
            List<Penalidad> Lista = new List<Penalidad>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder query = new StringBuilder();

                    query.AppendLine("SELECT ");
                    query.AppendLine("    p.IdPenalidad,");
                    query.AppendLine("    p.IdRecepcion,");
                    query.AppendLine("    ps.IdPiso,");
                    query.AppendLine("    ps.Descripcion AS DesPiso,");
                    query.AppendLine("    STRING_AGG(per.Documento, ', ') AS Documentos,");
                    query.AppendLine("    STRING_AGG(per.Nombre + ' ' + per.Apellido, ', ') AS Nombres,");
                    query.AppendLine("    perU.Nombre + ' ' + perU.Apellido AS UsuarioNombre,");
                    query.AppendLine("    h.IdHabitacion,");
                    query.AppendLine("    h.Numero,");
                    query.AppendLine("    p.Costo,");
                    query.AppendLine("    p.Observacion,");
                    query.AppendLine("    p.IdUsuario,");
                    query.AppendLine("    CONVERT(VARCHAR(10), p.Fecha, 103) AS FechaCreacionTexto");
                    query.AppendLine("FROM PENALIDAD p");
                    query.AppendLine("INNER JOIN RECEPCION r ON p.IdRecepcion = r.IdRecepcion");
                    query.AppendLine("INNER JOIN HABITACION h ON r.IdHabitacion = h.IdHabitacion");
                    query.AppendLine("INNER JOIN PISO ps ON ps.IdPiso = h.IdPiso");
                    query.AppendLine("INNER JOIN USUARIO u ON p.IdUsuario = u.IdUsuario");
                    query.AppendLine("INNER JOIN PERSONA perU ON u.IdPersona = perU.IdPersona"); // usuario -> persona (nombre del usuario)
                    query.AppendLine("INNER JOIN OCUPACION o ON o.IdRecepcion = r.IdRecepcion");
                    query.AppendLine("INNER JOIN PERSONA per ON per.IdPersona = o.IdPersona");
                    query.AppendLine("WHERE p.FechaBorrado IS NULL");
                    query.AppendLine("  AND r.FechaBorrado IS NULL");
                    query.AppendLine("  AND o.FechaBorrado IS NULL");
                    query.AppendLine("  AND per.FechaBorrado IS NULL");
                    query.AppendLine("  AND CAST(p.Fecha AS DATE) BETWEEN CAST(@FechaEntrada AS DATE) AND CAST(@FechaSalida AS DATE)");

                    // filtro por documento: incluir la recepción si AL MENOS UN ocupante coincide
                    if (!string.IsNullOrEmpty(documento))
                    {
                        query.AppendLine(" AND EXISTS (");
                        query.AppendLine("     SELECT 1 FROM OCUPACION o2");
                        query.AppendLine("     INNER JOIN PERSONA per2 ON o2.IdPersona = per2.IdPersona");
                        query.AppendLine("     WHERE o2.IdRecepcion = r.IdRecepcion");
                        query.AppendLine("       AND per2.Documento LIKE @Documento");
                        query.AppendLine(" )");
                    }

                    if (IdHabitacion != 0)
                        query.AppendLine(" AND r.IdHabitacion = @IdHabitacion");

                    if (idpiso != 0)
                        query.AppendLine(" AND ps.IdPiso = @idpiso");

                    if (MontoInicial != 0 && MontoFinal != 0)
                        query.AppendLine(" AND p.Costo BETWEEN @MontoInicial AND @MontoFinal");

                    if (idusuario != 0)
                        query.AppendLine(" AND p.IdUsuario = @idusuario");

                    // Agrupar para usar STRING_AGG
                    query.AppendLine("GROUP BY ");
                    query.AppendLine("    p.IdPenalidad, p.IdRecepcion, ps.IdPiso, ps.Descripcion,");
                    query.AppendLine("    perU.Nombre, perU.Apellido,");
                    query.AppendLine("    h.IdHabitacion, h.Numero, p.Costo, p.Observacion, p.IdUsuario, p.Fecha");

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);

                    // parámetros
                    cmd.Parameters.AddWithValue("@Documento", string.IsNullOrEmpty(documento) ? "" : "%" + documento + "%");
                    cmd.Parameters.AddWithValue("@IdHabitacion", IdHabitacion);
                    cmd.Parameters.AddWithValue("@FechaEntrada", Convert.ToString(FechaEntradaTexto, new CultureInfo("es-PE")));
                    cmd.Parameters.AddWithValue("@FechaSalida", Convert.ToString(FechaSalidaTexto, new CultureInfo("es-PE")));
                    cmd.Parameters.AddWithValue("@idpiso", idpiso);
                    cmd.Parameters.AddWithValue("@MontoInicial", MontoInicial);
                    cmd.Parameters.AddWithValue("@MontoFinal", MontoFinal);
                    cmd.Parameters.AddWithValue("@idusuario", idusuario);
                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Lista.Add(new Penalidad()
                            {
                                IdPenalidad = Convert.ToInt32(dr["IdPenalidad"]),
                                IdUsuario = dr["IdUsuario"] != DBNull.Value ? Convert.ToInt32(dr["IdUsuario"]) : 0,
                                Costo = dr["Costo"] != DBNull.Value ? Convert.ToDecimal(dr["Costo"]) : 0,
                                Observacion = dr["Observacion"].ToString(),
                                FechaCreacionTexto = dr["FechaCreacionTexto"].ToString(),

                                oRecepcion = new Recepcion()
                                {
                                    IdRecepcion = Convert.ToInt32(dr["IdRecepcion"]),
                                    oCliente = new Persona()
                                    {
                                        Documento = dr["Documentos"] != DBNull.Value ? dr["Documentos"].ToString() : "",
                                        Nombre = dr["Nombres"] != DBNull.Value ? dr["Nombres"].ToString() : ""
                                    },
                                    oHabitacion = new Habitacion()
                                    {
                                        IdHabitacion = dr["IdHabitacion"] != DBNull.Value ? Convert.ToInt32(dr["IdHabitacion"]) : 0,
                                        Numero = dr["Numero"].ToString(),
                                    },
                                    oUsuario = new Usuario()
                                    {
                                        // mantiene IdUsuario si lo necesitas
                                        IdUsuario = dr["IdUsuario"] != DBNull.Value ? Convert.ToInt32(dr["IdUsuario"]) : 0,
                                        User = dr["UsuarioNombre"] != DBNull.Value ? dr["UsuarioNombre"].ToString() : ""
                                    }
                                }
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    Lista = new List<Penalidad>();
                    // opcional: loggear ex.Message
                }
            }
            return Lista;
        }




        public List<Recepcion> ListarCaja(string FechaEntradaTexto, string FechaSalidaTexto)
        {
            List<Recepcion> Lista = new List<Recepcion>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {

                    StringBuilder query = new StringBuilder();
                    query.AppendLine("select r.IdRecepcion, r.Personas, h.Precio, r.IdCliente ,p.Usuario,h.IdHabitacion,h.Numero,h.Detalle,ps.Descripcion[DesPiso],c.Descripcion[DesCategoria],");
                    query.AppendLine(" p.TipoDocumento, p.Documento, p.Nombre, p.Apellido, CONVERT(VARCHAR(10), p.FechaNacimiento, 103)  ");
                    query.AppendLine(" AS FechaNacimientoTexto, p.EstadoCivil, p.Procedencia, p.Extension, p.Nacionalidad, ");
                    query.AppendLine("convert(VARCHAR(5), r.HoraEntrada, 108) AS HoraEntradaTexto, convert(char(10), r.FechaEntrada, 103)[FechaEntrada], convert(char(10), r.FechaSalidaConfirmacion, 103)[FechaSalidaConfirmacion],convert(char(10), r.FechaSalida, 103)[FechaSalida],r.PrecioInicial,r.Adelanto,r.PrecioRestante,r.Observacion,r.Estado");
                    query.AppendLine("from RECEPCION r ");
                    query.AppendLine("inner join persona p on p.IdPersona = r.IdCliente");
                    query.AppendLine("inner join HABITACION h on h.IdHabitacion = r.IdHabitacion");
                    query.AppendLine("inner join PISO ps on ps.IdPiso = h.IdPiso");
                    query.AppendLine("inner join CATEGORIA c on c.IdCategoria = h.IdCategoria");
                    query.AppendLine(" WHERE r.FechaBorrado IS NULL ");

                    query.AppendLine(" AND r.FechaEntrada BETWEEN @FechaEntrada AND @FechaSalida");
                    //query.AppendLine(" AND r.FechaSalidaConfirmacion BETWEEN @FechaEntrada AND @FechaSalida");

                    //condiciones de filtrado

                    //if (estado != 2)  //filtrar por estado
                    //{
                    //    query.AppendLine(" and r.Estado = @Estado ");
                    //}
                    

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    //cmd.Parameters.AddWithValue("@HoraInicio", HoraInicio);
                    //cmd.Parameters.AddWithValue("@HoraFin", HoraFin);

                    cmd.Parameters.AddWithValue("@FechaEntrada", Convert.ToString(FechaEntradaTexto, new CultureInfo("es-PE")));
                    cmd.Parameters.AddWithValue("@FechaSalida", Convert.ToString(FechaSalidaTexto, new CultureInfo("es-PE")));

                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Lista.Add(new Recepcion()
                            {
                                IdRecepcion = Convert.ToInt32(dr["IdRecepcion"]),
                                FechaEntradaTexto = dr["FechaEntrada"].ToString(),
                                FechaSalidaTexto = dr["FechaSalida"].ToString(),
                                FechaSalidaConfirmacionTexto = dr["FechaSalidaConfirmacion"].ToString(),

                                //       PrecioIncialTexto = dr["PrecioInicial"].ToString(),
                                PrecioInicial = Convert.ToDecimal(dr["PrecioInicial"].ToString()),

                                Adelanto = Convert.ToDecimal(dr["Adelanto"].ToString()),

                                //    PrecioRestante = Convert.ToDecimal(dr["PrecioRestante"].ToString(), new CultureInfo("es-PE")),
                                PrecioRestante = Convert.ToDecimal(dr["PrecioRestante"].ToString()),

                                Observacion = dr["Observacion"].ToString(),
                                Estado = Convert.ToBoolean(dr["Estado"]),
                                Personas = dr["Personas"] != DBNull.Value ? Convert.ToInt32(dr["Personas"]) : 0,

                                //HoraEntrada = Convert.ToDateTime(dr["HoraEntrada"].ToString()),
                                HoraEntradaTexto = dr["HoraEntradaTexto"].ToString(),

                                //TotalPagadoTexto = dr["TotalPagado"].ToString(),
                                //FechaEntradaTexto = dr["FechaEntradaTexto"].ToString(),
                                //FechaSalidaConfirmacionTexto = dr["FechaSalidaConfirmacionTexto"].ToString(),
                                //TotalPagado = Convert.ToInt32(dr["TotalPagado"]),
                                //Observacion = dr["ObservacionRecepcion"].ToString(),
                                //Personas = Convert.ToInt32(dr["Personas"]),
                                //HoraEntradaTexto = dr["HoraEntradaTexto"].ToString(),

                                oCliente = new Persona()
                                {
                                    IdPersona = Convert.ToInt32(dr["IdCliente"]),
                                    TipoDocumento = dr["TipoDocumento"].ToString(),
                                    Documento = dr["Documento"].ToString(),
                                    Nombre = dr["Nombre"].ToString(),
                                    Apellido = dr["Apellido"].ToString(),
                                    FechaNacimientoTexto = dr["FechaNacimientoTexto"].ToString(),
                                    EstadoCivil = dr["EstadoCivil"].ToString(),
                                    Procedencia = dr["Procedencia"].ToString(),
                                    Extension = dr["Extension"].ToString(),
                                    Nacionalidad = dr["Nacionalidad"].ToString(),

                                    User = dr["Usuario"].ToString(),

                                },
                                oHabitacion = new Habitacion()
                                {
                                    IdHabitacion = Convert.ToInt32(dr["IdHabitacion"]),
                                    Numero = dr["Numero"].ToString(),
                                    Detalle = dr["Detalle"].ToString(),
                                    oPiso = new Piso() { Descripcion = dr["DesPiso"].ToString() },
                                    oCategoria = new Categoria() { Descripcion = dr["DesCategoria"].ToString() },
                                    Precio = Convert.ToDecimal(dr["Precio"].ToString()),
                                }

                            });
                        }
                    }

                }
                catch (Exception ex)
                {
                    Lista = new List<Recepcion>();
                }
            }
            return Lista;
        }



        public List<Reserva> ListarReservacion(int estado, string documento, int IdHabitacion, string FechaEntradaTexto, string FechaSalidaTexto,
                                       int idpiso, int idcategoria, int idusuario)
        {
            List<Reserva> Lista = new List<Reserva>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try

                {

                    StringBuilder query = new StringBuilder();


                    query.AppendLine(" select r.IdReserva, r.IdPersona, p.Documento, r.Precio, r.Personas, p.Nombre, p.Apellido, r.IdHabitacion,h.IdEstadoHabitacion, h.IdPiso, s.Descripcion ,h.Numero, h.Detalle, c.Descripcion, r.Adelanto, r.EstadoReserva, r.Observacion,r.IdUsuario, ");
                    query.AppendLine("  convert(char(10), r.FechaReserva, 103)[FechaReserva],convert(char(10), r.FechaEntrada, 103)[FechaEntrada] ,convert(char(10), r.FechaSalida, 103)[FechaSalida] , convert(char(10), r.FechaReserva, 103)[FechaReserva] ");
                    query.AppendLine(" from RESERVA r, PERSONA p, HABITACION h, PISO s, CATEGORIA c ");
                    query.AppendLine("  where r.IdPersona = p.IdPersona and h.IdPiso = s.IdPiso and h.IdCategoria = c.IdCategoria and r.IdHabitacion = h.IdHabitacion and r.FechaBorrado IS NULL ");

                    query.AppendLine("AND CAST(r.FechaReserva AS DATE) BETWEEN CAST(@FechaInicio AS DATE) AND CAST(@FechaFin AS DATE)");
                    //query.AppendLine(" AND r.FechaSalidaConfirmacion BETWEEN @FechaEntrada AND @FechaSalida");

                    //condiciones de filtrado

                    if (estado != 0)  //filtrar por estado  estoy usando estado 1 activo y 2 no activo
                    {
                        query.AppendLine(" and r.EstadoReserva = @Estado ");
                    }
                    if (!string.IsNullOrEmpty(documento)) //filtrar por documento
                    {
                        query.AppendLine(" and p.Documento LIKE @Documento ");
                    }
                    if (IdHabitacion != 0) //filtrar por Habitacion
                    {
                        query.AppendLine(" and r.IdHabitacion = @IdHabitacion ");
                    }
                    if (idpiso != 0) //filtrar por piso
                    {
                        query.AppendLine(" and h.IdPiso = @idpiso ");
                    }
                    if (idcategoria != 0) //filtrar por categoria
                    {
                        query.AppendLine(" and h.IdCategoria = @idcategoria ");
                    }
                    if (idusuario != 0) //filtrar por documento del usuario
                    {
                        query.AppendLine(" and r.IdUsuario = @idusuario ");
                    }

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.Parameters.AddWithValue("@Estado", estado);
                    cmd.Parameters.AddWithValue("@Documento", documento);
                    cmd.Parameters.AddWithValue("@IdHabitacion", IdHabitacion);
                    //cmd.Parameters.AddWithValue("@Documento", documento + "%");  filtrar por coincidencia
                    cmd.Parameters.AddWithValue("@FechaInicio", Convert.ToString(FechaEntradaTexto, new CultureInfo("es-PE")));
                    cmd.Parameters.AddWithValue("@FechaFin", Convert.ToString(FechaSalidaTexto, new CultureInfo("es-PE")));
                    cmd.Parameters.AddWithValue("@idpiso", idpiso);
                    cmd.Parameters.AddWithValue("@idcategoria", idcategoria);
                    cmd.Parameters.AddWithValue("@idusuario", idusuario);
                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Lista.Add(new Reserva()
                            {

                                IdReserva = Convert.ToInt32(dr["IdReserva"]),
                                EstadoReserva = Convert.ToInt32(dr["EstadoReserva"]),
                                //Personas = dr["Personas"].ToString(),

                                Precio = Convert.ToInt32(dr["Precio"]),
                                Adelanto = Convert.ToInt32(dr["Adelanto"]),

                                PrecioRestante = Convert.ToInt32(dr["Precio"]) - Convert.ToInt32(dr["Adelanto"]),

                                AdelantoTexto = dr["Adelanto"].ToString(),
                                Observacion = dr["Observacion"].ToString(),
                                IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                                Personas = Convert.ToInt32(dr["Personas"]),
                                FechaEntradaTexto = dr["FechaEntrada"].ToString(),
                                FechaSalidaTexto = dr["FechaSalida"].ToString(),


                                FechaReservaTexto = dr["FechaReserva"].ToString(),


                                oCliente = new Persona()
                                {
                                    IdPersona = Convert.ToInt32(dr["IdPersona"]),
                                    Nombre = dr["Nombre"].ToString(),
                                    Apellido = dr["Apellido"].ToString(),
                                    Documento = dr["Documento"].ToString(),
                                },

                                oHabitacion = new Habitacion
                                {
                                    IdHabitacion = Convert.ToInt32(dr["IdHabitacion"]),
                                    Numero = dr["Numero"].ToString(),
                                    Detalle = dr["Detalle"].ToString(),

                                    oEstadoHabitacion = new EstadoHabitacion
                                    {
                                        IdEstadoHabitacion = Convert.ToInt32(dr["IdEstadoHabitacion"]),
                                    }
                                }

                            });
                        }
                    }

                }
                catch (Exception ex)
                {
                    Lista = new List<Reserva>();
                }
            }
            return Lista;
        }



        public List<Factura> ListarFactura(int estado, string documento, int IdHabitacion, string FechaEntradaTexto, string FechaSalidaTexto,
                                       int monto, int nit, int idusuario)
        {
            List<Factura> Lista = new List<Factura>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("	SELECT f.IdFactura,f.Estado, f.IdUsuario, f.Total, f.NIT,f.NumeroFactura,f.FechaCreacion, CONVERT(VARCHAR(10), f.FechaCreacion, 103) AS FechaTexto, CONVERT(VARCHAR(5), f.FechaCreacion, 108) AS HoraTexto,  ");
                    query.AppendLine(" f.Observacion AS ObservacionFactura,   ");
                    query.AppendLine("	r.IdRecepcion,CONVERT(VARCHAR(10), r.FechaEntrada, 103) AS FechaEntradatexto,CONVERT(VARCHAR(10), r.FechaSalida, 103) AS FechaSalidaTexto ,r.TotalPagado, ");
                    query.AppendLine("       r.Observacion AS ObservacionRecepcion, CONVERT(VARCHAR(10), r.FechaSalidaConfirmacion, 103) AS FechaSalidaConfirmacionTexto, ");
                    query.AppendLine("  r.Personas,CONVERT(VARCHAR(5), r.HoraEntrada, 108) AS HoraEntradaTexto,h.Numero,h.Detalle,h.Precio,i.Descripcion,p.Documento,p.Nombre ,p.TipoDocumento, ");
                    query.AppendLine("    p.Apellido ,CONVERT(VARCHAR(10), p.FechaNacimiento, 103) AS FechaNacimientoTexto,p.EstadoCivil,p.Procedencia,p.Extension,p.Nacionalidad  ");
                    query.AppendLine("  FROM FACTURA f, RECEPCION r, HABITACION h, PERSONA p, PISO i  ");
                    query.AppendLine("  WHERE f.IdRecepcion = r.IdRecepcion AND r.IdHabitacion = h.IdHabitacion  ");
                    query.AppendLine("   AND r.IdCliente = p.IdPersona AND h.IdPiso = i.IdPiso  AND f.FechaBorrado IS NULL ");

                    query.AppendLine("AND CAST(f.FechaCreacion AS DATE) BETWEEN CAST(@FechaInicio AS DATE) AND CAST(@FechaFin AS DATE)");
                    //query.AppendLine(" AND r.FechaSalidaConfirmacion BETWEEN @FechaEntrada AND @FechaSalida");

                    //condiciones de filtrado

                    if (estado != 2)  //filtrar por estado  estoy usando estado 1 activo y 2 no activo
                    {
                        query.AppendLine(" and f.Estado = @Estado ");
                    }
                    if (!string.IsNullOrEmpty(documento)) //filtrar por documento
                    {
                        query.AppendLine(" and p.Documento LIKE @Documento ");
                    }
                    if (IdHabitacion != 0) //filtrar por Habitacion
                    {
                        query.AppendLine(" and r.IdHabitacion = @IdHabitacion ");
                    }
                    if (monto != -1) //filtrar por monto
                    {
                        query.AppendLine(" and f.Total = @TotalPagado ");
                    }
                    if (nit != 0) //filtrar por nit
                    {
                        query.AppendLine(" and f.NIT = @nit ");
                    }
                    if (idusuario != 0) //filtrar por documento del usuario
                    {
                        query.AppendLine(" and f.IdUsuario = @idusuario ");
                    }


                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.Parameters.AddWithValue("@Estado", estado);
                    cmd.Parameters.AddWithValue("@Documento", documento);
                    cmd.Parameters.AddWithValue("@IdHabitacion", IdHabitacion);
                    //cmd.Parameters.AddWithValue("@Documento", documento + "%");  filtrar por coincidencia
                    cmd.Parameters.AddWithValue("@FechaInicio", Convert.ToString(FechaEntradaTexto, new CultureInfo("es-PE")));
                    cmd.Parameters.AddWithValue("@FechaFin", Convert.ToString(FechaSalidaTexto, new CultureInfo("es-PE")));
                    cmd.Parameters.AddWithValue("@TotalPagado", monto);
                    cmd.Parameters.AddWithValue("@nit", nit);
                    cmd.Parameters.AddWithValue("@idusuario", idusuario);
                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Lista.Add(new Factura()
                            {
                                IdFactura = Convert.ToInt32(dr["IdFactura"]),
                                NumeroFactura = Convert.ToInt32(dr["NumeroFactura"]),
                                Fecha = dr["FechaTexto"].ToString(),
                                Hora = dr["HoraTexto"].ToString(),
                                nit = dr["NIT"] == DBNull.Value ? 0 : Convert.ToInt32(dr["NIT"]),
                                Estado = dr["Estado"] == DBNull.Value ? 0 : Convert.ToInt32(dr["Estado"]),
                                Observacion = dr["ObservacionFactura"].ToString(),
                                Total = Convert.ToDecimal(dr["Total"]),

                                oRecepcion = new Recepcion()
                                {
                                    IdRecepcion = Convert.ToInt32(dr["IdRecepcion"]),
                                    TotalPagadoTexto = dr["TotalPagado"].ToString(),
                                    FechaEntradaTexto = dr["FechaEntradaTexto"].ToString(),
                                    FechaSalidaTexto = dr["FechaSalidaTexto"].ToString(),
                                    FechaSalidaConfirmacionTexto = dr["FechaSalidaConfirmacionTexto"].ToString(),
                                    TotalPagado = dr["TotalPagado"] == DBNull.Value ? 0 : Convert.ToInt32(dr["TotalPagado"]),
                                    Observacion = dr["ObservacionRecepcion"].ToString(),
                                    Personas = dr["Personas"] == DBNull.Value ? 0 : Convert.ToInt32(dr["Personas"]),
                                    HoraEntradaTexto = dr["HoraEntradaTexto"].ToString(),

                                    oCliente = new Persona()
                                    {
                                        TipoDocumento = dr["TipoDocumento"].ToString(),
                                        Nombre = dr["Nombre"].ToString(),
                                        Apellido = dr["Apellido"].ToString(),
                                        Documento = dr["Documento"].ToString(),
                                        FechaNacimientoTexto = dr["FechaNacimientoTexto"].ToString(),
                                        EstadoCivil = dr["EstadoCivil"].ToString(),
                                        Procedencia = dr["Procedencia"].ToString(),
                                        Extension = dr["Extension"].ToString(),
                                        Nacionalidad = dr["Nacionalidad"].ToString()
                                    },

                                    oHabitacion = new Habitacion()
                                    {
                                        Numero = dr["Numero"].ToString(),
                                        Detalle = dr["Detalle"].ToString(),
                                        Precio = dr["Precio"] == DBNull.Value ? 0 : Convert.ToInt32(dr["Precio"]),
                                        oPiso = new Piso()
                                        {
                                            Descripcion = dr["Descripcion"].ToString()
                                        }
                                    }
                                }
                            });
                        }
                    }

                }
                catch (Exception ex)
                {
                    Lista = new List<Factura>();
                }
            }
            return Lista;
        }


    }
}