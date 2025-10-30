using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Proyecto_knockout
{
    public partial class Quiz : Form
    {
        conexion conexion = new conexion();

        public Quiz()
        {
            InitializeComponent();
            this.Text = "KnockOut - Elige Materia";

            //Evitar que se pueda acceder sin login
            if (SesionUsuario.IdUsuario <= 0)
            {
                MessageBox.Show("Inicia sesión primero.");
                var login = new Form1();
                login.Show();
                this.Close();
                return;
            }

            //SE CARGAN LAS MATERIAS 1=Cultura Genera, 2=Tecnologia, 3=CCBB
            CargarMaterias();
        }

        private void CargarMaterias()
        {
            try
            {
                using (SqlConnection cn = conexion.AbrirConexion())
                {
                    string query = "SELECT idMateria, nombre FROM Materias ORDER BY nombre";
                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                    }
                }
            }
            //DEBUG
            catch {  }
        }

        // CULTURA GENERAL
        private void btnCultura_Click(object sender, EventArgs e)
        {
            var preguntas = new Preguntas(SesionUsuario.IdUsuario, 1, "Cultura General");
            preguntas.Show();
            this.Hide();
        }

        // TECNOLOGÍA
        private void btnTecnologia_Click(object sender, EventArgs e)
        {
            var preguntas = new Preguntas(SesionUsuario.IdUsuario, 2, "Tecnología");
            preguntas.Show();
            this.Hide();
        }

        // CIENCIAS BÁSICAS
        private void btnCiencias_Click(object sender, EventArgs e)
        {
            var preguntas = new Preguntas(SesionUsuario.IdUsuario, 3, "Ciencias Básicas");
            preguntas.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Main form = new Main();
            form.Show();
            this.Hide();
        }
    }
}
