using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Sistema_de_Agencia_de_Viajes.Libreria
{
    public class ADOVentasAgencia : I_ADOVentasAgencia
    {
        SqlCommand comando = new SqlCommand();
        SqlDataReader lector;
        const string nombreServidor = "localhost";
        const string nombreBD = "Ventas";
        const string nombreUsuario = "";
        const string llave = "";
        const string cadenaConexion = "Data Source=" + nombreServidor +
            ";User ID=" + nombreUsuario +
            ";Password=" + llave +
            ";Initial Catalog=" + nombreBD;

        Pasaje objPasaje = new Pasaje();
        List<Pasaje> listaPasaje = new List<Pasaje>();
        List<CantidadVentas> listaCantidadVentas = new List<CantidadVentas>();
        List<IngresosVentas> listaIngresosVentas = new List<IngresosVentas>();

        public bool existeConexion()
        {
            SqlConnection conexion = new SqlConnection(cadenaConexion);
            using (conexion)
            {
                try
                {
                    conexion.Open();
                    return true;
                }
                catch (Exception)
                {
                    return false;
                }
                finally
                {
                    conexion.Close();
                }
            }
        }
        public int existePasaje(int idPasaje)
        {
            try
            {
                SqlConnection conexion = new SqlConnection(cadenaConexion);
                int estado = -2;
                if (existeConexion())
                {
                    conexion.Open();
                    comando = new SqlCommand("sp_existePasaje", conexion);
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.AddWithValue("idPasaje", idPasaje);
                    lector = comando.ExecuteReader();
                    lector.Read();
                    estado = lector.GetInt32(0);
                    return estado; // 1 = Existe o 0 = No existe
                }
                else
                {
                    return estado; // -2 = No hay conexion
                }
            }
            catch (Exception)
            {
                return -1; // -1 = Salto Exception
            }
        }
        public int agregaPasaje(int idPasaje, int precioUnitario, string estadoPasaje, int idCliente, int idEjecutivo)
        {
            try
            {
                SqlConnection conexion = new SqlConnection(cadenaConexion);
                int estado = -2;
                if (existeConexion())
                {
                    conexion.Open();
                    comando = new SqlCommand("sp_agregaPasaje", conexion);
                    comando.CommandType = CommandType.StoredProcedure;

                    // Parámetros del procedimiento
                    comando.Parameters.AddWithValue("idPasaje", idPasaje);
                    comando.Parameters.AddWithValue("PrecioUnitario", precioUnitario);
                    comando.Parameters.AddWithValue("Estado", estadoPasaje);
                    comando.Parameters.AddWithValue("idCliente", idCliente);
                    comando.Parameters.AddWithValue("idEjecutivo", idEjecutivo);
                    comando.ExecuteNonQuery();
                    return 1;
                }
                else
                {
                    return estado; // -2 = No hay conexión
                }
            }
            catch (Exception)
            {
                return -1;
            }
        }
        public int actualizaEstadoPasaje(int idPasaje, string estadoPasaje)
        {
            try
            {
                SqlConnection conexion = new SqlConnection(cadenaConexion);
                int estado = -2;
                if (existeConexion())
                {
                    conexion.Open();
                    comando = new SqlCommand("sp_actualizaEstadoPasaje", conexion);
                    comando.CommandType = CommandType.StoredProcedure;

                    // Parámetros del procedimiento
                    comando.Parameters.AddWithValue("@idPasaje", idPasaje);
                    comando.Parameters.AddWithValue("@Estado", estadoPasaje);
                    comando.ExecuteNonQuery();
                    return 1;
                }
                else
                {
                    return estado; // -2 = No hay conexión
                }
            }
            catch (Exception)
            {
                return -1;
            }

        }
        public int EliminarPasaje(int idPasaje)
        {
            try
            {
                SqlConnection conexion = new SqlConnection(cadenaConexion);
                int estado = -2;
                if (existeConexion())
                {
                    conexion.Open();
                    comando = new SqlCommand("sp_eliminaPasaje", conexion);
                    comando.CommandType = CommandType.StoredProcedure;

                    // Parámetros del procedimiento
                    comando.Parameters.AddWithValue("@idPasaje", idPasaje);
                    estado = comando.ExecuteNonQuery();
                    return 1;
                }
                else
                {
                    return estado; // -2 = No hay conexión
                }
            }
            catch (Exception)
            {
                return -1;
            }

        }
        public int ConsultarPasaje(int idPasaje)
        {
            try
            {
                SqlConnection conexion = new SqlConnection(cadenaConexion);
                int estado = -2;
                if (existeConexion())
                {
                    conexion.Open();
                    comando = new SqlCommand("sp_consultarPasaje", conexion);
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.AddWithValue("idPasaje", idPasaje);
                    lector = comando.ExecuteReader();
                    lector.Read();
                    objPasaje.IdPasaje = lector.GetInt32(0);
                    objPasaje.PrecioUnitario = lector.GetInt32(1);
                    objPasaje.EstadoPasaje = lector.GetString(2);
                    objPasaje.IdCliente = lector.GetInt32(3);
                    objPasaje.IdEjecutivo = lector.GetInt32(4);
                    return estado; // 1 = Existe o 0 = No existe
                }
                else
                {
                    return estado; // -2 = No hay conexion
                }
            }
            catch (Exception)
            {
                return -1; // -1 = Salto Exception
            }
        }
        public Pasaje obtenerDatosPasaje()
        {
            return objPasaje;
        }
        public int ConsultarTodosLosPasajes()
        {
            try
            {
                SqlConnection conexion = new SqlConnection(cadenaConexion);
                int estado = -2;
                if (existeConexion())
                {
                    conexion.Open();
                    comando = new SqlCommand("sp_consultarTodosLosPasajes", conexion);
                    comando.CommandType = CommandType.StoredProcedure;
                    lector = comando.ExecuteReader();
                    listaPasaje.Clear();
                    while (lector.Read())
                    {
                        Pasaje objPasaje = new Pasaje();
                        objPasaje.IdPasaje = lector.GetInt32(0);
                        objPasaje.PrecioUnitario = lector.GetInt32(1);
                        objPasaje.EstadoPasaje = lector.GetString(2);
                        objPasaje.IdCliente = lector.GetInt32(3);
                        objPasaje.IdEjecutivo = lector.GetInt32(4);
                        listaPasaje.Add(objPasaje);
                    }
                    if (lector.HasRows)
                    {
                        return 1; // 1 = Ok Consulta
                    }
                    else
                    {
                        return 0; // 0 = No tiene Filas
                    }
                }
                else
                {
                    return estado; // No hay conexion BD
                }
            }
            catch (Exception)
            {
                return -1; ; // Exception
            }
        }
        public List<Pasaje> obtenerListaPasajes()
        {
            return listaPasaje;
        }
        public int ConsultarCantidadVentas()
        {
            try
            {
                SqlConnection conexion = new SqlConnection(cadenaConexion);
                if (existeConexion())
                {
                    conexion.Open();
                    SqlCommand comando = new SqlCommand("sp_cantidadVentas", conexion);
                    comando.CommandType = CommandType.StoredProcedure;

                    SqlDataReader reader = comando.ExecuteReader();
                    listaCantidadVentas = new List<CantidadVentas>();

                    while (reader.Read())
                    {
                        CantidadVentas reporte = new CantidadVentas
                        {
                            EstadoCantidad = reader["Estado"].ToString(),
                            Nacionales = reader["Nacionales"].ToString(),
                            Internacionales = reader["Internacionales"].ToString(),
                            Total = reader["Total"].ToString(),
                            Porcentaje = reader["%"].ToString(),
                        };
                        listaCantidadVentas.Add(reporte);
                    }

                    reader.Close();
                    conexion.Close();
                    return 1; // éxito
                }
                else
                {
                    return 0; // no hay conexión
                }
            }
            catch (Exception)
            {
                return -1; // error
            }
        }
        public List<CantidadVentas> obtenerCantidadVentas()
        {
            return listaCantidadVentas;
        }
        public int ConsultarIngresosVentas()
        {
            try
            {
                SqlConnection conexion = new SqlConnection(cadenaConexion);
                if (existeConexion())
                {
                    conexion.Open();
                    SqlCommand comando = new SqlCommand("sp_ingresosVentas", conexion);
                    comando.CommandType = CommandType.StoredProcedure;

                    SqlDataReader reader = comando.ExecuteReader();
                    listaIngresosVentas = new List<IngresosVentas>();

                    while (reader.Read())
                    {
                        IngresosVentas reporte = new IngresosVentas
                        {
                            EstadoIngresos = reader["Estado"].ToString(),
                            Nacionales = reader["Nacionales"].ToString(),
                            Internacionales = reader["Internacionales"].ToString(),
                            Total = reader["Total"].ToString(),
                            Porcentaje = reader["%"].ToString(),
                        };
                        listaIngresosVentas.Add(reporte);
                    }

                    reader.Close();
                    conexion.Close();
                    return 1; // éxito
                }
                else
                {
                    return 0; // no hay conexión
                }
            }
            catch (Exception)
            {
                return -1; // error
            }
        }
        public List<IngresosVentas> obtenerIngresosVentas()
        {
            return listaIngresosVentas;
        }

    }
}
