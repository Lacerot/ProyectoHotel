using ProyectoHotel.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;


namespace ProyectoHotel.Logica
{
    public class PersonaLogica
    {

        private static PersonaLogica instancia = null;

        public PersonaLogica()
        {

        }

        public static PersonaLogica Instancia
        {
            get
            {
                if (instancia == null)
                {
                    instancia = new PersonaLogica();
                }

                return instancia;
            }
        }

        public List<TipoPersona> ListarTipoPersona()
        {
            List<TipoPersona> Lista = new List<TipoPersona>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("select IdTipoPersona,Descripcion from TIPO_PERSONA", oConexion);
                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Lista.Add(new TipoPersona()
                            {
                                IdTipoPersona = Convert.ToInt32(dr["IdTipoPersona"]),
                                Descripcion = dr["Descripcion"].ToString()
                            });
                        }
                    }

                }
                catch (Exception ex)
                {
                    Lista = new List<TipoPersona>();
                }
            }
            return Lista;
        }

        public bool Registrar(Persona objeto, out string mensaje)
        {
            bool respuesta = true;
            mensaje = "Registro exitoso";

            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                oConexion.Open();
                SqlTransaction transaccion = oConexion.BeginTransaction();

                try
                {
                    int idPersona = 0;

                    // --- 1️⃣ Verificar si ya existe la persona ---
                    string checkQuery = "SELECT IdPersona FROM PERSONA WHERE Documento = @Documento AND Estado = 1 AND FechaBorrado IS NULL";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, oConexion, transaccion);
                    checkCmd.Parameters.AddWithValue("@Documento", objeto.Documento);

                    object result = checkCmd.ExecuteScalar();

                    if (result != null)
                    {
                        // Persona ya existe, obtener IdPersona
                        idPersona = Convert.ToInt32(result);
                    }
                    else
                    {
                        // --- 2️⃣ Insertar nueva persona ---
                        string insertQuery = @"
                            INSERT INTO PERSONA (TipoDocumento, Documento, Nombre, Apellido,
                                IdTipoPersona, FechaNacimiento, EstadoCivil, Procedencia, Extension, Nacionalidad, Estado)
                            VALUES (@TipoDocumento, @Documento, @Nombre, @Apellido,
                                @IdTipoPersona, @FechaNacimiento, @EstadoCivil, @Procedencia, @Extension, @Nacionalidad, 1);
                            SELECT SCOPE_IDENTITY();";

                        SqlCommand cmdInsert = new SqlCommand(insertQuery, oConexion, transaccion);
                        cmdInsert.Parameters.AddWithValue("@TipoDocumento", objeto.TipoDocumento);
                        cmdInsert.Parameters.AddWithValue("@Documento", objeto.Documento);
                        cmdInsert.Parameters.AddWithValue("@Nombre", objeto.Nombre);
                        cmdInsert.Parameters.AddWithValue("@Apellido", objeto.Apellido);
                        cmdInsert.Parameters.AddWithValue("@IdTipoPersona", objeto.oTipoPersona.IdTipoPersona);

                        // Si la fecha no es nula, la enviamos como DateTime, no como string
                        cmdInsert.Parameters.AddWithValue("@FechaNacimiento", objeto.FechaNacimiento == DateTime.MinValue ? (object)DBNull.Value : objeto.FechaNacimiento);

                        cmdInsert.Parameters.AddWithValue("@EstadoCivil", objeto.EstadoCivil);
                        cmdInsert.Parameters.AddWithValue("@Procedencia", objeto.Procedencia);
                        cmdInsert.Parameters.AddWithValue("@Extension", objeto.Extension);
                        cmdInsert.Parameters.AddWithValue("@Nacionalidad", objeto.Nacionalidad);

                        idPersona = Convert.ToInt32(cmdInsert.ExecuteScalar());
                    }

                    // --- 3️⃣ Insertar en OCUPACION si corresponde ---
                    if (objeto.Ocupacion == 1)
                    {
                        string insertOcupacion = @"
                            IF NOT EXISTS (SELECT 1 FROM OCUPACION WHERE IdRecepcion = @IdRecepcion AND IdPersona = @IdPersona AND FechaBorrado IS NULL)
                            BEGIN
                                INSERT INTO OCUPACION (IdRecepcion, IdPersona) VALUES (@IdRecepcion, @IdPersona)
                            END";

                        SqlCommand cmdOcupacion = new SqlCommand(insertOcupacion, oConexion, transaccion);
                        cmdOcupacion.Parameters.AddWithValue("@IdRecepcion", objeto.IdRecepcion);
                        cmdOcupacion.Parameters.AddWithValue("@IdPersona", idPersona);
                        cmdOcupacion.ExecuteNonQuery();
                    }


                    // --- 4️⃣ Confirmar transacción ---
                    transaccion.Commit();
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    respuesta = false;
                    mensaje = "Error al registrar: " + ex.Message;
                }
            }

            return respuesta;
        }




        public bool Modificar(Persona objeto)
        {

            bool respuesta = true;
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    string query = @"UPDATE PERSONA 
                             SET TipoDocumento = @TipoDocumento,
                                 Documento = @Documento,
                                 Nombre = @Nombre,
                                 Apellido = @Apellido,
                                 IdTipoPersona = @IdTipoPersona,
                                 FechaNacimiento = @FechaNacimiento,
                                 EstadoCivil = @EstadoCivil,
                                 Procedencia = @Procedencia,
                                 Extension = @Extension,
                                 Nacionalidad = @Nacionalidad
                             WHERE IdPersona = @IdPersona";

                    SqlCommand cmd = new SqlCommand(query, oConexion);

                    // El identificador
                    cmd.Parameters.AddWithValue("@IdPersona", objeto.IdPersona);

                    // Los demás valores
                    cmd.Parameters.AddWithValue("@TipoDocumento", objeto.TipoDocumento);
                    cmd.Parameters.AddWithValue("@Documento", objeto.Documento);
                    cmd.Parameters.AddWithValue("@Nombre", objeto.Nombre);
                    cmd.Parameters.AddWithValue("@Apellido", objeto.Apellido);
                    cmd.Parameters.AddWithValue("@IdTipoPersona", objeto.oTipoPersona.IdTipoPersona);

                    // Asegúrate de usar DateTime.ParseExact si recibes el string yyyy-MM-dd desde el input date
                    cmd.Parameters.AddWithValue("@FechaNacimiento", Convert.ToString(objeto.FechaNacimiento, new CultureInfo("es-PE")));


                    cmd.Parameters.AddWithValue("@EstadoCivil", objeto.EstadoCivil);
                    cmd.Parameters.AddWithValue("@Procedencia", objeto.Procedencia);
                    cmd.Parameters.AddWithValue("@Extension", objeto.Extension);
                    cmd.Parameters.AddWithValue("@Nacionalidad", objeto.Nacionalidad);

                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    respuesta = false;
                }
            }
            return respuesta;
        }


        public List<Persona> Listar()
        {
            List<Persona> Lista = new List<Persona>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("select p.IdPersona,p.TipoDocumento,p.Documento,p.Nombre,p.Apellido,p.Usuario,p.Clave,tp.IdTipoPersona,tp.Descripcion, p.Estado, p.Pregunta, p.Respuesta," +
                                    " CONVERT(VARCHAR(10), p.FechaNacimiento, 23) AS FechaNacimientoTexto, CONVERT(VARCHAR(10), p.FechaNacimiento, 103) AS FechaNacimientoTextoLista, p.EstadoCivil, p.Procedencia, p.Extension, p.Nacionalidad from persona p");
                    sb.AppendLine("inner join TIPO_PERSONA tp on tp.IdTipoPersona = p.IdTipoPersona WHERE p.Estado = 1  AND  p.FechaBorrado IS NULL ");

                    SqlCommand cmd = new SqlCommand(sb.ToString(), oConexion);
                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Lista.Add(new Persona()
                            {
                                IdPersona = Convert.ToInt32(dr["IdPersona"]),
                                TipoDocumento = dr["TipoDocumento"].ToString(),
                                Documento = dr["Documento"].ToString(),
                                Nombre = dr["Nombre"].ToString(),
                                Apellido = dr["Apellido"].ToString(),

                                //FechaNacimiento = Convert.ToDateTime(dr["FechaNacimiento"]),
                                FechaNacimientoTexto = dr["FechaNacimientoTexto"].ToString(),
                                FechaNacimientoTextoLista = dr["FechaNacimientoTextoLista"].ToString(),
                                EstadoCivil = dr["EstadoCivil"].ToString(),
                                Procedencia = dr["Procedencia"].ToString(),
                                Extension = dr["Extension"].ToString(),
                                Nacionalidad = dr["Nacionalidad"].ToString(),


                                oTipoPersona = new TipoPersona() { IdTipoPersona = Convert.ToInt32(dr["IdTipoPersona"]), Descripcion = dr["Descripcion"].ToString() },
                                Estado = Convert.ToBoolean(dr["Estado"]),


                            });
                        }
                    }

                }
                catch (Exception ex)
                {
                    Lista = new List<Persona>();
                }
            }
            return Lista;
        }


        public Persona BuscarUsuario(String Documento)
        {
            Persona objeto = new Persona();

            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("select TOP 1 IdPersona, TipoDocumento, Documento, Nombre, Apellido, FechaNacimiento, EstadoCivil, " +
                                        "CONVERT(VARCHAR(10), FechaNacimiento, 23) AS FechaNacimientoTexto ,Procedencia, Extension, Nacionalidad, FechaCreacion from persona where Estado = 1  AND  FechaBorrado IS NULL  AND  Documento = @Documento ", oConexion);

                    cmd.Parameters.AddWithValue("@Documento", Documento);
                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        reader.Read();  // Lee la primera fila

                        objeto.IdPersona = reader.GetInt32(reader.GetOrdinal("IdPersona"));
                        objeto.TipoDocumento = reader.GetString(reader.GetOrdinal("TipoDocumento"));
                        objeto.Nacionalidad = reader.GetString(reader.GetOrdinal("Nacionalidad"));
                        objeto.Nombre = reader.GetString(reader.GetOrdinal("Nombre"));
                        objeto.Apellido = reader.GetString(reader.GetOrdinal("Apellido"));
                        objeto.FechaNacimiento = reader.GetDateTime(reader.GetOrdinal("FechaNacimiento"));
                        objeto.FechaNacimientoTexto = reader.GetString(reader.GetOrdinal("FechaNacimientoTexto"));
                        objeto.EstadoCivil = reader.GetString(reader.GetOrdinal("EstadoCivil"));
                        objeto.Procedencia = reader.GetString(reader.GetOrdinal("Procedencia"));
                        objeto.Extension = reader.GetString(reader.GetOrdinal("Extension"));
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ocurrió un error: " + ex.Message);
                }
            }
            return objeto;
        }



        public bool Eliminar(int id)
        {
            bool respuesta = true;
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("  UPDATE persona SET FechaBorrado = GETDATE() WHERE IdPersona = @id", oConexion);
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



        public Persona UsuarioExiste(string nombreUsuario)
        {
            bool existe = false;
            int count = 0;

            Persona PregResp = new Persona();

            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("SELECT TOP 1 IdPersona, Pregunta, Respuesta FROM persona WHERE Usuario = @nombreUsuario AND (IdTipoPersona = 1 OR IdTipoPersona = 2)", oConexion);
                    cmd.Parameters.AddWithValue("@nombreUsuario", nombreUsuario);
                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        reader.Read();  // Lee la primera fila

                        // Asignamos los valores a las propiedades de PregResp
                        PregResp.IdPersona = reader.GetInt32(reader.GetOrdinal("IdPersona"));
                        PregResp.Pregunta = reader.GetString(reader.GetOrdinal("Pregunta"));
                        PregResp.Respuesta = reader.GetString(reader.GetOrdinal("Respuesta"));

                        existe = true;
                    }


                    existe = count > 0;
                }
                catch (Exception ex)
                {
                    existe = false;
                }
            }
            return PregResp;
        }



        //public bool RegistrarSiNoExiste(Persona p)
        //{
        //    bool exito = true;
        //    using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
        //    {
        //        try
        //        {
        //            oConexion.Open();

        //            string check = "SELECT COUNT(*) FROM PERSONA WHERE Documento = @Documento";
        //            SqlCommand cmdCheck = new SqlCommand(check, oConexion);
        //            cmdCheck.Parameters.AddWithValue("@Documento", p.Documento);
        //            int count = Convert.ToInt32(cmdCheck.ExecuteScalar());

        //            if (count == 0)
        //            {
        //                string insert = @"INSERT INTO PERSONA 
        //            (TipoDocumento, Documento, Nombre, Apellido, FechaNacimiento, EstadoCivil, Procedencia, Extension, Nacionalidad)
        //            VALUES (@TipoDocumento, @Documento, @Nombre, @Apellido, @FechaNacimiento, @EstadoCivil, @Procedencia, @Extension, @Nacionalidad)";

        //                SqlCommand cmdInsert = new SqlCommand(insert, oConexion);
        //                cmdInsert.Parameters.AddWithValue("@TipoDocumento", p.TipoDocumento);
        //                cmdInsert.Parameters.AddWithValue("@Documento", p.Documento);
        //                cmdInsert.Parameters.AddWithValue("@Nombre", p.Nombre);
        //                cmdInsert.Parameters.AddWithValue("@Apellido", p.Apellido);
        //                DateTime? fecha = null;
        //                if (!string.IsNullOrEmpty(p.FechaNacimientoTexto))
        //                    fecha = DateTime.ParseExact(p.FechaNacimientoTexto, "dd/MM/yyyy", new CultureInfo("es-PE"));
        //                cmdInsert.Parameters.AddWithValue("@FechaNacimiento", (object)fecha ?? DBNull.Value);
        //                cmdInsert.Parameters.AddWithValue("@EstadoCivil", p.EstadoCivil);
        //                cmdInsert.Parameters.AddWithValue("@Procedencia", p.Procedencia);
        //                cmdInsert.Parameters.AddWithValue("@Extension", p.Extension);
        //                cmdInsert.Parameters.AddWithValue("@Nacionalidad", p.Nacionalidad);

        //                cmdInsert.ExecuteNonQuery();
        //            }
        //        }
        //        catch
        //        {
        //            exito = false;
        //        }
        //    }

        //    return exito;
        //}




    }
}