using System.Data.SqlClient;

namespace Proyecto_knockout
{
    public class conexion
    {
        //Datos de la DB
        private static readonly string cadena =
            "Data Source=KEVIN;Initial Catalog=KnockOut;Integrated Security=True;TrustServerCertificate=True";

        //Retornar conexion
        public SqlConnection AbrirConexion()
        {
            var cn = new SqlConnection(cadena);
            cn.Open();
            return cn;
        }
    }
}
