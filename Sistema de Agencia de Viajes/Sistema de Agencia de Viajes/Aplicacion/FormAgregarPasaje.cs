using Sistema_de_Agencia_de_Viajes.Libreria;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Sistema_de_Agencia_de_Viajes.Aplicacion
{
    public partial class FormAgregarPasaje : Form
    {
        public FormAgregarPasaje()
        {
            InitializeComponent();
            cb_EstadoPasaje.Items.Add("Vendido");
            cb_EstadoPasaje.Items.Add("Reservado");
            cb_EstadoPasaje.Items.Add("Cancelado");
            cb_EstadoPasaje.SelectedIndex = 0; // valor por defecto

        }
        private void FormAgregarPasaje_Load(object sender, EventArgs e)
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
            cb_EstadoPasaje.SelectedIndex = -1;
            tb_idPasaje.Focus();
        }
        public void DesHabilitar()
        {
            b_Restablecer.Enabled = false;
            b_Agregar.Enabled = false;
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
                cb_EstadoPasaje.SelectedIndex != -1)
            {
                b_Restablecer.Enabled = true;
            }
            else
            {
                b_Restablecer.Enabled = false;
            }
            if (!string.IsNullOrWhiteSpace(tb_idPasaje.Text) &&
                !string.IsNullOrWhiteSpace(tb_PrecioUnitario.Text) &&
                !string.IsNullOrWhiteSpace(tb_idCliente.Text) &&
                !string.IsNullOrWhiteSpace(tb_idEjecutivo.Text) &&
                cb_EstadoPasaje.SelectedIndex != -1)

            {
                b_Agregar.Enabled = true;
            }
            else
            {
                b_Agregar.Enabled = false;
            }
        }
        private void b_Restablecer_Click(object sender, EventArgs e)
        {
            Restablecer();
            DesHabilitar();
        }
        private void b_Agregar_Click(object sender, EventArgs e)
        {
            ValidaDatos objVD = new ValidaDatos();

            // Validaciones de cada campo
            string errorIdPasaje = objVD.esEntero("ID Pasaje", tb_idPasaje.Text);
            string errorPrecio = objVD.esEntero("Precio Unitario", tb_PrecioUnitario.Text);
            string errorCliente = objVD.esEntero("ID Cliente", tb_idCliente.Text);
            string errorEjecutivo = objVD.esEntero("ID Ejecutivo", tb_idEjecutivo.Text);
            string errorEstado = objVD.esTextoValido("Estado", cb_EstadoPasaje.Text, new string[] { "Vendido", "Reservado", "Cancelado" });

            // Mostrar mensajes de error si existen
            List<string> errores = new List<string>();
            if (errorIdPasaje != "") errores.Add(errorIdPasaje);
            if (errorPrecio != "") errores.Add(errorPrecio);
            if (errorCliente != "") errores.Add(errorCliente);
            if (errorEjecutivo != "") errores.Add(errorEjecutivo);
            if (errorEstado != "") errores.Add(errorEstado);

            l_ZonaMensajes.Text = string.Join("\n", errores);

            // Si no hay errores, proceder con la inserción
            if (errorIdPasaje == "" && errorPrecio == "" && errorCliente == "" && errorEjecutivo == "" && errorEstado == "")
            {
                try
                {
                    // Convertir valores
                    int idPasaje = int.Parse(tb_idPasaje.Text);
                    int precioUnitario = int.Parse(tb_PrecioUnitario.Text);
                    int idCliente = int.Parse(tb_idCliente.Text);
                    int idEjecutivo = int.Parse(tb_idEjecutivo.Text);
                    string estadoPasaje = cb_EstadoPasaje.Text;

                    // Llamar al método de la clase ADO
                    ADOVentasAgencia objADOVentasAgencia = new ADOVentasAgencia();
                    int resultado = objADOVentasAgencia.agregaPasaje(idPasaje, precioUnitario, estadoPasaje, idCliente, idEjecutivo);

                    if (resultado == 1)
                    {
                        l_ZonaMensajes.Text = "Pasaje agregado correctamente.";
                    }
                    else if (resultado == -2)
                    {
                        l_ZonaMensajes.Text = "No hay conexión con la base de datos...";
                    }
                    else
                    {
                        l_ZonaMensajes.Text = "Error Al Agregar, reintente.....";
                        tb_idPasaje.SelectAll();
                        tb_idPasaje.Focus();
                    }
                }
                catch (Exception)
                {
                    l_ZonaMensajes.Text = "Error inesperado....";
                }
            }

        }
    }
}

