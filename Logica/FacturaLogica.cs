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
    public class FacturaLogica
    {
        private static FacturaLogica instancia = null;

        public FacturaLogica()
        {

        }

        public static FacturaLogica Instancia
        {
            get
            {
                if (instancia == null)
                {
                    instancia = new FacturaLogica();
                }

                return instancia;
            }
        }

        public bool Registrar(Factura objeto)
        {
            bool respuesta = false;
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("INSERT INTO FACTURA(NumeroFactura, IdRecepcion, FechaCreacion, Estado, Observacion, IdUsuario, NIT, Nombre, Total)");
                    query.AppendLine("VALUES(@NumeroFactura, @IdRecepcion, GETDATE(), @Estado, @Observacion, @IdUsuario, @NIT, @Nombre, @Total)");

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.Parameters.AddWithValue("@NumeroFactura", objeto.NumeroFactura);
                    // CORRECCIÓN AQUÍ: Acceder a IdRecepcion a través de oRecepcion
                    cmd.Parameters.AddWithValue("@IdRecepcion", objeto.oRecepcion.IdRecepcion);
                    cmd.Parameters.AddWithValue("@Estado", true); // Ya se establece a true (1) por defecto
                    cmd.Parameters.AddWithValue("@Observacion", string.IsNullOrEmpty(objeto.Observacion) ? (object)DBNull.Value : objeto.Observacion);

                    cmd.Parameters.AddWithValue("@IdUsuario", objeto.IdUsuario);

                    cmd.Parameters.AddWithValue("@NIT", objeto.nit);
                    cmd.Parameters.AddWithValue("@Nombre", objeto.Nombre);
                    cmd.Parameters.AddWithValue("@Total", objeto.Total);
                    
                    //cmd.Parameters.AddWithValue("@IdUsuario", objeto.IdUsuario);

                    cmd.CommandType = CommandType.Text;
                    oConexion.Open();
                    int filasAfectadas = cmd.ExecuteNonQuery(); // Ejecuta la inserción
                    if (filasAfectadas > 0)
                    {
                        respuesta = true;
                    }
                }
                catch (Exception ex)
                {
                    respuesta = false;
                    System.Diagnostics.Debug.WriteLine($"Error al registrar factura: {ex.Message}");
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

        public List<Factura> Listar()
        {
            List<Factura> Lista = new List<Factura>();

            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine(" SELECT ");
                    query.AppendLine("   f.IdFactura, f.Estado,f.Total, f.NIT, f.Nombre, f.NumeroFactura, f.FechaCreacion,");
                    query.AppendLine("   CONVERT(VARCHAR(10), f.FechaCreacion, 103) AS FechaTexto,");
                    query.AppendLine("   CONVERT(VARCHAR(5),  f.FechaCreacion, 108) AS HoraTexto,");
                    query.AppendLine("   f.Observacion AS ObservacionFactura,");
                    query.AppendLine("   r.IdRecepcion,");
                    query.AppendLine("   CONVERT(VARCHAR(10), r.FechaEntrada, 103) AS FechaEntradaTexto,");
                    query.AppendLine("   CONVERT(VARCHAR(10), r.FechaSalida, 103) AS FechaSalidaTexto,");
                    query.AppendLine("   CONVERT(VARCHAR(10), r.FechaSalidaConfirmacion, 103) AS FechaSalidaConfirmacionTexto,");
                    query.AppendLine("   r.TotalPagado, r.Observacion AS ObservacionRecepcion,");
                    query.AppendLine("   r.Personas, CONVERT(VARCHAR(5), r.HoraEntrada, 108) AS HoraEntradaTexto,");
                    query.AppendLine("   h.Numero, h.Detalle, h.Precio, i.Descripcion,");
                    query.AppendLine("   p.Documento, p.TipoDocumento, p.Apellido,");
                    query.AppendLine("   CONVERT(VARCHAR(10), p.FechaNacimiento, 103) AS FechaNacimientoTexto,");
                    query.AppendLine("   p.EstadoCivil, p.Procedencia, p.Extension, p.Nacionalidad");
                    query.AppendLine(" FROM FACTURA f");
                    query.AppendLine(" INNER JOIN RECEPCION r ON f.IdRecepcion = r.IdRecepcion");
                    query.AppendLine(" INNER JOIN HABITACION h ON r.IdHabitacion = h.IdHabitacion");
                    query.AppendLine(" INNER JOIN PERSONA p ON r.IdCliente = p.IdPersona");
                    query.AppendLine(" INNER JOIN PISO i ON h.IdPiso = i.IdPiso");
                    query.AppendLine(" WHERE f.FechaBorrado IS NULL");

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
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
                                Total = Convert.ToDecimal(dr["Total"]),
                                Fecha = dr["FechaTexto"].ToString(),
                                Hora = dr["HoraTexto"].ToString(),
                                Nombre = dr["Nombre"].ToString(),
                                nit = dr["NIT"] == DBNull.Value ? 0 : Convert.ToInt32(dr["NIT"]),
                                Estado = dr["Estado"] == DBNull.Value ? 0 : Convert.ToInt32(dr["Estado"]),
                                Observacion = dr["ObservacionFactura"].ToString(),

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
                                        //Nombre = dr["Nombre"].ToString(),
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
                    // ✅ No ocultes el error; lánzalo o regístralo para depurar
                    throw new Exception("Error en FacturaLogica.Listar: " + ex.Message, ex);
                }
            }

            return Lista;
        }



        public Factura ObtenerUltimosDatosFactura(int IdRecepcion)
        {
            Factura factura = new Factura();

            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT ");
                    query.AppendLine("    (SELECT TOP 1 NumeroFactura ");
                    query.AppendLine("     FROM FACTURA ");

                    //query.AppendLine("     WHERE IdRecepcion = @IdRecepcion ");   //


                    query.AppendLine("     ORDER BY NumeroFactura DESC) AS NumeroFacturas");

                    //query.AppendLine("    ,(SELECT TOP 1 IdFactura ");   //
                    //query.AppendLine("     FROM FACTURA ");   //
                    //query.AppendLine("     ORDER BY IdFactura DESC) AS IdFacturas;");//

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.Parameters.AddWithValue("@IdRecepcion", IdRecepcion);
                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            factura.NumeroFactura = Convert.ToInt32(dr["NumeroFacturas"]);
                            //factura.IdFactura = Convert.ToInt32(dr["IdFacturas"]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error al obtener datos de factura: {ex.Message}");
                }
            }

            return factura;
        }


        public bool Eliminar(int id)
        {
            bool respuesta = true;
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("delete from Habitacion where idHabitacion = @id", oConexion);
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

        // faltan cosas que aumentar
        public bool ModificarFactura(Factura objeto)
        {
            bool respuesta = true;
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(" UPDATE FACTURA SET Observacion = @Observacion, Estado = @Estado WHERE IdFactura = @id ", oConexion);
                    // la otra alternativa mejorada   SqlCommand cmd = new SqlCommand(" UPDATE RESERVA SET FechaBorrado = GETDATE() WHERE IdReserva = @id AND Estado = 0", oConexion);

                    cmd.Parameters.AddWithValue("@id", objeto.IdFactura);
                    cmd.Parameters.AddWithValue("@Observacion", objeto.Observacion + " ");
                    cmd.Parameters.AddWithValue("@Estado", objeto.Estado);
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


        public bool eliminarFactura(int id)
        {
            bool respuesta = true;
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(" UPDATE FACTURA SET FechaBorrado = GETDATE() WHERE IdFactura = @id ", oConexion);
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


        public List<Persona> ListarPersonasPorRecepcion(int idRecepcion)
        {
            List<Persona> lista = new List<Persona>();

            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT p.IdPersona, p.TipoDocumento, p.Documento, p.Nombre, p.Apellido, p.Nacionalidad ");
                    query.AppendLine("FROM OCUPACION o ");
                    query.AppendLine("INNER JOIN PERSONA p ON o.IdPersona = p.IdPersona ");
                    query.AppendLine("WHERE o.IdRecepcion = @IdRecepcion ");
                    query.AppendLine("AND o.FechaBorrado IS NULL  AND  p.FechaBorrado IS NULL");

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@IdRecepcion", idRecepcion);

                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Persona()
                            {
                                IdPersona = Convert.ToInt32(dr["IdPersona"]),
                                TipoDocumento = dr["TipoDocumento"].ToString(),
                                Documento = dr["Documento"].ToString(),
                                Nombre = dr["Nombre"].ToString(),
                                Apellido = dr["Apellido"].ToString(),
                                Nacionalidad = dr["Nacionalidad"].ToString()
                            });
                        }
                    }
                }
                catch
                {
                    lista = new List<Persona>();
                }
            }
            return lista;
        }



    }
}