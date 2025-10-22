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
    public class RecepcionLogica
    {
        private static RecepcionLogica instancia = null;

        public RecepcionLogica()
        {

        }

        public static RecepcionLogica Instancia
        {
            get
            {
                if (instancia == null)
                {
                    instancia = new RecepcionLogica();
                }

                return instancia;
            }
        }


        public List<Recepcion> Listar()
        {
            List<Recepcion> Lista = new List<Recepcion>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {

                    StringBuilder query = new StringBuilder();
                    query.AppendLine("select r.IdRecepcion, r.Personas, r.TotalPagado, h.Precio, r.IdCliente ,u.Usuario,h.IdHabitacion,h.Numero,h.Detalle,ps.Descripcion[DesPiso],c.Descripcion[DesCategoria],");
                    query.AppendLine(" p.TipoDocumento, p.Documento, p.Nombre, p.Apellido, CONVERT(VARCHAR(10), p.FechaNacimiento, 103) AS FechaNacimientoTexto  ");
                    query.AppendLine(" , p.EstadoCivil, p.Procedencia, p.Extension, p.Nacionalidad, ");
                    query.AppendLine("convert(VARCHAR(5), r.HoraEntrada, 108) AS HoraEntradaTexto, convert(char(10), r.FechaEntrada, 103)[FechaEntrada], convert(char(10), r.FechaSalidaConfirmacion, 103)[FechaSalidaConfirmacion],convert(char(10), r.FechaSalida, 103)[FechaSalida],r.PrecioInicial,r.Adelanto,r.PrecioRestante,r.Observacion,r.Estado");
                    query.AppendLine("from RECEPCION r ");
                    query.AppendLine("inner join persona p on p.IdPersona = r.IdCliente");
                    query.AppendLine("inner join HABITACION h on h.IdHabitacion = r.IdHabitacion");
                    query.AppendLine("inner join PISO ps on ps.IdPiso = h.IdPiso");
                    query.AppendLine("inner join CATEGORIA c on c.IdCategoria = h.IdCategoria");
                    query.AppendLine("inner join USUARIO u on u.IdUsuario = r.IdUsuario");
                    query.AppendLine(" WHERE r.FechaBorrado IS NULL ");
                    

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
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
                                PrecioInicial = dr["PrecioInicial"] != DBNull.Value ? Convert.ToDecimal(dr["PrecioInicial"]) : 0,
                                Adelanto = dr["Adelanto"] != DBNull.Value ? Convert.ToDecimal(dr["Adelanto"]) : 0,
                                TotalPagado = dr["TotalPagado"] != DBNull.Value ? Convert.ToDecimal(dr["TotalPagado"]) : 0,
                                PrecioRestante = dr["PrecioRestante"] != DBNull.Value ? Convert.ToDecimal(dr["PrecioRestante"]) : 0,


                                Observacion = dr["Observacion"].ToString(),
                                Estado = Convert.ToBoolean(dr["Estado"]),
                                Personas = dr["Personas"] != DBNull.Value ? Convert.ToInt32(dr["Personas"]) : 0,

                                //HoraEntrada = Convert.ToDateTime(dr["HoraEntrada"].ToString()),
                                HoraEntradaTexto = dr["HoraEntradaTexto"].ToString(),

                                TotalPagadoTexto = dr["TotalPagado"].ToString(),
                                AdelantoTexto = dr["Adelanto"].ToString(),
                                //FechaEntradaTexto = dr["FechaEntradaTexto"].ToString(),
                                //FechaSalidaConfirmacionTexto = dr["FechaSalidaConfirmacionTexto"].ToString(),
                                //TotalPagado = Convert.ToInt32(dr["TotalPagado"]),
                                //Observacion = dr["ObservacionRecepcion"].ToString(),
                                //Personas = Convert.ToInt32(dr["Personas"]),
                                //HoraEntradaTexto = dr["HoraEntradaTexto"].ToString(),

                                oCliente = new Persona() {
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
                                oHabitacion = new Habitacion() {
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



        public List<Ocupacion> ListarHistorial(int idPersona)
        {
            List<Ocupacion> Lista = new List<Ocupacion>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder query = new StringBuilder();

                    query.AppendLine("SELECT ");
                    query.AppendLine("    o.IdOcupacion, ");
                    query.AppendLine("    r.IdRecepcion, ");
                    query.AppendLine("    r.IdHabitacion, ");
                    query.AppendLine("    o.IdPersona, ");
                    query.AppendLine("    h.Numero, ");
                    query.AppendLine("    h.Detalle,");
                    query.AppendLine("    convert(char(10), r.FechaEntrada, 103)[FechaEntrada], ");
                    query.AppendLine("    convert(char(10), r.FechaSalida, 103)[FechaSalida],");
                    query.AppendLine("    convert(VARCHAR(5), r.HoraEntrada, 108) AS HoraEntradaTexto, ");
                    query.AppendLine("    r.Observacion");
                    query.AppendLine("FROM OCUPACION o");
                    query.AppendLine("INNER JOIN RECEPCION r ON r.IdRecepcion = o.IdRecepcion");
                    query.AppendLine("INNER JOIN HABITACION h ON r.IdHabitacion = h.IdHabitacion");
                    query.AppendLine("WHERE o.IdPersona = @IdPersona");
                    query.AppendLine("  AND o.FechaBorrado IS NULL");
                    query.AppendLine("  AND r.FechaBorrado IS NULL");

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@IdPersona", idPersona);


                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Lista.Add(new Ocupacion()
                            {
                                IdOcupacion = Convert.ToInt32(dr["IdOcupacion"]),

                                oRecepcion = new Recepcion()
                                {
                                    IdRecepcion = Convert.ToInt32(dr["IdRecepcion"]),
                                    FechaEntradaTexto = dr["FechaEntrada"].ToString(),
                                    FechaSalidaTexto = dr["FechaSalida"].ToString(),
                                    HoraEntradaTexto = dr["HoraEntradaTexto"].ToString(),
                                    Observacion = dr["Observacion"].ToString(),
                                },

                                oHabitacion = new Habitacion()
                                {
                                    IdHabitacion = Convert.ToInt32(dr["IdHabitacion"]),
                                    Numero = dr["Numero"].ToString(),
                                    Detalle = dr["Detalle"].ToString()
                                }

                            });
                        }
                    }

                }
                catch (Exception ex)
                {
                    Lista = new List<Ocupacion>();
                }
            }
            return Lista;
        }


        public List<Penalidad> ListarPenalidad() // El método ahora devuelve una lista de Penalidad
        {
            List<Penalidad> Lista = new List<Penalidad>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    // Selecciona todas las columnas relevantes de la tabla Penalidad
                    query.AppendLine("SELECT IdPenalidad, IdRecepcion, Costo, Observacion, Fecha, IdUsuario, Estado FROM Penalidad  WHERE FechaBorrado IS NULL");

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Lista.Add(new Penalidad()
                            {
                                // Mapea los datos del SqlDataReader a las propiedades del objeto Penalidad
                                IdPenalidad = Convert.ToInt32(dr["IdPenalidad"]),
                                IdRecepcion = Convert.ToInt32(dr["IdRecepcion"]),
                                Costo = Convert.ToDecimal(dr["Costo"]),
                                Observacion = dr["Observacion"].ToString(),
                                Fecha = Convert.ToDateTime(dr["Fecha"]),
                                IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                                Estado = Convert.ToBoolean(dr["Estado"])
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    // En caso de error, la lista se inicializa vacía
                    Lista = new List<Penalidad>();
                    // Aquí podrías loggear la excepción 'ex' para depuración
                }
            }
            return Lista;
        }

        public List<Persona> ListarOcupantes(int idRecepcion)
        {
            List<Persona> Lista = new List<Persona>();

            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine(@"
                SELECT 
                    o.IdOcupacion, 
                    o.IdRecepcion, 
                    o.IdPersona,
                    p.TipoDocumento,
                    p.Documento, 
                    p.Nombre, 
                    p.Apellido,
                    p.Nacionalidad,
                    p.EstadoCivil,
                    p.Procedencia,
                    p.Extension,
                    
                    CONVERT(VARCHAR(10), p.FechaNacimiento, 103) AS FechaNacimientoTexto
                FROM OCUPACION o
                INNER JOIN PERSONA p ON o.IdPersona = p.IdPersona
                WHERE o.FechaBorrado IS NULL 
                      AND p.FechaBorrado IS NULL
                      AND o.IdRecepcion = @IdRecepcion");

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@IdRecepcion", idRecepcion);

                    oConexion.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Persona ocupante = new Persona()
                            {
                                IdPersona = Convert.ToInt32(dr["IdPersona"]),
                                TipoDocumento = dr["TipoDocumento"].ToString(),
                                Documento = dr["Documento"].ToString(),
                                Nombre = dr["Nombre"].ToString(),
                                Apellido = dr["Apellido"].ToString(),
                                Nacionalidad = dr["Nacionalidad"].ToString(),
                                EstadoCivil = dr["EstadoCivil"].ToString(),
                                Procedencia = dr["Procedencia"].ToString(),
                                Extension = dr["Extension"].ToString(),
                                FechaNacimientoTexto = dr["FechaNacimientoTexto"].ToString(),
                                IdRecepcion = Convert.ToInt32(dr["IdRecepcion"]),
                                Ocupacion = Convert.ToInt32(dr["IdOcupacion"]),
                                //oTipoPersona = new TipoPersona()
                                //{
                                //    IdTipoPersona = Convert.ToInt32(dr["IdTipoPersona"])
                                //}
                            };

                            Lista.Add(ocupante);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Lista = new List<Persona>();
                    // podrías loguear ex.Message si lo necesitas
                }
            }

            return Lista;
        }




        public List<Recepcion> ListarDisponibilidad(int IdHabitacion)
        {
            List<Recepcion> Lista = new List<Recepcion>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    // Selecciona las columnas necesarias para la disponibilidad,
                    // incluyendo FechaEntradaTexto formateada
                    query.AppendLine("SELECT IdHabitacion, FechaEntrada, FechaSalida, Estado, ");
                    query.AppendLine("convert(char(10), FechaEntrada, 103)[FechaEntradaTexto], convert(char(10), FechaSalida, 103)[FechaSalidaTexto] "); // Añadido FechaEntradaTexto
                    query.AppendLine("FROM RECEPCION ");
                    query.AppendLine("WHERE Estado = 1 AND IdHabitacion = @IdHabitacion"); // Filtra por estado activo y por IdHabitacion

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.Parameters.AddWithValue("@IdHabitacion", IdHabitacion); // Añade el parámetro para el filtro
                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Lista.Add(new Recepcion()
                            {
                                // Mapea las propiedades relevantes
                                oHabitacion = new Habitacion() { IdHabitacion = Convert.ToInt32(dr["IdHabitacion"]) },
                                FechaEntrada = Convert.ToDateTime(dr["FechaEntrada"]),
                                FechaEntradaTexto = dr["FechaEntradaTexto"].ToString(), // Mapea FechaEntradaTexto
                                FechaSalidaTexto = dr["FechaSalidaTexto"].ToString(),
                                // El estado de la recepción se obtiene directamente de la consulta
                                Estado = Convert.ToBoolean(dr["Estado"])
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    // En caso de error, inicializa la lista vacía y loggea la excepción
                    Lista = new List<Recepcion>();
                    System.Diagnostics.Debug.WriteLine($"Error en RecepcionLogica.ListarDisponibilidad: {ex.Message}");
                    // Puedes considerar lanzar la excepción o manejarla de otra forma más robusta
                }
            }
            return Lista;
        }


        public List<Recepcion> ListarDisponibilidad2(int IdHabitacion)
        {
            List<Recepcion> Lista = new List<Recepcion>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    // Consulta para obtener las recepciones activas
                    query.AppendLine("SELECT ");
                    query.AppendLine("R.IdRecepcion AS IdPrincipal, ");
                    query.AppendLine("R.IdHabitacion, ");
                    query.AppendLine("R.FechaEntrada AS FechaEntrada, ");
                    query.AppendLine("CONVERT(CHAR(10), R.FechaEntrada, 103) AS FechaEntradaTexto, "); // Formato dd/MM/yyyy
                    query.AppendLine("R.FechaSalida AS FechaSalida, ");
                    query.AppendLine("CONVERT(CHAR(10), R.FechaSalida, 103) AS FechaSalidaTexto, ");   // Formato dd/MM/yyyy
                    query.AppendLine("'RECEPCION' AS TipoRegistro, ");
                    query.AppendLine("R.Estado "); // Estado de la recepción
                    query.AppendLine("FROM RECEPCION AS R ");
                    query.AppendLine("WHERE R.Estado = 1 AND R.IdHabitacion = @IdHabitacion AND R.FechaBorrado IS NULL");

                    query.AppendLine("UNION ALL "); // Combina los resultados de ambas consultas

                    // Consulta para obtener las reservas activas
                    query.AppendLine("SELECT ");
                    query.AppendLine("B.IdReserva AS IdPrincipal, ");
                    query.AppendLine("B.IdHabitacion, ");
                    query.AppendLine("B.FechaEntrada AS FechaEntrada, ");
                    query.AppendLine("CONVERT(CHAR(10), B.FechaEntrada, 103) AS FechaEntradaTexto, "); // Formato dd/MM/yyyy
                    query.AppendLine("B.FechaSalida AS FechaSalida, ");
                    query.AppendLine("CONVERT(CHAR(10), B.FechaSalida, 103) AS FechaSalidaTexto, ");   // Formato dd/MM/yyyy
                    query.AppendLine("'RESERVA' AS TipoRegistro, ");
                    query.AppendLine("B.EstadoReserva AS Estado "); // Estado de la reserva, mapeado a 'Estado'
                    query.AppendLine("FROM RESERVA AS B ");
                    query.AppendLine("WHERE B.EstadoReserva = 1 AND B.IdHabitacion = @IdHabitacion AND B.FechaBorrado IS NULL ");
                    query.AppendLine(" ORDER BY IdHabitacion ASC; ");

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.Parameters.AddWithValue("@IdHabitacion", IdHabitacion); // Añade el parámetro para el filtro
                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Lista.Add(new Recepcion()
                            {
                                //IdRecepcion = Convert.ToInt32(dr["IdPrincipal"]), // Puede ser IdRecepcion o IdReserva
                                //oHabitacion = new Habitacion() { IdHabitacion = Convert.ToInt32(dr["IdHabitacion"]) },
                                //FechaEntrada = Convert.ToDateTime(dr["FechaEntrada"]),
                                //FechaEntradaTexto = dr["FechaEntradaTexto"].ToString(), // Mapea directamente la cadena formateada de SQL
                                //FechaSalida = Convert.ToDateTime(dr["FechaSalida"]),
                                //FechaSalidaTexto = dr["FechaSalidaTexto"].ToString(),   // Mapea directamente la cadena formateada de SQL
                                //Estado = Convert.ToBoolean(dr["Estado"]),               // Estado unificado (activo/inactivo)
                                //TipoRegistro = dr["TipoRegistro"].ToString()            // "RECEPCION" o "RESERVA"

                                oHabitacion = new Habitacion() { IdHabitacion = IdHabitacion },
                                FechaEntrada = Convert.ToDateTime(dr["FechaEntrada"]),
                                FechaEntradaTexto = dr["FechaEntradaTexto"].ToString(), // Mapea FechaEntradaTexto
                                FechaSalidaTexto = dr["FechaSalidaTexto"].ToString(),
                                TipoRegistro = dr["TipoRegistro"].ToString()

                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    Lista = new List<Recepcion>();
                    // Es crucial loggear la excepción para depuración en un entorno real
                    System.Diagnostics.Debug.WriteLine($"Error en RecepcionLogica.ListarDisponibilidad: {ex.Message}");
                    // Puedes considerar lanzar la excepción o manejarla de otra forma más robusta aquí
                }
            }
            return Lista;
        }


        public bool RegistrarPenalidad(Penalidad objeto)
        {
            bool respuesta = false;
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("INSERT INTO Penalidad(IdRecepcion, Costo, Observacion, Fecha, IdUsuario, Estado) VALUES(@IdRecepcion, @Costo, @Observacion, GETDATE(), @IdUsuario, @Estado)", oConexion);
                    cmd.Parameters.AddWithValue("@IdRecepcion", objeto.IdRecepcion);
                    cmd.Parameters.AddWithValue("@Costo", objeto.Costo);
                    cmd.Parameters.AddWithValue("@Observacion", objeto.Observacion);
                    // GETDATE() se usa directamente en SQL para la fecha actual
                    cmd.Parameters.AddWithValue("@IdUsuario", objeto.IdUsuario);
                    cmd.Parameters.AddWithValue("@Estado", true); // Por defecto, una penalidad nueva está activa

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
                    // Aquí es crucial LOGGEAR la excepción 'ex' para depuración
                    // Console.WriteLine(ex.Message); // O usar un sistema de logging más robusto
                }
            }
            return respuesta;
        }

        public bool ReservaConfirmado(Recepcion objeto)
        {
            bool respuesta = false;
            // Aquí debes colocar tu cadena de conexión a la base de datos.

            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    // Se crea un comando para ejecutar el stored procedure.
                    SqlCommand cmd = new SqlCommand("sp_ReservaConfirmado", oConexion);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // --- Parámetros actualizados ---
                    // Ahora solo paso los datos de la reserva, asumiendo que el cliente ya existe.
                    cmd.Parameters.AddWithValue("IdCliente", objeto.oCliente.IdPersona);
                    
                    cmd.Parameters.AddWithValue("IdReserva", objeto.IdReserva);
                    cmd.Parameters.AddWithValue("IdHabitacion", objeto.oHabitacion.IdHabitacion);
                    cmd.Parameters.AddWithValue("PrecioInicial", objeto.PrecioInicial);
                    cmd.Parameters.AddWithValue("Adelanto", objeto.AdelantoTexto);
                    cmd.Parameters.AddWithValue("PrecioRestante", objeto.PrecioRestanteTexto);
                    cmd.Parameters.AddWithValue("Observacion", objeto.Observacion);
                    cmd.Parameters.AddWithValue("Personas", objeto.Personas);
                    cmd.Parameters.AddWithValue("HoraEntrada", objeto.HoraEntrada);
                    cmd.Parameters.AddWithValue("FechaEntrada", objeto.FechaEntradaTexto);
                    cmd.Parameters.AddWithValue("FechaSalida", objeto.FechaSalidaTexto);
                    cmd.Parameters.AddWithValue("IdUsuario", objeto.IdUser);

                    // Se agrega el parámetro de salida para capturar el resultado del stored procedure.
                    cmd.Parameters.Add("Resultado", SqlDbType.Bit).Direction = ParameterDirection.Output;

                    oConexion.Open();
                    cmd.ExecuteNonQuery();

                    // Recupera el valor de salida del procedimiento almacenado.
                    respuesta = Convert.ToBoolean(cmd.Parameters["Resultado"].Value);
                }
                catch (Exception ex)
                {
                    // Manejo de errores.
                    Console.WriteLine("Error en la capa de datos: " + ex.Message);
                    respuesta = false;
                }
            }
            return respuesta;
        }


        // entra aqui al modificar la fecha de salida en la parte de Salida
        public bool ModificarPagos(Recepcion objeto)
        {
            bool respuesta = false;
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("UPDATE RECEPCION SET ");
                    query.AppendLine("PrecioInicial = @PrecioInicial, ");
                    //query.AppendLine("Adelanto = @Adelanto, "); // Incluimos Adelanto también
                    query.AppendLine("PrecioRestante = @PrecioRestante, ");
                    query.AppendLine("FechaSalida = @FechaSalida ");
                    query.AppendLine("WHERE IdRecepcion = @IdRecepcion");

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.Parameters.AddWithValue("@IdRecepcion", objeto.IdRecepcion);
                    cmd.Parameters.AddWithValue("@PrecioInicial", objeto.PrecioInicial);
                //    cmd.Parameters.AddWithValue("@Adelanto", objeto.Adelanto);
                    cmd.Parameters.AddWithValue("@PrecioRestante", objeto.PrecioRestante);
                    cmd.Parameters.AddWithValue("@FechaSalida", Convert.ToString(objeto.FechaSalidaTexto, new CultureInfo("es-PE")));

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
                    // Loggear la excepción para depuración
                    // Console.WriteLine(ex.Message);
                }
            }
            return respuesta;
        }



        // registro de la recepcion
        public bool Registrar(Recepcion objeto)
        {



            bool respuesta = true;
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("sp_registrarRecepcion", oConexion);
                    cmd.Parameters.AddWithValue("IdCliente", objeto.oCliente.IdPersona);
                    cmd.Parameters.AddWithValue("TipoDocumento", objeto.oCliente.TipoDocumento);
                    cmd.Parameters.AddWithValue("Documento", objeto.oCliente.Documento);
                    cmd.Parameters.AddWithValue("Nombre", objeto.oCliente.Nombre);
                    cmd.Parameters.AddWithValue("Apellido", objeto.oCliente.Apellido);

                    cmd.Parameters.AddWithValue("FechaNacimiento", objeto.oCliente.FechaNacimiento);

                    cmd.Parameters.AddWithValue("EstadoCivil", objeto.oCliente.EstadoCivil);
                    cmd.Parameters.AddWithValue("Procedencia", objeto.oCliente.Procedencia);
                    cmd.Parameters.AddWithValue("Extension", objeto.oCliente.Extension);
                    cmd.Parameters.AddWithValue("Nacionalidad", objeto.oCliente.Nacionalidad);

                    cmd.Parameters.AddWithValue("IdHabitacion", objeto.oHabitacion.IdHabitacion);

                    cmd.Parameters.AddWithValue("FechaSalida", Convert.ToDateTime(objeto.FechaSalidaTexto,new CultureInfo("es-PE")));
                    
                    cmd.Parameters.AddWithValue("PrecioInicial", objeto.PrecioInicial);
                    cmd.Parameters.AddWithValue("Adelanto", Convert.ToDecimal(objeto.AdelantoTexto, new CultureInfo("es-PE")));
                    cmd.Parameters.AddWithValue("PrecioRestante", Convert.ToDecimal(objeto.PrecioRestanteTexto, new CultureInfo("es-PE")));
                    cmd.Parameters.AddWithValue("Observacion", objeto.Observacion);



                    cmd.Parameters.AddWithValue("Personas", objeto.Personas);
                    cmd.Parameters.AddWithValue("HoraEntrada", objeto.HoraEntrada);



                    cmd.Parameters.AddWithValue("IdUsuario", objeto.IdUser);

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


        // Modifica la Ocupacion
        public bool ModificarOcupacion(Recepcion objeto)
        {
            bool respuesta = false;
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("UPDATE RECEPCION SET ");
                    query.AppendLine("PrecioRestante = @PrecioRestante, ");
                    query.AppendLine("TotalPagado = @TotalPagado, ");
                    query.AppendLine("Observacion = @Observacion, ");
                    query.AppendLine("Personas = @Personas, ");
                    query.AppendLine("HoraEntrada = @HoraEntrada, ");
                    query.AppendLine("FechaEntrada = @FechaEntrada, ");
                    query.AppendLine("FechaSalida = @FechaSalida, ");
                    query.AppendLine("Adelanto = @Adelanto "); // Incluimos Adelanto también

                    query.AppendLine("WHERE IdRecepcion = @IdRecepcion");

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);

                    cmd.Parameters.AddWithValue("@IdRecepcion", objeto.IdRecepcion);

                    cmd.Parameters.AddWithValue("@Adelanto", objeto.Adelanto);
                    cmd.Parameters.AddWithValue("@PrecioRestante", (objeto.PrecioInicial - objeto.Adelanto));
                    cmd.Parameters.AddWithValue("@TotalPagado", objeto.TotalPagado);
                    cmd.Parameters.AddWithValue("@Observacion", objeto.Observacion);
                    cmd.Parameters.AddWithValue("@Personas", objeto.Personas);


                    cmd.Parameters.AddWithValue("@HoraEntrada", objeto.HoraEntrada);
                    cmd.Parameters.AddWithValue("@FechaEntrada", Convert.ToDateTime(objeto.FechaEntradaTexto, new CultureInfo("es-PE")));
                    cmd.Parameters.AddWithValue("@FechaSalida", Convert.ToDateTime(objeto.FechaSalidaTexto, new CultureInfo("es-PE")));
                    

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


        public bool RegistrarReserva(Recepcion objeto)
        {
            bool respuesta = false;
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN)) // Asume que 'Conexion.CN' es tu cadena de conexión
            {
                try
                {
                    //StringBuilder query = new StringBuilder();
                    //query.AppendLine("INSERT INTO RESERVA (");
                    //query.AppendLine("    IdPersona,");
                    //query.AppendLine("    IdHabitacion,");
                    //query.AppendLine("    Adelanto,");
                    //query.AppendLine("    EstadoReserva,");
                    //query.AppendLine("    Observacion,");
                    //query.AppendLine("    FechaReserva,");
                    //query.AppendLine("    IdUsuario,");
                    //query.AppendLine("    FechaEntrada,");
                    //query.AppendLine("    FechaSalida");
                    //query.AppendLine(") VALUES (");
                    //query.AppendLine("    @IdPersona,");
                    //query.AppendLine("    @IdHabitacion,");
                    //query.AppendLine("    @Adelanto,");
                    //query.AppendLine("    @EstadoReserva,");
                    //query.AppendLine("    @Observacion,");
                    //query.AppendLine("    GETDATE(),");
                    //query.AppendLine("    @IdUsuario,");
                    //query.AppendLine("    @FechaEntrada,");
                    //query.AppendLine("    @FechaSalida");

                    //query.AppendLine(");");

                    //SqlCommand cmd = new SqlCommand("sp_registrarReserva", oConexion);
                    //cmd.Parameters.AddWithValue("@IdCliente", objeto.oCliente.IdPersona);
                    //cmd.Parameters.AddWithValue("@IdHabitacion", objeto.oHabitacion.IdHabitacion);
                    //cmd.Parameters.AddWithValue("@Adelanto", Convert.ToDecimal(objeto.AdelantoTexto, new CultureInfo("es-PE")));
                    //cmd.Parameters.AddWithValue("@EstadoReserva", 1);
                    //cmd.Parameters.AddWithValue("@Observacion", objeto.Observacion);
                    ////cmd.Parameters.AddWithValue("@GETDATE()", objeto.PrecioTotal);
                    //cmd.Parameters.AddWithValue("@IdUsuario", objeto.IdUser);
                    //cmd.Parameters.AddWithValue("@FechaEntrada", objeto.FechaEntradaTexto);
                    //cmd.Parameters.AddWithValue("@FechaSalida", objeto.FechaSalidaTexto);


                    SqlCommand cmd = new SqlCommand("sp_registrarReserva", oConexion);
                    cmd.Parameters.AddWithValue("IdCliente", objeto.oCliente.IdPersona);
                    cmd.Parameters.AddWithValue("TipoDocumento", objeto.oCliente.TipoDocumento);
                    cmd.Parameters.AddWithValue("Documento", objeto.oCliente.Documento);
                    cmd.Parameters.AddWithValue("Nombre", objeto.oCliente.Nombre);
                    cmd.Parameters.AddWithValue("Apellido", objeto.oCliente.Apellido);

                    cmd.Parameters.AddWithValue("FechaNacimiento", objeto.oCliente.FechaNacimiento);

                    cmd.Parameters.AddWithValue("EstadoCivil", objeto.oCliente.EstadoCivil);
                    cmd.Parameters.AddWithValue("Procedencia", objeto.oCliente.Procedencia);
                    cmd.Parameters.AddWithValue("Extension", objeto.oCliente.Extension);
                    cmd.Parameters.AddWithValue("Nacionalidad", objeto.oCliente.Nacionalidad);

                    cmd.Parameters.AddWithValue("IdHabitacion", objeto.oHabitacion.IdHabitacion);

                    cmd.Parameters.AddWithValue("@FechaEntrada", objeto.FechaEntradaTexto);
                    cmd.Parameters.AddWithValue("@FechaSalida", objeto.FechaSalidaTexto);

                    cmd.Parameters.AddWithValue("Precio", objeto.PrecioInicial);
                    cmd.Parameters.AddWithValue("Adelanto", Convert.ToDecimal(objeto.AdelantoTexto, new CultureInfo("es-PE")));

                    cmd.Parameters.AddWithValue("Observacion", objeto.Observacion);



                    cmd.Parameters.AddWithValue("Personas", objeto.Personas);



                    cmd.Parameters.AddWithValue("IdUsuario", objeto.IdUser);

                    cmd.Parameters.Add("Resultado", SqlDbType.Bit).Direction = ParameterDirection.Output;
                    cmd.CommandType = CommandType.StoredProcedure;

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
                    // Es crucial LOGGEAR la excepción 'ex' para depuración en un entorno real
                    System.Diagnostics.Debug.WriteLine($"Error al registrar reserva: {ex.Message}");
                }
            }
            return respuesta;
        }





        public bool Cerrar(Recepcion objeto)
        {
            bool respuesta = true;
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {

                oConexion.Open();
                SqlTransaction objTransacion = oConexion.BeginTransaction();

                try
                {
                    
                    StringBuilder query = new StringBuilder();

                    query.AppendLine("update recepcion set FechaSalidaConfirmacion = GETDATE() , TotalPagado = @totapagado , CostoPenalidad = @costopenalidad, CostoServicio = @costoservicio, Estado = 0");
                    query.AppendLine("where IdRecepcion = @idrecepecion");
                    query.AppendLine("");
                    query.AppendLine("update HABITACION set IdEstadoHabitacion = 3");
                    query.AppendLine("where IdHabitacion = @idhabitacion");

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.Parameters.AddWithValue("@totapagado", Convert.ToDecimal(objeto.TotalPagadoTexto,new CultureInfo("es-PE")));
                    cmd.Parameters.AddWithValue("@costopenalidad", Convert.ToDecimal(objeto.CostoPenalidadTexto, new CultureInfo("es-PE")));
                    cmd.Parameters.AddWithValue("@costoservicio", Convert.ToDecimal(objeto.CostoServicioTexto, new CultureInfo("es-PE")));
                    cmd.Parameters.AddWithValue("@idrecepecion", objeto.IdRecepcion);
                    cmd.Parameters.AddWithValue("@idhabitacion", objeto.oHabitacion.IdHabitacion);
                    cmd.CommandType = CommandType.Text;
                    cmd.Transaction = objTransacion;

                    cmd.ExecuteNonQuery();

                    respuesta = true;
                    objTransacion.Commit();

                }
                catch (Exception ex)
                {
                    objTransacion.Rollback();
                    respuesta = false;
                }

            }

            return respuesta;

        }


        public bool eliminarOcupacion(int id)
        {
            bool respuesta = true;
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(" UPDATE RECEPCION SET FechaBorrado = GETDATE() WHERE IdRecepcion = @id AND Estado = 0", oConexion);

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



        public bool eliminarPenalidad(int id)
        {
            bool respuesta = true;
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(" UPDATE PENALIDAD SET FechaBorrado = GETDATE(), Estado = 0 WHERE IdPenalidad = @id", oConexion);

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



        public bool eliminarServicio(int id)
        {
            bool respuesta = true;
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(" UPDATE DETALLE_SERVICIO SET FechaBorrado = GETDATE() WHERE IdDetalleServicio = @id", oConexion);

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



        public bool eliminarProducto(int id)
        {
            bool respuesta = true;
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(" UPDATE DETALLE_VENTA SET FechaBorrado = GETDATE() WHERE IdDetalleVenta = @id", oConexion);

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


        public bool eliminarOcupante(int id)
        {
            bool respuesta = false;

            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    oConexion.Open();

                    // 1️⃣ Primero obtenemos el IdRecepcion del ocupante a eliminar
                    int idRecepcion = 0;
                    SqlCommand cmdRecepcion = new SqlCommand(
                        "SELECT IdRecepcion FROM OCUPACION WHERE IdOcupacion = @id AND FechaBorrado IS NULL AND Estado = 1",
                        oConexion
                    );
                    cmdRecepcion.Parameters.AddWithValue("@id", id);
                    var result = cmdRecepcion.ExecuteScalar();
                    if (result != null)
                        idRecepcion = Convert.ToInt32(result);

                    if (idRecepcion > 0)
                    {
                        // 2️⃣ Contar cuántos ocupantes activos tiene esa recepción
                        SqlCommand cmdContar = new SqlCommand(
                            "SELECT COUNT(*) FROM OCUPACION WHERE IdRecepcion = @idRecepcion AND FechaBorrado IS NULL AND Estado = 1",
                            oConexion
                        );
                        cmdContar.Parameters.AddWithValue("@idRecepcion", idRecepcion);
                        int cantidad = Convert.ToInt32(cmdContar.ExecuteScalar());

                        // 3️⃣ Solo permitir eliminar si hay más de 1 ocupante
                        if (cantidad > 1)
                        {
                            SqlCommand cmd = new SqlCommand(
                                "UPDATE OCUPACION SET FechaBorrado = GETDATE(), Estado = 0 WHERE IdOcupacion = @id",
                                oConexion
                            );
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
                            respuesta = true;
                        }
                    }
                }
                catch (Exception)
                {
                    respuesta = false;
                }
            }

            return respuesta;
        }




        public List<Recepcion> ListarNotificacionRecepcion()
        {
            List<Recepcion> Lista = new List<Recepcion>();

            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder query = new StringBuilder();

                    // Parte 1: Recepciones que ya deben salir
                    query.AppendLine("SELECT r.IdRecepcion AS Id, r.IdCliente AS IdCliente, ha.IdHabitacion, ha.Numero,");
                    query.AppendLine("       r.FechaEntrada, r.FechaSalida, h.HoraSalida,");
                    query.AppendLine("       1 AS Tipo");
                    query.AppendLine("FROM RECEPCION r");
                    query.AppendLine("INNER JOIN HABITACION ha ON r.IdHabitacion = ha.IdHabitacion");
                    query.AppendLine("CROSS JOIN HORARIO h");
                    query.AppendLine("WHERE r.Estado = 1");
                    query.AppendLine("  AND r.FechaBorrado IS NULL");
                    query.AppendLine("  AND (CAST(GETDATE() AS DATE) > CAST(r.FechaSalida AS DATE)");
                    query.AppendLine("       OR (CAST(GETDATE() AS DATE) = CAST(r.FechaSalida AS DATE)");
                    query.AppendLine("           AND CAST(GETDATE() AS TIME) >= h.HoraSalida))");

                    // UNION con Reservas
                    query.AppendLine("UNION ALL");

                    // Parte 2: Reservas que ya deberían haber ingresado
                    query.AppendLine("SELECT res.IdReserva AS Id, res.IdPersona AS IdCliente, ha.IdHabitacion, ha.Numero,");
                    query.AppendLine("       res.FechaEntrada, res.FechaSalida, NULL AS HoraSalida,");
                    query.AppendLine("       2 AS Tipo");
                    query.AppendLine("FROM RESERVA res");
                    query.AppendLine("INNER JOIN HABITACION ha ON res.IdHabitacion = ha.IdHabitacion");
                    query.AppendLine("WHERE res.estadoReserva = 1");
                    query.AppendLine("  AND CAST(GETDATE() AS DATE) > CAST(res.FechaEntrada AS DATE)");


                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Lista.Add(new Recepcion()
                            {
                                IdRecepcion = Convert.ToInt32(dr["Id"]),
                                Tipo = Convert.ToInt32(dr["Tipo"]),
                                //IdCliente = Convert.ToInt32(dr["IdCliente"]),
                                //FechaEntradaTexto = Convert.ToDateTime(dr["FechaEntrada"]).ToString("dd/MM/yyyy"),
                                //FechaSalidaTexto = Convert.ToDateTime(dr["FechaSalida"]).ToString("dd/MM/yyyy"),
                                oHabitacion = new Habitacion()
                                {
                                    IdHabitacion = Convert.ToInt32(dr["IdHabitacion"]),
                                    Numero = dr["Numero"].ToString()
                                },
                                oCliente = new Persona()
                                {
                                    IdPersona = Convert.ToInt32(dr["IdCliente"])
                                }
                                //HoraSalida = dr["HoraSalida"] != DBNull.Value ? (TimeSpan?)dr["HoraSalida"] : null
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


        public bool ActualizarHoraLimite(string horaSalida)
        {
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    // Consulta para actualizar el único registro con IdHorario = 1
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("UPDATE HORARIO");
                    query.AppendLine("SET HoraSalida = @HoraSalida");
                    query.AppendLine("WHERE IdHorario = 1");

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.CommandType = CommandType.Text;

                    // Convertimos la hora a TimeSpan
                    cmd.Parameters.Add("@HoraSalida", SqlDbType.Time).Value = TimeSpan.Parse(horaSalida);

                    oConexion.Open();
                    cmd.ExecuteNonQuery();

                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }


        public string ObtenerHoraLimite()
        {
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    string horaSalida = "";

                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT HoraSalida FROM HORARIO WHERE IdHorario = 1");

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();
                    object result = cmd.ExecuteScalar(); // solo devuelve un valor

                    if (result != null && result != DBNull.Value)
                    {
                        // Convertimos a TimeSpan y luego a string en formato HH:mm
                        TimeSpan hora = (TimeSpan)result;
                        horaSalida = hora.ToString(@"hh\:mm");
                    }

                    return horaSalida;
                }
                catch
                {
                    return ""; // en caso de error, devuelve vacío
                }
            }
        }




    }
}