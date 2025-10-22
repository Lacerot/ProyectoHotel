using ProyectoHotel.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;


namespace ProyectoHotel.Logica
{
    public class UsuarioLogica
    {

        private static UsuarioLogica instancia = null;

        public UsuarioLogica()
        {

        }

        public static UsuarioLogica Instancia
        {
            get
            {
                if (instancia == null)
                {
                    instancia = new UsuarioLogica();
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


        public bool Registrar(Usuario objeto)
        {
            bool respuesta = true;
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    string query = @"INSERT INTO USUARIO
                            (IdPersona, Usuario, Clave, Pregunta, Respuesta, IdTipoUsuario, Estado) 
                            VALUES (@IdPersona, @Usuario, @Clave, @Pregunta, @Respuesta, @IdTipoUsuario, @Estado)";

                    SqlCommand cmd = new SqlCommand(query, oConexion);

                    //cmd.Parameters.AddWithValue("@IdPersona", objeto.oPersona.IdPersona);
                    cmd.Parameters.AddWithValue("@IdPersona", objeto.oPersona.IdPersona);
                    cmd.Parameters.AddWithValue("@Usuario", objeto.User);
                    cmd.Parameters.AddWithValue("@Clave", objeto.Clave);
                    cmd.Parameters.AddWithValue("@Pregunta", objeto.Pregunta);
                    cmd.Parameters.AddWithValue("@Respuesta", objeto.Respuesta);
                    cmd.Parameters.AddWithValue("@IdTipoUsuario", objeto.oTipoUsuario.IdTipoUsuario);
                    cmd.Parameters.AddWithValue("@Estado", objeto.Estado); // o 0, según corresponda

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


        public bool Modificar(Usuario objeto)
        {

            bool respuesta = true;
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    string query = @"UPDATE USUARIO
                             SET Usuario = @Usuario,
                                 Clave = @Clave,
                                 Pregunta = @Pregunta,
                                 Respuesta = @Respuesta,
                                 IdTipoUsuario = @IdTipoUsuario,
                                 Estado = @Estado
                             WHERE IdUsuario = @IdUsuario";

                    SqlCommand cmd = new SqlCommand(query, oConexion);

                    cmd.Parameters.AddWithValue("@Usuario", objeto.User);
                    cmd.Parameters.AddWithValue("@Clave", objeto.Clave);
                    cmd.Parameters.AddWithValue("@Pregunta", objeto.Pregunta);
                    cmd.Parameters.AddWithValue("@Respuesta", objeto.Respuesta);
                    cmd.Parameters.AddWithValue("@IdTipoUsuario", objeto.oTipoUsuario.IdTipoUsuario);
                    cmd.Parameters.AddWithValue("@Estado", objeto.Estado);
                    cmd.Parameters.AddWithValue("@IdUsuario", objeto.IdUsuario);

                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();
                    int filas = cmd.ExecuteNonQuery();

                    // Si se actualizó al menos 1 fila, respuesta = true
                    respuesta = filas > 0;
                }
                catch (Exception ex)
                {
                    respuesta = false;
                }
            }
            return respuesta;
        }



        public List<Usuario> Listar()
        {
            List<Usuario> Lista = new List<Usuario>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine(" select u.IdUsuario, u.IdPersona, u.Usuario, u.Clave, u.Pregunta, u.Respuesta, u.IdTipoUsuario, tp.Descripcion,");
                    sb.AppendLine(" u.Estado, u.FechaCreacion, p.TipoDocumento,p.Documento,p.Nombre,p.Apellido, ");
                    sb.AppendLine(" p.FechaNacimiento, p.EstadoCivil, p.Procedencia, p.Extension, p.Nacionalidad ");
                    sb.AppendLine(" from persona p, USUARIO u ,TIPO_PERSONA tp ");
                    sb.AppendLine(" where tp.IdTipoPersona = u.IdTipoUsuario and u.IdPersona = p.IdPersona and u.FechaBorrado IS NULL  ");
           

                    SqlCommand cmd = new SqlCommand(sb.ToString(), oConexion);
                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Lista.Add(new Usuario()
                            {
                                IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                                
                                User = dr["Usuario"].ToString(),
                                Clave = dr["Clave"].ToString(),
                                Estado = Convert.ToBoolean(dr["Estado"]),

                                Pregunta = dr["Pregunta"].ToString(),
                                Respuesta = dr["Respuesta"].ToString(),

                                oTipoUsuario = new TipoUsuario() { IdTipoUsuario = Convert.ToInt32(dr["IdTipoUsuario"]), Descripcion = dr["Descripcion"].ToString() },

                                oPersona = new Persona()
                                {
                                    IdPersona = Convert.ToInt32(dr["IdPersona"]),
                                    TipoDocumento = dr["TipoDocumento"].ToString(),
                                    Documento = dr["Documento"].ToString(),
                                    Nombre = dr["Nombre"].ToString(),
                                    Apellido = dr["Apellido"].ToString(),
                                    Nacionalidad = dr["Nacionalidad"].ToString()
                                }

                            });
                        }
                    }

                }
                catch (Exception ex)
                {
                    Lista = new List<Usuario>();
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
                                        " Procedencia, Extension, Nacionalidad, FechaCreacion from persona where Documento = @Documento and IdTipoPersona = '3' ", oConexion);

                    cmd.Parameters.AddWithValue("@Documento", Documento);
                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        reader.Read();  // Lee la primera fila

                        // Asignamos los valores a las propiedades de objeto
                        objeto.IdPersona = reader.GetInt32(reader.GetOrdinal("IdPersona"));

                        objeto.TipoDocumento = reader.GetString(reader.GetOrdinal("TipoDocumento"));
                        objeto.Nacionalidad = reader.GetString(reader.GetOrdinal("Nacionalidad"));

                        objeto.Nombre = reader.GetString(reader.GetOrdinal("Nombre"));
                        objeto.Apellido = reader.GetString(reader.GetOrdinal("Apellido"));


                        objeto.FechaNacimiento = reader.GetDateTime(reader.GetOrdinal("FechaNacimiento"));
                        objeto.EstadoCivil = reader.GetString(reader.GetOrdinal("EstadoCivil"));

                        objeto.Procedencia = reader.GetString(reader.GetOrdinal("Procedencia"));
                        objeto.Extension = reader.GetString(reader.GetOrdinal("Extension"));

                        //objeto.FechaCreacion = reader.GetString(reader.GetOrdinal("FechaCreacion"));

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
                    SqlCommand cmd = new SqlCommand("  UPDATE USUARIO SET FechaBorrado = GETDATE() WHERE IdUsuario = @id", oConexion);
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



        public Usuario UsuarioExiste(string nombreUsuario, string documentoUsuario)
        {
            bool existe = false;
            int count = 0;

            Usuario PregResp = new Usuario();

            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("SELECT TOP 1 u.IdUsuario, u.Pregunta, u.Respuesta, p.Documento " +
                                                    " FROM USUARIO u, PERSONA p " +
                                                     " WHERE u.IdPersona = p.IdPersona AND u.Usuario = @nombreUsuario AND p.Documento = @documentoUsuario ", oConexion);

                    cmd.Parameters.AddWithValue("@nombreUsuario", nombreUsuario);
                    cmd.Parameters.AddWithValue("@documentoUsuario", documentoUsuario);
                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        reader.Read();  // Lee la primera fila

                        // Asignamos los valores a las propiedades de PregResp
                        PregResp.IdUsuario = reader.GetInt32(reader.GetOrdinal("IdUsuario"));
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




        public bool ClaveCambiada(int IdUsuario, string NuevaClave)
        {
            bool cambiado = false;


            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("UPDATE USUARIO SET Clave = @NuevaClave WHERE IdUsuario = @IdUsuario", oConexion);
                    cmd.Parameters.AddWithValue("@NuevaClave", NuevaClave); // Nueva clave que deseas asignar
                    cmd.Parameters.AddWithValue("@IdUsuario", IdUsuario);   // IdPersona del usuario
                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();

                    int filasAfectadas = cmd.ExecuteNonQuery(); // Ejecuta el UPDATE y devuelve el número de filas afectadas

                    if (filasAfectadas > 0) // Si al menos una fila fue modificada
                    {
                        cambiado = true;
                    }



                }
                catch (Exception ex)
                {
                    cambiado = false;
                }
            }
            return cambiado;
        }



    }
}