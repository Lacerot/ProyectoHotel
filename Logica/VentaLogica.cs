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
    public class VentaLogica
    {
        private static VentaLogica instancia = null;

        public VentaLogica()
        {

        }

        public static VentaLogica Instancia
        {
            get
            {
                if (instancia == null)
                {
                    instancia = new VentaLogica();
                }

                return instancia;
            }
        }

        public List<Venta> Listar()
        {
            List<Venta> Lista = new List<Venta>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("select IdVenta,IdRecepcion,Total,Estado from venta", oConexion);
                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Lista.Add(new Venta()
                            {
                                IdVenta = Convert.ToInt32(dr["IdVenta"]),
                                oRecepcion = new Recepcion() { IdRecepcion = Convert.ToInt32(dr["IdRecepcion"]) },
                                Total = Convert.ToDecimal(dr["Total"].ToString()),
                                Estado = dr["Estado"].ToString()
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




        //public List<Venta> ListarVenta()
        //{
        //    List<Venta> Lista = new List<Venta>();
        //    using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
        //    {
        //        try
        //        {
        //            SqlCommand cmd = new SqlCommand("select IdVenta,IdRecepcion,Total,Estado from venta", oConexion);
        //            cmd.CommandType = CommandType.Text;

        //            oConexion.Open();
        //            using (SqlDataReader dr = cmd.ExecuteReader())
        //            {
        //                while (dr.Read())
        //                {
        //                    Lista.Add(new Venta()
        //                    {
        //                        IdVenta = Convert.ToInt32(dr["IdVenta"]),
        //                        oRecepcion = new Recepcion() { IdRecepcion = Convert.ToInt32(dr["IdRecepcion"]) },
        //                        Total = Convert.ToDecimal(dr["Total"].ToString()),
        //                        Estado = dr["Estado"].ToString()
        //                    });
        //                }
        //            }

        //        }
        //        catch (Exception ex)
        //        {
        //            Lista = new List<Venta>();
        //        }
        //    }
        //    return Lista;
        //}


        public bool RegistrarProducto(Venta objeto)
        {
            bool respuesta = true;

            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                oConexion.Open();
                SqlTransaction objTransacion = oConexion.BeginTransaction();

                try
                {
                    // 1️⃣ Insertar la venta y obtener el Id
                    SqlCommand cmdVenta = new SqlCommand(
                        "INSERT INTO VENTA(IdRecepcion, Total, Estado) VALUES (@IdRecepcion, @Total, @Estado); " +
                        "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                        oConexion, objTransacion
                    );

                    cmdVenta.Parameters.AddWithValue("@IdRecepcion", objeto.oRecepcion.IdRecepcion);
                    cmdVenta.Parameters.AddWithValue("@Total", objeto.Total);
                    cmdVenta.Parameters.AddWithValue("@Estado", objeto.Estado);

                    int idventa = (int)cmdVenta.ExecuteScalar();

                    if (idventa == 0)
                    {
                        objTransacion.Rollback();
                        return false;
                    }

                    // 2️⃣ Insertar detalle venta y actualizar stock
                    foreach (DetalleVenta dv in objeto.oDetalleVenta)
                    {
                        // Insertar detalle
                        SqlCommand cmdDetalle = new SqlCommand(
                            "INSERT INTO DETALLE_VENTA(IdVenta, IdProducto, Cantidad, SubTotal, IdUsuario) " +
                            "VALUES (@IdVenta, @IdProducto, @Cantidad, @SubTotal, @IdUsuario)",
                            oConexion, objTransacion
                        );

                        cmdDetalle.Parameters.AddWithValue("@IdVenta", idventa);
                        cmdDetalle.Parameters.AddWithValue("@IdProducto", dv.oProducto.IdProducto);
                        cmdDetalle.Parameters.AddWithValue("@Cantidad", dv.Cantidad);
                        cmdDetalle.Parameters.AddWithValue("@SubTotal", dv.SubTotal);
                        cmdDetalle.Parameters.AddWithValue("@IdUsuario", objeto.oRecepcion.IdUsuario);

                        cmdDetalle.ExecuteNonQuery();

                        // Actualizar stock del producto
                        SqlCommand cmdStock = new SqlCommand(
                            "UPDATE PRODUCTO SET Cantidad = Cantidad - @Cantidad WHERE IdProducto = @IdProducto",
                            oConexion, objTransacion
                        );

                        cmdStock.Parameters.AddWithValue("@Cantidad", dv.Cantidad);
                        cmdStock.Parameters.AddWithValue("@IdProducto", dv.oProducto.IdProducto);

                        cmdStock.ExecuteNonQuery();
                    }

                    // 3️⃣ Confirmar transacción
                    objTransacion.Commit();
                    respuesta = true;
                }
                catch (Exception ex)
                {
                    objTransacion.Rollback();
                    respuesta = false;
                }
            }

            return respuesta;
        }



        public bool RegistrarServicio(Venta objeto)
        {
            bool respuesta = false;

            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                oConexion.Open();
                SqlTransaction objTransacion = oConexion.BeginTransaction();

                try
                {
                    // 1️⃣ Insertar la venta y obtener el Id
                    SqlCommand cmdVenta = new SqlCommand(
                        @"INSERT INTO VENTA(IdRecepcion, Total, Estado) 
                  VALUES (@IdRecepcion, @Total, @Estado);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);",
                        oConexion, objTransacion
                    );

                    cmdVenta.Parameters.AddWithValue("@IdRecepcion", objeto.oRecepcion.IdRecepcion);
                    cmdVenta.Parameters.AddWithValue("@Total", objeto.Total);
                    cmdVenta.Parameters.AddWithValue("@Estado", objeto.Estado);

                    int idventa = Convert.ToInt32(cmdVenta.ExecuteScalar());

                    if (idventa <= 0)
                    {
                        objTransacion.Rollback();
                        return false;
                    }

                    // 2️⃣ Insertar detalle de servicio
                    foreach (DetalleVenta dv in objeto.oDetalleVenta)
                    {
                        if (dv.oServicio == null)
                            throw new Exception("El detalle no contiene un servicio válido.");

                        SqlCommand cmdDetalle = new SqlCommand(
                            @"INSERT INTO DETALLE_SERVICIO(IdVenta, IdServicio, Total, IdUsuario)
                      VALUES (@IdVenta, @IdServicio, @Total, @IdUsuario)",
                            oConexion, objTransacion
                        );

                        cmdDetalle.Parameters.AddWithValue("@IdVenta", idventa);
                        cmdDetalle.Parameters.AddWithValue("@IdServicio", dv.oServicio.IdServicio);
                        cmdDetalle.Parameters.AddWithValue("@Total", dv.SubTotal);
                        cmdDetalle.Parameters.AddWithValue("@IdUsuario", objeto.oRecepcion.IdUsuario);

                        cmdDetalle.ExecuteNonQuery();
                    }

                    objTransacion.Commit();
                    respuesta = true;
                }
                catch (Exception ex)
                {
                    objTransacion.Rollback();
                    // Opcional: loguear ex.Message para ver el error exacto
                    respuesta = false;
                }
            }

            return respuesta;
        }



        public List<Venta> ListarVenta(int IdRecepcion) // El método ahora devuelve una lista de Penalidad
        {
            List<Venta> Lista = new List<Venta>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    // Selecciona todas las columnas relevantes de la tabla Penalidad
                    query.AppendLine("SELECT v.IdVenta, p.IdProducto, d.IdDetalleVenta, p.Nombre, p.Detalle, d.Cantidad, p.Precio, v.Estado, d.SubTotal");
                    query.AppendLine("FROM VENTA v");
                    query.AppendLine("INNER JOIN DETALLE_VENTA d ON v.IdVenta = d.IdVenta");
                    query.AppendLine("INNER JOIN PRODUCTO p ON p.IdProducto = d.IdProducto");
                    query.AppendLine("WHERE v.IdRecepcion = @IdRecepcion");
                    query.AppendLine(" AND d.FechaBorrado IS NULL ");

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.Parameters.AddWithValue("@IdRecepcion", IdRecepcion);
                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Lista.Add(new Venta()
                            {
                                IdVenta = Convert.ToInt32(dr["IdVenta"]),
                                Estado = dr["Estado"].ToString(),

                                oDetalleVent = new DetalleVenta()
                                {
                                    IdDetalleVenta = Convert.ToInt32(dr["IdDetalleVenta"]),
                                    Cantidad = Convert.ToInt32(dr["Cantidad"]),
                                    SubTotal = Convert.ToDecimal(dr["SubTotal"]),

                                    oProducto = new Producto()
                                    {
                                        IdProducto = Convert.ToInt32(dr["IdProducto"]),
                                        Nombre = dr["Nombre"].ToString(),
                                        Detalle = dr["Detalle"].ToString(),
                                        Precio = Convert.ToDecimal(dr["Precio"]),
                                    }
                                }
                                // Mapea los datos del SqlDataReader a las propiedades del objeto Penalidad
                                //IdPenalidad = Convert.ToInt32(dr["IdPenalidad"]),
                                //IdRecepcion = Convert.ToInt32(dr["IdRecepcion"]),
                                //Costo = Convert.ToDecimal(dr["Costo"]),
                                //Observacion = dr["Observacion"].ToString(),
                                //Fecha = Convert.ToDateTime(dr["Fecha"]),
                                //IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                                //Estado = Convert.ToBoolean(dr["Estado"])
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    // En caso de error, la lista se inicializa vacía
                    Lista = new List<Venta>();
                    // Aquí podrías loggear la excepción 'ex' para depuración
                }
            }
            return Lista;
        }



        public List<Venta> ListarServicio(int IdRecepcion) // El método ahora devuelve una lista de Penalidad
        {
            List<Venta> Lista = new List<Venta>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.CN))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    // Selecciona todas las columnas relevantes de la tabla Penalidad
                    query.AppendLine(" select v.IdVenta, s.IdServicio, d.IdDetalleServicio, s.Nombre, s.Detalle, s.Precio, v.Estado, d.Total  ");
                    query.AppendLine(" from VENTA v, SERVICIO s, DETALLE_SERVICIO d  ");
                    query.AppendLine(" where s.IdServicio = d.IdServicio and v.IdVenta = d.IdVenta AND v.IdRecepcion = @IdRecepcion ");
                    query.AppendLine(" AND d.FechaBorrado IS NULL ");

                    SqlCommand cmd = new SqlCommand(query.ToString(), oConexion);
                    cmd.Parameters.AddWithValue("@IdRecepcion", IdRecepcion);
                    cmd.CommandType = CommandType.Text;

                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Lista.Add(new Venta()
                            {
                                IdVenta = Convert.ToInt32(dr["IdVenta"]),
                                Estado = dr["Estado"].ToString(),

                                oDetalleVent = new DetalleVenta()
                                {
                                    IdDetalleVenta = Convert.ToInt32(dr["IdDetalleServicio"]),
                                    Total = Convert.ToDecimal(dr["Total"]),

                                    oServicio = new Servicio()
                                    {
                                        IdServicio = Convert.ToInt32(dr["IdServicio"]),
                                        Nombre = dr["Nombre"].ToString(),
                                        Detalle = dr["Detalle"].ToString(),
                                        Precio = Convert.ToDecimal(dr["Precio"]),
                                    }
                                }
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    // En caso de error, la lista se inicializa vacía
                    Lista = new List<Venta>();
                    // Aquí podrías loggear la excepción 'ex' para depuración
                }
            }
            return Lista;
        }

    }
}