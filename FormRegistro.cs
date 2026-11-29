using GestionHotelera.Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionHotelera
{
    public partial class FormRegistro : Form
    {
        public FormRegistro()
        {
            InitializeComponent();
        }

        private void buttonRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                Conexion conexion = new Conexion();

                SqlConnection conn =
                    conexion.ObtenerConexion();

                conn.Open();

                string sql =
                "INSERT INTO Usuarios " +
                "(Nombre,Correo,Contrasena) " +
                "VALUES (@Nombre,@Correo,@Contrasena)";

                SqlCommand cmd =
                new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue(
                    "@Nombre",
                    textBoxNombre.Text);

                cmd.Parameters.AddWithValue(
                    "@Correo",
                    textBoxCorreo.Text);

                cmd.Parameters.AddWithValue(
                    "@Contrasena",
                    textBoxContraseña.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Usuario registrado correctamente");

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
