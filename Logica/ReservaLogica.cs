using ProyectoHotel.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;

namespace ProyectoHotel.Logica
{
    public class ReservaLogica
    {
        private static ReservaLogica instancia = null;

        public ReservaLogica()
        {

        }

        public static ReservaLogica Instancia
        {
            get
            {
                if (instancia == null)
                {
                    instancia = new ReservaLogica();
                }

                return instancia;
            }
        }


        public List<Reserva> Listar()
        {
            List<Reserva> Lista = new List<Reserva>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try

                {

                    StringBuilder query = new StringBuilder();

                    //query.AppendLine("select r.IdRecepcion, r.Personas, h.Precio, r.IdCliente ,p.Nombre,p.Apellido,p.Documento,p.Usuario,h.IdHabitacion,h.Numero,h.Detalle,ps.Descripcion[DesPiso],c.Descripcion[DesCategoria],");
                    //query.AppendLine("convert(char(10), r.FechaEntrada, 103)[FechaEntrada], convert(char(10), r.FechaSalidaConfirmacion, 103)[FechaSalidaConfirmacion],convert(char(10), r.FechaSalida, 103)[FechaSalida],r.PrecioInicial,r.Adelanto,r.PrecioRestante,r.Observacion,r.Estado");
                    //query.AppendLine("from RECEPCION r");
                    //query.AppendLine("inner join persona p on p.IdPersona = r.IdCliente");
                    //query.AppendLine("inner join HABITACION h on h.IdHabitacion = r.IdHabitacion");
                    //query.AppendLine("inner join PISO ps on ps.IdPiso = h.IdPiso");
                    //query.AppendLine("inner join CATEGORIA c on c.IdCategoria = h.IdCategoria");

                    query.AppendLine("select r.IdReserva, r.IdPersona, r.Precio, r.Personas, p.Nombre, p.Apellido, p.Documento , r.IdHabitacion,h.IdEstadoHabitacion ,h.Numero, h.Detalle, r.Adelanto, r.EstadoReserva, r.Observacion,r.IdUsuario,");
                    query.AppendLine("convert(char(10), r.FechaReserva, 103)[FechaReserva],convert(char(10), r.FechaEntrada, 103)[FechaEntrada] ,convert(char(10), r.FechaSalida, 103)[FechaSalida]");
                    query.AppendLine("from RESERVA r, PERSONA p, HABITACION h ");
                    query.AppendLine("where r.IdPersona = p.IdPersona and r.IdHabitacion = h.IdHabitacion and r.FechaBorrado IS NULL");


                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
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
                                        Documento = dr["Documento"].ToString()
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

                                //       IdRecepcion = Convert.ToInt32(dr["IdRecepcion"]),
                                //       oCliente = new Persona() {
                                //           IdPersona = Convert.ToInt32(dr["IdCliente"]),
                                //           Nombre = dr["Nombre"].ToString(),
                                //           Apellido = dr["Apellido"].ToString(),
                                //           Documento = dr["Documento"].ToString(),
                                //           User = dr["Usuario"].ToString(),
                                //       },
                                //       oHabitacion = new Habitacion() {
                                //           IdHabitacion = Convert.ToInt32(dr["IdHabitacion"]),
                                //           Numero = dr["Numero"].ToString(),
                                //           Detalle = dr["Detalle"].ToString(),
                                //           oPiso = new Piso() { Descripcion = dr["DesPiso"].ToString() },
                                //           oCategoria = new Categoria() { Descripcion = dr["DesCategoria"].ToString() },
                                //           Precio = Convert.ToDecimal(dr["Precio"].ToString()),
                                //       },
                                //       FechaEntradaTexto = dr["FechaEntrada"].ToString(),
                                //       FechaSalidaTexto = dr["FechaSalida"].ToString(),
                                //       //FechaSalidaConfirmacionTexto = dr["FechaSalida"].ToString(),

                                ////       PrecioIncialTexto = dr["PrecioInicial"].ToString(),
                                //       PrecioInicial = Convert.ToDecimal(dr["PrecioInicial"].ToString()),

                                //       Adelanto = Convert.ToDecimal(dr["Adelanto"].ToString()),

                                //   //    PrecioRestante = Convert.ToDecimal(dr["PrecioRestante"].ToString(), new CultureInfo("es-PE")),
                                //       PrecioRestante = Convert.ToDecimal(dr["PrecioRestante"].ToString()),

                                //       Observacion = dr["Observacion"].ToString(),
                                //       Estado = Convert.ToBoolean(dr["Estado"]),
                                //       Personas = dr["Personas"] != DBNull.Value ? Convert.ToInt32(dr["Personas"]) : 0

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



        public List<Habitacion> ListarDisponibilidad(Reserva objeto)
        {
            List<Habitacion> Lista = new List<Habitacion>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT h.IdHabitacion, h.Numero, h.Detalle, h.Precio,");
                    query.AppendLine("       p.IdPiso, p.Descripcion AS DescripcionPiso,");
                    query.AppendLine("       c.IdCategoria, c.Descripcion AS DescripcionCategoria,");
                    query.AppendLine("       h.Estado, eh.IdEstadoHabitacion, eh.Descripcion AS DescripcionEstadoHabitacion");
                    query.AppendLine("FROM habitacion h");
                    query.AppendLine("INNER JOIN PISO p ON p.IdPiso = h.IdPiso");
                    query.AppendLine("INNER JOIN CATEGORIA c ON c.IdCategoria = h.IdCategoria");
                    query.AppendLine("INNER JOIN ESTADO_HABITACION eh ON eh.IdEstadoHabitacion = h.IdEstadoHabitacion");
                    query.AppendLine("WHERE h.FechaBorrado IS NULL");

                    // Verificar que NO exista una reserva solapada
                    query.AppendLine("  AND NOT EXISTS (");
                    query.AppendLine("      SELECT 1 FROM RESERVA r");
                    query.AppendLine("      WHERE r.IdHabitacion = h.IdHabitacion");
                    query.AppendLine("        AND r.EstadoReserva = 1");
                    query.AppendLine("        AND r.FechaBorrado IS NULL");
                    query.AppendLine("        AND r.FechaEntrada <= @FechaSalida");
                    query.AppendLine("        AND r.FechaSalida >= @FechaEntrada");
                    query.AppendLine("  )");

                    // Verificar que NO exista una recepción solapada
                    query.AppendLine("  AND NOT EXISTS (");
                    query.AppendLine("      SELECT 1 FROM RECEPCION rc");
                    query.AppendLine("      WHERE rc.IdHabitacion = h.IdHabitacion");
                    query.AppendLine("        AND rc.Estado = 1");
                    query.AppendLine("        AND rc.FechaBorrado IS NULL");
                    query.AppendLine("        AND rc.FechaEntrada <= @FechaSalida");
                    query.AppendLine("        AND rc.FechaSalida >= @FechaEntrada");
                    query.AppendLine("  );");


                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.Add("@FechaEntrada", SqlDbType.Date).Value = objeto.FechaEntrada;
                    cmd.Parameters.Add("@FechaSalida", SqlDbType.Date).Value = objeto.FechaSalida;
                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Lista.Add(new Habitacion()
                            {
                                IdHabitacion = Convert.ToInt32(dr["IdHabitacion"]),
                                Numero = dr["Numero"].ToString(),
                                Detalle = dr["Detalle"].ToString(),
                                Precio = Convert.ToDecimal(dr["Precio"].ToString()),   // el model habitacion
                                oPiso = new Piso() { IdPiso = Convert.ToInt32(dr["IdPiso"]), Descripcion = dr["DescripcionPiso"].ToString() },
                                oCategoria = new Categoria() { IdCategoria = Convert.ToInt32(dr["IdCategoria"]), Descripcion = dr["DescripcionCategoria"].ToString() },
                                oEstadoHabitacion = new EstadoHabitacion()
                                {
                                    IdEstadoHabitacion = Convert.ToInt32(dr["IdEstadoHabitacion"]),
                                    Descripcion = dr["DescripcionEstadoHabitacion"].ToString()
                                                                   ,
                                    Estado = Convert.ToBoolean(dr["Estado"])
                                },

                                //FechaEntradaTexto = dr["Numero"].ToString(),
                                //FechaSalidaTexto = dr["Numero"].ToString(),

                                Estado = Convert.ToBoolean(dr["Estado"])
                            });
                        }
                    }

                }
                catch (Exception ex)
                {
                    Lista = new List<Habitacion>();
                }
            }
            return Lista;
        }


        public bool ModificarReserva(Reserva objeto)
        {
            bool respuesta = false;
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("UPDATE RESERVA SET ");

                    query.AppendLine("Adelanto = @Adelanto, ");
                    query.AppendLine("Observacion = @Observacion, ");
                    query.AppendLine("Personas = @Personas, ");
                    query.AppendLine("EstadoReserva = @EstadoReserva ");

                    query.AppendLine("WHERE IdReserva = @IdReserva");

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);

                    cmd.Parameters.AddWithValue("@IdReserva", objeto.IdReserva);

                    cmd.Parameters.AddWithValue("@Adelanto", objeto.Adelanto);
                    cmd.Parameters.AddWithValue("@Observacion", objeto.Observacion + "");
                    cmd.Parameters.AddWithValue("@Personas", objeto.Personas);
                    cmd.Parameters.AddWithValue("@EstadoReserva", objeto.EstadoReserva);


                    cmd.CommandType = CommandType.Text;
                    oConexion.Open();
                    int filasAfectadas = cmd.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        respuesta = true;
                    }
                }
                catch (Exception ex)
                {
                    respuesta = false;
                }
            }
            return respuesta;
        }


        public bool eliminarReserva(int id)
        {
            bool respuesta = true;
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(" UPDATE RESERVA SET FechaBorrado = GETDATE(), EstadoReserva = 2 WHERE IdReserva = @id ", oConexion);
                    // la otra alternativa mejorada   SqlCommand cmd = new SqlCommand(" UPDATE RESERVA SET FechaBorrado = GETDATE() WHERE IdReserva = @id AND Estado = 0", oConexion);

                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();

                    int filasAfectadas = cmd.ExecuteNonQuery();

                    // Si no afectó filas, significa que no estaba en Estado = 0
                    respuesta = filasAfectadas > 0;
                }
                catch (Exception ex)
                {
                    respuesta = false;
                }
            }
            return respuesta;
        }




        public List<Recepcion> verificarDisponibilidadHabitacion(Recepcion objeto)
        {
            List<Recepcion> Lista = new List<Recepcion>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {

                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT IdReserva, IdHabitacion, FechaEntrada, FechaSalida");
                    query.AppendLine("FROM RESERVA");
                    query.AppendLine("WHERE EstadoReserva = 1");
                    query.AppendLine("AND IdHabitacion = @IdHabitacion  AND FechaBorrado IS NULL");
                    query.AppendLine("AND (");
                    query.AppendLine("    FechaEntrada <= @FechaSalida");
                    query.AppendLine("    AND FechaSalida >= @FechaEntrada )");


                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@IdHabitacion", objeto.oHabitacion.IdHabitacion);
                    cmd.Parameters.AddWithValue("@FechaEntrada", Convert.ToString(objeto.FechaEntradaTexto, new CultureInfo("es-PE")));
                    cmd.Parameters.AddWithValue("@FechaSalida", Convert.ToString(objeto.FechaSalidaTexto, new CultureInfo("es-PE")));

                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Lista.Add(new Recepcion()
                            {
                                IdReserva = Convert.ToInt32(dr["IdReserva"]),

                                FechaEntradaTexto = dr["FechaEntrada"].ToString(),
                                FechaSalidaTexto = dr["FechaSalida"].ToString(),

                                oHabitacion = new Habitacion
                                {
                                    IdHabitacion = Convert.ToInt32(dr["IdHabitacion"])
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



    }
}