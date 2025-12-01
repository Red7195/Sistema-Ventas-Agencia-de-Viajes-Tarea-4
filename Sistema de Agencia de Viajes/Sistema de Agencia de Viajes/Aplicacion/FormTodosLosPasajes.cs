using Sistema_de_Agencia_de_Viajes.Libreria;
using System;
using System.Windows.Forms;

namespace Sistema_de_Agencia_de_Viajes.Aplicacion
{
    public partial class FormTodosLosPasajes : Form
    {
        public FormTodosLosPasajes()
        {
            InitializeComponent();
        }
        private void CargarPasajes()
        {
            ADOVentasAgencia ado = new ADOVentasAgencia();
            int resultado = ado.ConsultarTodosLosPasajes();

            if (resultado == 1)
            {
                // Convertir la lista en una fuente para el DataGridView
                dgv_Pasajes.DataSource = null; // limpiar primero
                dgv_Pasajes.DataSource = ado.obtenerListaPasajes();
                l_ZonaMensajes.Text = "Pasajes cargados correctamente.";
            }
            else if (resultado == 0)
            {
                dgv_Pasajes.DataSource = null;
                l_ZonaMensajes.Text = "No hay pasajes registrados.";
            }
            else if (resultado == -2)
            {
                l_ZonaMensajes.Text = "No hay conexión con la base de datos.";
            }
            else
            {
                l_ZonaMensajes.Text = "Error inesperado al consultar pasajes.";
            }
        }
        private void FormTodosLosPasajes_Load(object sender, EventArgs e)
        {
            CargarPasajes();
        }
        private void recargarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CargarPasajes();
        }
        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
        private void agregarPasajeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form FormAgregarPasaje = new FormAgregarPasaje();
            FormAgregarPasaje.Show();
        }
        private void actualizarEstadoPasajeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form FormActualizarEstadoPasaje = new FormActualizarEstadoPasaje();
            FormActualizarEstadoPasaje.Show();
        }
        private void salirToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
