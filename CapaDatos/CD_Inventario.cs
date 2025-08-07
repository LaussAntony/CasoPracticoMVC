using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;
using System.Data.SqlClient;
using System.Data;

namespace CapaDatos
{
    public class CD_Inventario
    {
        public List<MOV_INVENTARIO> Listar()
        {
            List<MOV_INVENTARIO> lista = new List<MOV_INVENTARIO>();
            try {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cn))
                {
                    string query = "select ID,COD_CIA,COMPANIA_VENTA_3,ALMACEN_VENTA,TIPO_MOVIMIENTO,TIPO_DOCUMENTO,NRO_DOCUMENTO from dbo.MOV_INVENTARIO";
                    SqlCommand cmd = new SqlCommand(query, oconexion);
                    cmd.CommandType = CommandType.Text;

                    oconexion.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read()) {
                            lista.Add(
                                new MOV_INVENTARIO()
                                {
                                    ID = Convert.ToInt32(dr["ID"]),
                                    COD_CIA = dr["COD_CIA"].ToString(),
                                    COMPANIA_VENTA_3 = dr["COMPANIA_VENTA_3"].ToString(),
                                    ALMACEN_VENTA = dr["ALMACEN_VENTA"].ToString(),
                                    TIPO_MOVIMIENTO = dr["TIPO_MOVIMIENTO"].ToString(),
                                    TIPO_DOCUMENTO = dr["TIPO_DOCUMENTO"].ToString(),
                                    NRO_DOCUMENTO = dr["NRO_DOCUMENTO"].ToString()
                                }
                                );
                        }
                    }
                }
            }
            catch
            {
                lista = new List<MOV_INVENTARIO>();
            }

            return lista;
        }

        public string fnListaInventario(DateTime fechaInicio, DateTime fechaFin, string tipoMovimiento, string nroDocumento)
        {
            string sResutlado = "";
            SqlConnection cn = new SqlConnection(Conexion.cn);
            try
            {
                SqlCommand cmd = new SqlCommand("dbo.spListaInventario", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@fechaInicio", SqlDbType.Date).Value = fechaInicio;
                cmd.Parameters.Add("@fechaFin", SqlDbType.Date).Value = fechaFin;
                cmd.Parameters.Add("@tipoMovimiento", SqlDbType.VarChar).Value = tipoMovimiento;
                cmd.Parameters.Add("@nroDocumento", SqlDbType.VarChar).Value = nroDocumento;
                cn.Open();
                sResutlado = Convert.ToString(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                cn.Close();
            }
            return sResutlado;
        }

        public string fnGuardarInventario(string nombre, string compania, string direccion, string tipo, string serie, string correlativo)
        {
            string sResutlado = "";
            SqlConnection cn = new SqlConnection(Conexion.cn);
            try
            {
                SqlCommand cmd = new SqlCommand("dbo.sp_registro_producto", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@nombre", SqlDbType.VarChar).Value = nombre;
                cmd.Parameters.Add("@compania", SqlDbType.VarChar).Value = compania;
                cmd.Parameters.Add("@direccion", SqlDbType.VarChar).Value = direccion;
                cmd.Parameters.Add("@tipo", SqlDbType.VarChar).Value = tipo;
                cmd.Parameters.Add("@serie", SqlDbType.VarChar).Value = serie;
                cmd.Parameters.Add("@correlativo", SqlDbType.VarChar).Value = correlativo;
                cn.Open();
                sResutlado = Convert.ToString(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                cn.Close();
            }
            return sResutlado;
        }

        public string fnActualizarInventario(int id,string compania, string direccion, string tipo)
        {
            string sResutlado = "";
            SqlConnection cn = new SqlConnection(Conexion.cn);
            try
            {
                SqlCommand cmd = new SqlCommand("dbo.sp_actualizar_producto", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@compania", SqlDbType.VarChar).Value = compania;
                cmd.Parameters.Add("@direccion", SqlDbType.VarChar).Value = direccion;
                cmd.Parameters.Add("@tipo", SqlDbType.VarChar).Value = tipo;
                cn.Open();
                sResutlado = Convert.ToString(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                cn.Close();
            }
            return sResutlado;
        }

        public string fnEliminarInventario(int id)
        {
            string sResutlado = "";
            SqlConnection cn = new SqlConnection(Conexion.cn);
            try
            {
                SqlCommand cmd = new SqlCommand("dbo.sp_eliminar_producto", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cn.Open();
                sResutlado = Convert.ToString(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                cn.Close();
            }
            return sResutlado;
        }
    }
}
