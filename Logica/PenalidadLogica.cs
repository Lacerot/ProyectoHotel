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
    public class PenalidadLogica
    {
        // Instancia Singleton para acceso fácil
        private static PenalidadLogica _instancia = null;
        public static PenalidadLogica Instancia
        {
            get
            {
                if (_instancia == null)
                    _instancia = new PenalidadLogica();
                return _instancia;
            }
        }

        // Método para listar penalidades, opcionalmente filtrado por IdRecepcion
        public List<Penalidad> Listar(int idRecepcion = 0)
        {
            List<Penalidad> Lista = new List<Penalidad>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT Costo, Observacion, IdRecepcion FROM Penalidad"); // Selecciona solo Costo, Observacion y IdRecepcion
                    if (idRecepcion != 0)
                    {
                        query.AppendLine("WHERE IdRecepcion = @IdRecepcion"); // Añade filtro si se proporciona IdRecepcion
                    }

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.CommandType = CommandType.Text;

                    if (idRecepcion != 0)
                    {
                        cmd.Parameters.AddWithValue("@IdRecepcion", idRecepcion); // Añade el parámetro si se filtra
                    }

                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Lista.Add(new Penalidad()
                            {
                                // Asigna solo Costo y Observacion
                                Costo = Convert.ToDecimal(dr["Costo"]),
                                Observacion = dr["Observacion"].ToString(),
                                //IdRecepcion = Convert.ToInt32(dr["IdRecepcion"]) // También obtenemos IdRecepcion para el filtro
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Manejo de errores: Puedes loggear la excepción aquí
                    Lista = new List<Penalidad>(); // Devuelve una lista vacía en caso de error
                }
            }
            return Lista;
        }
    }
}
