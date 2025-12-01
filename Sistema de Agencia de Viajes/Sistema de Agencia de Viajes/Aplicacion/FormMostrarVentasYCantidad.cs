using Sistema_de_Agencia_de_Viajes.Libreria;
using System;
using System.Windows.Forms;

namespace Sistema_de_Agencia_de_Viajes.Aplicacion
{
    public partial class FormMostrarVentasYCantidad : Form
    {
        public FormMostrarVentasYCantidad()
        {
            InitializeComponent();
        }
        private void CargarCantidadVentas()
        {
            ADOVentasAgencia ado = new ADOVentasAgencia();
            int resultado = ado.ConsultarCantidadVentas();

            if (resultado == 1)
            {
                // Convertir la lista en una fuente para el DataGridView
                dgv_CantidadVentas.DataSource = null; // limpiar primero
                dgv_CantidadVentas.DataSource = ado.obtenerCantidadVentas();
                l_ZonaMensajes.Text = "Cantidad de Ventas cargadas correctamente.";
            }
            else if (resultado == 0)
            {
                dgv_CantidadVentas.DataSource = null;
                l_ZonaMensajes.Text = "No hay Cantidad de Ventas registradas.";
            }
            else if (resultado == -2)
            {
                l_ZonaMensajes.Text = "No hay conexión con la base de datos.....";
            }
            else
            {
                l_ZonaMensajes.Text = "Error inesperado al consultar cantidad de ventas.....";
            }
        }
        private void CargarIngresosVentas()
        {
            ADOVentasAgencia ado = new ADOVentasAgencia();
            int resultado = ado.ConsultarIngresosVentas();

            if (resultado == 1)
            {
                // Convertir la lista en una fuente para el DataGridView
                dgv_IngresosVentas.DataSource = null; // limpiar primero
                dgv_IngresosVentas.DataSource = ado.obtenerIngresosVentas();
                l_ZonaMensajes.Text = "Ingresos cargados correctamente.";
            }
            else if (resultado == 0)
            {
                dgv_IngresosVentas.DataSource = null;
                l_ZonaMensajes.Text = "No hay Ingresos registrados.";
            }
            else if (resultado == -2)
            {
                l_ZonaMensajes.Text = "No hay conexión con la base de datos.....";
            }
            else
            {
                l_ZonaMensajes.Text = "Error inesperado al consultar Ingresos.....";
            }
        }

        private void FormMostrarVentasYCantidad_Load(object sender, EventArgs e)
        {
            CargarCantidadVentas();
            CargarIngresosVentas();
        }

        private void b_Recargar_Click(object sender, EventArgs e)
        {
            CargarCantidadVentas();
            CargarIngresosVentas();
        }

        private void b_Cerrar_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
