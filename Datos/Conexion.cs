using System.Data.SqlClient;

namespace GestionHotelera.Datos
{
    public class Conexion
    {
        SqlConnection conexion = new SqlConnection(
            @"Server=localhost\SQLEXPRESS;
              Database=GestionHoteleraDB;
              Trusted_Connection=True;
              TrustServerCertificate=True");

        public SqlConnection ObtenerConexion()
        {
            return conexion;
        }
    }
}