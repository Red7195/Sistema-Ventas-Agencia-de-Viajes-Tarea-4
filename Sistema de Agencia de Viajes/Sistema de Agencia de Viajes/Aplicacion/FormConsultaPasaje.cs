using Sistema_de_Agencia_de_Viajes.Libreria;
using System;
using System.Collections.Generic;
using System.Windows.Forms;


namespace Sistema_de_Agencia_de_Viajes.Aplicacion
{
    public partial class FormConsultaPasaje : Form
    {
        public FormConsultaPasaje()
        {
            InitializeComponent();
        }

        private void FormConsultaPasaje_Load(object sender, EventArgs e)
        {
            Restablecer();
            DesHabilitar();
        }
        public void Restablecer()
        {
            tb_idPasaje.Clear();
            tb_PrecioUnitario.Clear();
            tb_idCliente.Clear();
            tb_idEjecutivo.Clear();
            tb_EstadoPasaje.Clear();
            tb_idPasaje.Focus();
        }
        public void DesHabilitar()
        {
            b_Restablecer.Enabled = false;
            b_Consultar.Enabled = false;
        }
        private void b_Cerrar_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
        private void Condiciones(object sender, EventArgs e)
        {
            //este metodo hace que el boton agregar quede deshabilitado hasta que se llenen todos los campos de los textbox
            //y el boton Restablecer queda bloqueado hasta que almenos llenes uno de los campos.
            if (!string.IsNullOrWhiteSpace(tb_idPasaje.Text) ||
                !string.IsNullOrWhiteSpace(tb_PrecioUnitario.Text) ||
                !string.IsNullOrWhiteSpace(tb_idCliente.Text) ||
                !string.IsNullOrWhiteSpace(tb_idEjecutivo.Text) ||
                !string.IsNullOrWhiteSpace(tb_EstadoPasaje.Text))
            {
                b_Restablecer.Enabled = true;
            }
            else
            {
                b_Restablecer.Enabled = false;
            }
            if (!string.IsNullOrWhiteSpace(tb_idPasaje.Text))
            {
                b_Consultar.Enabled = true;
            }
            else
            {
                b_Consultar.Enabled = false;
            }
        }
        private void b_Restablecer_Click(object sender, EventArgs e)
        {
            Restablecer();
            DesHabilitar();
        }
        private void b_Consultar_Click(object sender, EventArgs e)
        {
            ValidaDatos objVD = new ValidaDatos();

            // Validacion de la id del pasaje 
            string errorIdPasaje = objVD.esEntero("ID Pasaje", tb_idPasaje.Text);

            if (errorIdPasaje != "")
            {
                l_ZonaMensajes.Text = errorIdPasaje;
                tb_idPasaje.SelectAll();
                tb_idPasaje.Focus();
                return;
            }
            if (errorIdPasaje == "")
            {
                try
                {
                    // Convertir valores
                    int idPasaje = int.Parse(tb_idPasaje.Text);

                    // Llamar al método de la clase ADO
                    Pasaje objPasaje = new Pasaje();
                    List<Pasaje> listaPasaje = new List<Pasaje>();
                    ADOVentasAgencia objADOVentasAgencia = new ADOVentasAgencia();
                    int opcion = -2;
                    if (opcion == objADOVentasAgencia.ConsultarPasaje(idPasaje))
                    {
                        tb_PrecioUnitario.Text = objADOVentasAgencia.obtenerDatosPasaje().PrecioUnitario.ToString();
                        tb_EstadoPasaje.Text = objADOVentasAgencia.obtenerDatosPasaje().EstadoPasaje.ToString();
                        tb_idCliente.Text = objADOVentasAgencia.obtenerDatosPasaje().IdCliente.ToString();
                        tb_idEjecutivo.Text = objADOVentasAgencia.obtenerDatosPasaje().IdEjecutivo.ToString();
                        l_ZonaMensajes.Text = "Pasaje encontrado.";
                    }
                    else if (opcion == 0)
                    {
                        l_ZonaMensajes.Text = "No hay conexión con la base de datos...";

                    }
                    else
                    {
                        l_ZonaMensajes.Text = "Pasaje no Existe.....";
                        tb_idPasaje.SelectAll();
                        tb_idPasaje.Focus();
                    }
                }
                catch (Exception)
                {
                    l_ZonaMensajes.Text = "Error inesperado al procesar los datos....";
                }
            }
        }
    }
}
