using Sistema_de_Agencia_de_Viajes.Libreria;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Sistema_de_Agencia_de_Viajes.Aplicacion
{
    public partial class FormActualizarEstadoPasaje : Form
    {
        public FormActualizarEstadoPasaje()
        {
            InitializeComponent();
            cb_EstadoPasaje.Items.Add("Vendido");
            cb_EstadoPasaje.Items.Add("Reservado");
            cb_EstadoPasaje.Items.Add("Cancelado");
            cb_EstadoPasaje.SelectedIndex = 0; // valor por defecto
        }
        private void FormActualizarEstadoPasaje_Load(object sender, EventArgs e)
        {
            Restablecer();
            DesHabilitar();
        }
        public void Restablecer()
        {
            tb_idPasaje.Clear();
            cb_EstadoPasaje.SelectedIndex = -1;
            tb_idPasaje.Focus();
        }
        public void DesHabilitar()
        {
            b_Restablecer.Enabled = false;
            b_Consultar.Enabled = false;
            b_Actualizar.Enabled = false;
        }
        private void Condiciones(object sender, EventArgs e)
        {
            //este metodo hace que el boton agregar quede deshabilitado hasta que se llenen todos los campos de los textbox
            //y el boton Restablecer queda bloqueado hasta que almenos llenes uno de los campos ademas tambien permite que el boton actualizar este bloqueado amenos que se llene el campo de estado.
            // Caso 1: si hay ID escrita pero Estado está vacío
            if (!string.IsNullOrWhiteSpace(tb_idPasaje.Text) && string.IsNullOrWhiteSpace(cb_EstadoPasaje.Text))
            {
                b_Actualizar.Enabled = false;
                b_Consultar.Enabled = true;
                b_Restablecer.Enabled = true;
            }
            // Caso 2: si hay Estado seleccionado
            else if (!string.IsNullOrWhiteSpace(cb_EstadoPasaje.Text))
            {
                b_Actualizar.Enabled = true;
                b_Consultar.Enabled = false;
                b_Restablecer.Enabled = true;
            }
            // Caso 3: si no hay nada escrito
            else
            {
                b_Actualizar.Enabled = false;
                b_Consultar.Enabled = false;
                b_Restablecer.Enabled = false;
            }       
        }
        private void b_Cerrar_Click(object sender, EventArgs e)
        {
            this.Dispose();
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
                        cb_EstadoActual.Text = objADOVentasAgencia.obtenerDatosPasaje().EstadoPasaje.ToString();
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
        private void b_Actualizar_Click(object sender, EventArgs e)
        {
            ValidaDatos objVD = new ValidaDatos();

            // Validaciones de cada campo
            string errorIdPasaje = objVD.esEntero("ID Pasaje", tb_idPasaje.Text);
            string errorEstado = objVD.esTextoValido("Estado", cb_EstadoPasaje.Text, new string[] { "Vendido", "Reservado", "Cancelado" });

            // Mostrar mensajes de error si existen
            List<string> errores = new List<string>();
            if (errorIdPasaje != "") errores.Add(errorIdPasaje);
            if (errorEstado != "") errores.Add(errorEstado);

            l_ZonaMensajes.Text = string.Join("\n", errores);

            // Si no hay errores, proceder con la inserción
            if (errorIdPasaje == "" && errorEstado == "")
            {
                try
                {
                    // Convertir valores
                    int idPasaje = int.Parse(tb_idPasaje.Text);
                    string estadoPasaje = cb_EstadoPasaje.Text;

                    // Llamar al método de la clase ADO
                    ADOVentasAgencia objADOVentasAgencia = new ADOVentasAgencia();
                    int opcion = objADOVentasAgencia.actualizaEstadoPasaje(idPasaje, estadoPasaje);
                    if (opcion == 1)
                    {
                        l_ZonaMensajes.Text = "Pasaje Actualizado correctamente.";
                    }
                    else if (opcion == -2)
                    {
                        l_ZonaMensajes.Text = "No hay conexión con la base de datos...";
                    }
                    else
                    {
                        l_ZonaMensajes.Text = "Error Al Actualizar, reintente.....";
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
