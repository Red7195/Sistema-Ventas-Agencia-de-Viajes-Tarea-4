using System.Collections.Generic;

namespace Sistema_de_Agencia_de_Viajes.Libreria
{
    public interface I_ADOVentasAgencia
    {
        bool existeConexion();
        int existePasaje(int idPasaje);
        int agregaPasaje(int idPasaje, int precioUnitario, string estadoPasaje, int idCliente, int idEjecutivo);
        int actualizaEstadoPasaje(int idPasaje, string estadoPasaje);
        int EliminarPasaje(int idPasaje);
        int ConsultarPasaje(int idPasaje);
        Pasaje obtenerDatosPasaje();
        int ConsultarTodosLosPasajes();
        List<Pasaje> obtenerListaPasajes();
        int ConsultarCantidadVentas();
        List<CantidadVentas> obtenerCantidadVentas();
        int ConsultarIngresosVentas();
        List<IngresosVentas> obtenerIngresosVentas();

    }
}
