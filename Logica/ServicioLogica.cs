using ProyectoHotel.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;

namespace ProyectoHotel.Logica
{
    public class ServicioLogica
    {
        private static ServicioLogica instancia = null;

        public ServicioLogica()
        {

        }

        public static ServicioLogica Instancia
        {
            get
            {
                if (instancia == null)
                {
                    instancia = new ServicioLogica();
                }

                return instancia;
            }
        }

        public bool Registrar(Servicio oServicio)
        {
            bool respuesta = true;
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {

                    SqlCommand cmd = new SqlCommand("sp_RegistrarServicio", oConexion);
                    cmd.Parameters.AddWithValue("Nombre", oServicio.Nombre);
                    cmd.Parameters.AddWithValue("Detalle", oServicio.Detalle);
                    cmd.Parameters.AddWithValue("Precio", Convert.ToDecimal(oServicio.PrecioTexto,new CultureInfo("es-PE")));
                    //cmd.Parameters.AddWithValue("Cantidad", oServicio.Cantidad);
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

        public bool Modificar(Servicio oServicio)
        {
            bool respuesta = true;
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("sp_ModificarServicio", oConexion);
                    cmd.Parameters.AddWithValue("IdServicio", oServicio.IdServicio);
                    cmd.Parameters.AddWithValue("Nombre", oServicio.Nombre);
                    cmd.Parameters.AddWithValue("Detalle", oServicio.Detalle);
                    cmd.Parameters.AddWithValue("Precio", Convert.ToDecimal(oServicio.PrecioTexto, new CultureInfo("es-PE")));
                    //cmd.Parameters.AddWithValue("Cantidad", oProducto.Cantidad);
                    cmd.Parameters.AddWithValue("Estado", oServicio.Estado);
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


        public List<Servicio> Listar()
        {
            List<Servicio> Lista = new List<Servicio>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("select IdServicio,Nombre,Detalle,Precio,Estado, CONVERT(VARCHAR, FechaCreacion, 103) AS FechaCreacionTexto from SERVICIO WHERE FechaBorrado IS NULL ", oConexion);

                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Lista.Add(new Servicio()
                            {
                                IdServicio = Convert.ToInt32(dr["IdServicio"]),
                                Nombre = dr["Nombre"].ToString(),
                                Detalle = dr["Detalle"].ToString(),
                                Precio = Convert.ToDecimal(dr["Precio"].ToString()),
                                //Cantidad = Convert.ToInt32(dr["Cantidad"].ToString()),
                                Estado = Convert.ToBoolean(dr["Estado"]),
                                FechaCreacionTexto = dr["FechaCreacionTexto"].ToString()
                            });
                        }
                    }

                }
                catch (Exception ex)
                {
                    Lista = new List<Servicio>();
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
                    SqlCommand cmd = new SqlCommand("UPDATE SERVICIO  SET FechaBorrado = GETDATE(), Estado = 0  WHERE IdServicio = @id", oConexion);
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
    }
}