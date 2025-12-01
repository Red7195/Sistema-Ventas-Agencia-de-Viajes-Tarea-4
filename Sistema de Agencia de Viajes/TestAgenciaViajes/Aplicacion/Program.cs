using System;
using System.Collections.Generic;
using TestAgenciaViajes.Libreria;

namespace TestAgenciaViajes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region "Prueba De Conexión"
            //test de Conexión
            //instanciar objeto de la clase ADOVentasAgencia
            ADOVentasAgencia objADOVentasAgencia = new ADOVentasAgencia();
            if (objADOVentasAgencia.existeConexion())
            {
                Console.WriteLine("Se establecio Conexión");
            }
            else
            {
                Console.WriteLine("No se establecio Conexión...");
            }
            #endregion
            #region "Verificado Pasaje Existe"
            // test Para Verificar si existe un pasaje
            int idPasaje = 10;
            int opcion = objADOVentasAgencia.existePasaje(idPasaje);
            switch (opcion)
            {
                case 0:
                    Console.WriteLine("El Pasaje no Existe");
                    break;
                case 1:
                    Console.WriteLine("El Pasaje Existe");
                    break;
                default:
                    Console.WriteLine("Consulta NO EFECTUADA, ERROR DE CONEXIÓN....");
                    break;
            }
            #endregion
            #region "Agregar un Pasaje"
            //Testeo de Agregar Pasaje
            idPasaje = 1;
            int precioUnitario = 122152;
            string estadoPasaje = "Vendido";
            int idCliente = 11;
            int idEjecutivo = 1;

            opcion = objADOVentasAgencia.agregaPasaje(idPasaje, precioUnitario, estadoPasaje, idCliente, idEjecutivo);
            if (opcion == 1)
            {
                Console.WriteLine("El Pasaje se Ha Agregado Correctamente");
            }
            else
            {
                Console.WriteLine("El Pasaje no se Ha Agregado...");
            }
            #endregion
            #region "Actualizar Un Pasaje"
            //Testeo de Actualizar Estado del Pasaje
            idPasaje = 14;
            estadoPasaje = "Cancelado";
            opcion = objADOVentasAgencia.actualizaEstadoPasaje(idPasaje, estadoPasaje);
            switch (opcion)
            {
                case 0: 
                    Console.WriteLine("Pasaje No Existe");
                    break;
                case 1:
                    Console.WriteLine("Pasaje Actualizado Correctamente");
                    break;
                case -1:
                    Console.WriteLine("Error Porfavor Reintentalo....");
                    break;
                default:
                    Console.WriteLine("Error De Conexión....");
                    break;      
            }
            #endregion
            #region "Eliminar un Pasaje"
            //Testeo de Eliminacion de un Pasaje en la columna
            idPasaje = 0;
            opcion = objADOVentasAgencia.EliminarPasaje(idPasaje);
            switch (opcion)
            {
                case 0:
                    Console.WriteLine("Pasaje No Existe");
                    break;
                case 1:
                    Console.WriteLine("Pasaje Eliminado Correctamente");
                    break;
                case -1:
                    Console.WriteLine("Error Porfavor Reintentalo....");
                    break;
                default :
                    Console.WriteLine("Error De Conexión, Reintentalo....");
                    break;
            }
            #endregion
            #region "Consultar Por un Pasaje"
            //Testeo de Mostrar Consulta de Un Pasaje
            idPasaje = 11;
            opcion = objADOVentasAgencia.ConsultarPasaje(idPasaje);
            switch (opcion)
            {
                case 0:
                    Console.WriteLine("Pasaje No Existe");
                    break;
                case 1:
                    Pasaje objPasaje = new Pasaje();
                    objPasaje = objADOVentasAgencia.obtenerDatosPasaje();
                    Console.WriteLine("");
                    Console.WriteLine("DATOS DEL PASAJE");
                    Console.WriteLine("");
                    Console.WriteLine("idPasaje         : {0}", objPasaje.IdPasaje);
                    Console.WriteLine("PrecioUnitario   : {0}", objPasaje.PrecioUnitario);
                    Console.WriteLine("EstadoPasaje     : {0}", objPasaje.EstadoPasaje);
                    Console.WriteLine("idCliente        : {0}", objPasaje.IdCliente);
                    Console.WriteLine("idEjecutivo      : {0}", objPasaje.IdEjecutivo);
                    break;
                case -1:
                    Console.WriteLine("Error Porfavor Reintentalo....");
                    break;
                default:
                    Console.WriteLine("Error De Conexión, Reintentalo....");
                    break;
            }
            #endregion
            #region "Consultar por todos los Pasaje"
            //Testeo de Mostrar Consulta de todos los Pasaje
            opcion = objADOVentasAgencia.ConsultarTodosLosPasajes();
            switch (opcion)
            {
                case 0:
                    Console.WriteLine("Lista No Consultada");
                    break;
                case 1:
                    List<Pasaje> listaPasaje = new List<Pasaje>();
                    listaPasaje = objADOVentasAgencia.obtenerListaPasajes();
                    Console.WriteLine("");
                    Console.WriteLine("LISTADO DE PASAJES");
                    Console.WriteLine("");
                    Console.WriteLine("");
                    for (int i = 0; i < listaPasaje.Count; i++)
                    {
                        Pasaje objPasaje = new Pasaje();
                        objPasaje = listaPasaje[i];
                        Console.WriteLine("idPasaje         : {0}", objPasaje.IdPasaje);
                        Console.WriteLine("PrecioUnitario   : {0}", objPasaje.PrecioUnitario);
                        Console.WriteLine("EstadoPasaje     : {0}", objPasaje.EstadoPasaje);
                        Console.WriteLine("idCliente        : {0}", objPasaje.IdCliente);
                        Console.WriteLine("idEjecutivo      : {0}", objPasaje.IdEjecutivo);
                        Console.WriteLine("");
                        Console.WriteLine("");
                    }
                    break;
                case -1:
                    Console.WriteLine("Error Porfavor Reintentalo....");
                    break;
                default:
                    Console.WriteLine("Error De Conexión, Reintentalo....");
                    break;
            }
            #endregion
            #region "Consultar Cantidad Ventas"
            //Testeo de Mostrar Consulta Cantidad de Ventas
            opcion = objADOVentasAgencia.ConsultarCantidadVentas();
            switch (opcion)
            {
                case 0:
                    Console.WriteLine("Lista No Consultada");
                    break;
                case 1:
                    List<CantidadVentas> listaCantidadVentas = new List<CantidadVentas>();
                    listaCantidadVentas = objADOVentasAgencia.obtenerCantidadVentas();
                    Console.WriteLine("");
                    Console.WriteLine("CANTIDAD VENTAS");
                    Console.WriteLine("");
                    Console.WriteLine("");
                    for (int i = 0; i < listaCantidadVentas.Count; i++)
                    {
                        CantidadVentas objCantidadVentas = new CantidadVentas();
                        objCantidadVentas = listaCantidadVentas[i];
                        Console.WriteLine("Estado           : {0}", objCantidadVentas.EstadoCantidad); 
                        Console.WriteLine("Nacionales       : {0}", objCantidadVentas.Nacionales);
                        Console.WriteLine("Internacionales  : {0}", objCantidadVentas.Internacionales);
                        Console.WriteLine("Total            : {0}", objCantidadVentas.Total);
                        Console.WriteLine("%                : {0}", objCantidadVentas.Porcentaje);
                        Console.WriteLine("");
                        Console.WriteLine("");
                    }
                    break;
                case -1:
                    Console.WriteLine("Error Porfavor Reintentalo....");
                    break;
                default:
                    Console.WriteLine("Error De Conexión, Reintentalo....");
                    break;
            }
            #endregion
            #region "Consultar Ingresos Ventas"
            //Testeo de Mostrar Consulta Ingresos Totales de Ventas
            opcion = objADOVentasAgencia.ConsultarIngresosVentas();
            switch (opcion)
            {
                case 0:
                    Console.WriteLine("Lista No Consultada");
                    break;
                case 1:
                    List<IngresosVentas> listaIngresosVentas = new List<IngresosVentas>();
                    listaIngresosVentas = objADOVentasAgencia.obtenerIngresosVentas();
                    Console.WriteLine("");
                    Console.WriteLine("INGRESOS DE VENTAS");
                    Console.WriteLine("");
                    Console.WriteLine("");
                    for (int i = 0; i < listaIngresosVentas.Count; i++)
                    {
                        IngresosVentas objIngresosVentas = new IngresosVentas();
                        objIngresosVentas = listaIngresosVentas[i];
                        Console.WriteLine("Estado           : {0}", objIngresosVentas.EstadoIngresos);
                        Console.WriteLine("Nacionales       : {0}", objIngresosVentas.Nacionales);
                        Console.WriteLine("Internacionales  : {0}", objIngresosVentas.Internacionales);
                        Console.WriteLine("Total            : {0}", objIngresosVentas.Total);
                        Console.WriteLine("%                : {0}", objIngresosVentas.Porcentaje);
                        Console.WriteLine("");
                        Console.WriteLine("");
                    }
                    break;
                case -1:
                    Console.WriteLine("Error Porfavor Reintentalo....");
                    break;
                default:
                    Console.WriteLine("Error De Conexión, Reintentalo....");
                    break;
            }
            #endregion
        }
    }
}
