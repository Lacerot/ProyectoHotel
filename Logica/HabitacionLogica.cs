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
    public class HabitacionLogica
    {
        private static HabitacionLogica instancia = null;

        public HabitacionLogica()
        {

        }

        public static HabitacionLogica Instancia
        {
            get
            {
                if (instancia == null)
                {
                    instancia = new HabitacionLogica();
                }

                return instancia;
            }
        }

        public bool Registrar(Habitacion oHabitacion)
        {
            bool respuesta = true;
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("sp_RegistrarHabitacion", oConexion);
                    cmd.Parameters.AddWithValue("Numero", oHabitacion.Numero);
                    cmd.Parameters.AddWithValue("Detalle", oHabitacion.Detalle);
                    cmd.Parameters.AddWithValue("Precio", Convert.ToDecimal(oHabitacion.PrecioTexto, new CultureInfo("es-PE")));
                    cmd.Parameters.AddWithValue("IdPiso", oHabitacion.oPiso.IdPiso);
                    cmd.Parameters.AddWithValue("IdCategoria", oHabitacion.oCategoria.IdCategoria);
                    cmd.Parameters.Add("Resultado", SqlDbType.Bit).Direction = ParameterDirection.Output;
                    cmd.CommandType = CommandType.StoredProcedure;

                    oConexion.Open();

                    cmd.ExecuteNonQuery();

                    respuesta = Convert.ToBoolean(cmd.Parameters["Resultado"].Value);

                }
                catch (Exception ex)
                {
                    respuesta = false;
                }
            }
            return respuesta;
        }

        public bool Modificar(Habitacion oHabitacion)
        {
            bool respuesta = true;
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("sp_ModificarHabitacion", oConexion);
                    cmd.Parameters.AddWithValue("IdHabitacion", oHabitacion.IdHabitacion);
                    cmd.Parameters.AddWithValue("Numero", oHabitacion.Numero);
                    cmd.Parameters.AddWithValue("Detalle", oHabitacion.Detalle);
                    cmd.Parameters.AddWithValue("Precio", Convert.ToDecimal(oHabitacion.PrecioTexto, new CultureInfo("es-PE")));
                    cmd.Parameters.AddWithValue("IdPiso", oHabitacion.oPiso.IdPiso);
                    cmd.Parameters.AddWithValue("IdCategoria", oHabitacion.oCategoria.IdCategoria);
                    cmd.Parameters.AddWithValue("Estado", oHabitacion.Estado);
                    cmd.Parameters.Add("Resultado", SqlDbType.Bit).Direction = ParameterDirection.Output;

                    cmd.CommandType = CommandType.StoredProcedure;

                    oConexion.Open();

                    cmd.ExecuteNonQuery();

                    respuesta = Convert.ToBoolean(cmd.Parameters["Resultado"].Value);

                }
                catch (Exception ex)
                {
                    respuesta = false;
                }

            }

            return respuesta;

        }

        public List<Habitacion> ListarHab()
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
                    query.AppendLine("WHERE h.Estado = 1 AND h.FechaBorrado IS NULL");



                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.CommandType = CommandType.Text;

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

                                FechaEntradaTexto = dr["Numero"].ToString(),
                                FechaSalidaTexto = dr["Numero"].ToString(),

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

        public List<Habitacion> Listar()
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
                    query.AppendLine("  AND NOT EXISTS (");
                    query.AppendLine("      SELECT 1 FROM RESERVA r");
                    query.AppendLine("      WHERE r.IdHabitacion = h.IdHabitacion");
                    query.AppendLine("        AND r.EstadoReserva = 1");
                    query.AppendLine("        AND r.FechaBorrado IS NULL");
                    query.AppendLine("        AND r.FechaEntrada <= CAST(DATEADD(DAY,1,GETDATE()) AS DATE)");
                    query.AppendLine("        AND r.FechaSalida >= CAST(GETDATE() AS DATE)");
                    query.AppendLine("  )");


                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.CommandType = CommandType.Text;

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
                                oCategoria = new Categoria() { IdCategoria = Convert.ToInt32(dr["IdCategoria"]), Descripcion = dr["DescripcionCategoria"].ToString()  },
                                oEstadoHabitacion = new EstadoHabitacion() { IdEstadoHabitacion = Convert.ToInt32(dr["IdEstadoHabitacion"]) , Descripcion = dr["DescripcionEstadoHabitacion"].ToString()
                                                                   ,Estado = Convert.ToBoolean(dr["Estado"])
                                },

                                FechaEntradaTexto = dr["Numero"].ToString(),
                                FechaSalidaTexto = dr["Numero"].ToString(),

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


        public List<Habitacion> ListarRegistroReserva(string fechaentrada, string fechasalida)
        {
            List<Habitacion> Lista = new List<Habitacion>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("select h.IdHabitacion,h.Numero,h.Detalle,h.Precio,p.IdPiso,p.Descripcion[DescripcionPiso],c.IdCategoria,c.Descripcion[DescripcionCategoria],h.Estado,");
                    query.AppendLine("eh.IdEstadoHabitacion,eh.Descripcion[DescripcionEstadoHabitacion]");
                    query.AppendLine("from habitacion h");
                    query.AppendLine("inner join PISO p on p.IdPiso = h.IdPiso");
                    query.AppendLine("inner join CATEGORIA c on c.IdCategoria = h.IdCategoria");
                    query.AppendLine("inner join ESTADO_HABITACION eh on eh.IdEstadoHabitacion = h.IdEstadoHabitacion");

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.CommandType = CommandType.Text;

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

                                FechaEntradaTexto = fechaentrada,
                                FechaSalidaTexto = fechasalida,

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


        public List<Habitacion> ConfirmarReservacion(int idreserva)
        {
            List<Habitacion> Lista = new List<Habitacion>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("select h.IdHabitacion,h.Numero,h.Detalle,h.Precio,p.IdPiso,p.Descripcion[DescripcionPiso],c.IdCategoria,c.Descripcion[DescripcionCategoria],h.Estado,");
                    query.AppendLine("eh.IdEstadoHabitacion,eh.Descripcion[DescripcionEstadoHabitacion]");
                    query.AppendLine("from habitacion h");
                    query.AppendLine("inner join PISO p on p.IdPiso = h.IdPiso");
                    query.AppendLine("inner join CATEGORIA c on c.IdCategoria = h.IdCategoria");
                    query.AppendLine("inner join ESTADO_HABITACION eh on eh.IdEstadoHabitacion = h.IdEstadoHabitacion");

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.CommandType = CommandType.Text;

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


        // este es el listar de prueba
        public List<Habitacion> Listar2() // ¡Importante: SIN parámetros aquí!
        {
            List<Habitacion> Lista = new List<Habitacion>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("select h.IdHabitacion,h.Numero,h.Detalle,h.Precio,p.IdPiso,p.Descripcion[DescripcionPiso],c.IdCategoria,c.Descripcion[DescripcionCategoria],h.Estado,");
                    query.AppendLine("eh.IdEstadoHabitacion,eh.Descripcion[DescripcionEstadoHabitacion]");
                    query.AppendLine("from habitacion h");
                    query.AppendLine("inner join PISO p on p.IdPiso = h.IdPiso");
                    query.AppendLine("inner join CATEGORIA c on c.IdCategoria = h.IdCategoria");
                    query.AppendLine("inner join ESTADO_HABITACION eh on eh.IdEstadoHabitacion = h.IdEstadoHabitacion");

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.CommandType = CommandType.Text;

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
                                Precio = Convert.ToDecimal(dr["Precio"].ToString()),
                                oPiso = new Piso() { IdPiso = Convert.ToInt32(dr["IdPiso"]), Descripcion = dr["DescripcionPiso"].ToString() },
                                oCategoria = new Categoria() { IdCategoria = Convert.ToInt32(dr["IdCategoria"]), Descripcion = dr["DescripcionCategoria"].ToString() },
                                oEstadoHabitacion = new EstadoHabitacion()
                                {
                                    IdEstadoHabitacion = Convert.ToInt32(dr["IdEstadoHabitacion"]),
                                    Descripcion = dr["DescripcionEstadoHabitacion"].ToString(),
                                    Estado = Convert.ToBoolean(dr["Estado"])
                                },
                                Estado = Convert.ToBoolean(dr["Estado"])
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error en HabitacionLogica.Listar: " + ex.Message);
                    Lista = new List<Habitacion>(); // Asegúrate de que devuelve una lista vacía en caso de error
                }
            }
            return Lista;
        }


        public bool Eliminar(int id)
        {
            bool respuesta = true;
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("UPDATE HABITACION  SET FechaBorrado = GETDATE(), Estado = 0  WHERE IdHabitacion = @id", oConexion);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();

                    cmd.ExecuteNonQuery();

                    respuesta = true;

                }
                catch (Exception ex)
                {
                    respuesta = false;
                }

            }

            return respuesta;

        }

        public bool ActualizarEstado(int idhabitacion, int idestadohabitacion)
        {
            bool respuesta = true;
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("update HABITACION set idestadohabitacion = @idestadohabitacion where IdHabitacion = @idhabitacion ", oConexion);
                    cmd.Parameters.AddWithValue("@idhabitacion", idhabitacion);
                    cmd.Parameters.AddWithValue("@idestadohabitacion", idestadohabitacion);
                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();

                    cmd.ExecuteNonQuery();

                    respuesta = true;

                }
                catch (Exception ex)
                {
                    respuesta = false;
                }

            }

            return respuesta;

        }


        public bool EstaLibre(int idHabitacion)
        {
            bool libre = false;

            using (SqlConnection oconexion = new SqlConnection(Conexion.CN))
            {
                SqlCommand cmd = new SqlCommand(@"
            SELECT 1
            FROM HABITACION h
            WHERE h.IdHabitacion = @id
              AND h.IdEstadoHabitacion = 1
              AND NOT EXISTS (
                    SELECT 1
                    FROM RESERVA r
                    WHERE r.IdHabitacion = h.IdHabitacion
                      AND r.EstadoReserva = 1
              );", oconexion);

                cmd.Parameters.AddWithValue("@id", idHabitacion);

                oconexion.Open();
                object result = cmd.ExecuteScalar();
                libre = (result != null);   // true si encontró fila → habitación libre
            }

            return libre;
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


        public bool ExisteYNoBorrada(int idHabitacion)
        {
            bool disponible = false;

            using (SqlConnection oconexion = new SqlConnection(Conexion.CN))
            {
                SqlCommand cmd = new SqlCommand(@"
            SELECT 1
            FROM HABITACION
            WHERE IdHabitacion = @id
              AND FechaBorrado IS NULL;", oconexion);

                cmd.Parameters.AddWithValue("@id", idHabitacion);

                oconexion.Open();
                object result = cmd.ExecuteScalar();
                disponible = (result != null); // true si existe una fila no borrada
            }

            return disponible;
        }

    }
}