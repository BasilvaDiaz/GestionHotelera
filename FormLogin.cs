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
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void buttonRegistro_Click(object sender, EventArgs e)
        {
            FormRegistro registro = new FormRegistro();
            registro.ShowDialog();
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            Conexion con = new Conexion();

            try
            {
                SqlConnection conexion =
                    con.ObtenerConexion();

                conexion.Open();

                string consulta =
                "SELECT * FROM Usuarios " +
                "WHERE Correo = @Correo " +
                "AND Contrasena = @Contrasena";

                SqlCommand cmd =
                    new SqlCommand(
                        consulta,
                        conexion);

                cmd.Parameters.AddWithValue(
                    "@Correo",
                    textBoxCorreo.Text);

                cmd.Parameters.AddWithValue(
                    "@Contrasena",
                    textBoxContraseña.Text);

                SqlDataReader lector =
                    cmd.ExecuteReader();

                if (lector.Read())
                {
                    MessageBox.Show(
                        "Bienvenido");

                    this.Hide();

                    FormMenu menu = new FormMenu();
                    menu.ShowDialog();

                    this.Show();
                }
                else
                {
                    MessageBox.Show(
                        "Usuario o contraseña incorrectos");
                }

                conexion.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void textBoxContraseña_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
