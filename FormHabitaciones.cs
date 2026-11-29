using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionHotelera.Datos;
using System.Data.SqlClient;


namespace GestionHotelera
{
    
    public partial class FormHabitaciones : Form
    {
        public FormHabitaciones()
        {
            InitializeComponent();
        }
        private void CargarHabitaciones()
            {
                Conexion con = new Conexion();
                SqlConnection conexion = con.ObtenerConexion();
                conexion.Open();

                string consulta = "SELECT * FROM Habitaciones";
                SqlDataAdapter da = new SqlDataAdapter(consulta, conexion);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewHabitaciones.DataSource = dt;
                conexion.Close();
            }
        private void FormHabitaciones_Load(object sender, EventArgs e)
        {
            CargarHabitaciones();
        }
    }
}
