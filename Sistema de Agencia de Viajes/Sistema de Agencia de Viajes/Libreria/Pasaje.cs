namespace Sistema_de_Agencia_de_Viajes.Libreria
{
    public class Pasaje
    {
        #region "Atributos"
        private int _idPasaje;
        private int _precioUnitario;
        private string _estadoPasaje;
        private int _idCliente;
        private int _idEjecutivo;
        #endregion
        #region "Constructores"
        public Pasaje()
        {
            _idPasaje = 0;
            _precioUnitario = 0;
            _estadoPasaje = string.Empty;
            _idCliente = 0;
            _idEjecutivo = 0;
        }
        public Pasaje(int idPasaje, int precioUnitario, string estadoPasaje, int idCliente, int idEjecutivo)
        {
            _idPasaje = idPasaje;
            _precioUnitario = precioUnitario;
            _estadoPasaje = estadoPasaje;
            _idCliente = idCliente;
            _idEjecutivo = idEjecutivo;
        }
        #endregion
        #region "Propiedades"
        public int IdPasaje 
        {
            get { return _idPasaje; }
            set { _idPasaje = value; }
        }
        public int PrecioUnitario
        {
            get { return _precioUnitario; }
            set { _precioUnitario = value; }
        }
        public string EstadoPasaje
        {
            get { return _estadoPasaje; }
            set { _estadoPasaje = value; }
        }
        public int IdCliente
        {
            get { return _idCliente; }
            set { _idCliente = value; }
        }
        public int IdEjecutivo
        {
            get { return _idEjecutivo; }
            set { _idEjecutivo= value; }
        }
        #endregion
        //Lo puse por costumbre pero no necesitamos métodos 
        #region "Métodos"
        #endregion
    }
}
