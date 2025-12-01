using System;
using System.Windows.Forms;

namespace Sistema_de_Agencia_de_Viajes.Aplicacion
{
    public partial class FormAgenciaViajes : Form
    {
        public FormAgenciaViajes()
        {
            InitializeComponent();
        }
        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
        private void pasajeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form FormConsultaPasaje = new FormConsultaPasaje();
            FormConsultaPasaje.Show();
        }
        private void todosLosPasajesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form FormTodosLosPasajes = new FormTodosLosPasajes();
            FormTodosLosPasajes.Show();
        }
        private void mostrarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form FormMostrarVentasYCantidad = new FormMostrarVentasYCantidad();
            FormMostrarVentasYCantidad.Show();
        }
    }
}
