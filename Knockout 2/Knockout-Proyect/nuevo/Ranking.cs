using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Proyecto_knockout
{
    public partial class Ranking : Form
    {
        private readonly conexion conexion = new conexion();

        public Ranking()
        {
            InitializeComponent();
            this.Text = "KnockOut — Top 10";
            this.Load += Ranking_Load;
        }

        private void Ranking_Load(object sender, EventArgs e)
        {
            CargarRanking();
        }

        private void CargarRanking()
        {
            int idUsuario = SesionUsuario.IdUsuario;

            try
            {
                using (SqlConnection cn = conexion.AbrirConexion())
                {
                    // --- TOP 10 (casteamos ROW_NUMBER y Puntos a INT) ---
                    using (SqlCommand cmd = new SqlCommand(@"
WITH R AS (
  SELECT 
    CAST(ROW_NUMBER() OVER (ORDER BY ISNULL(u.puntuacionTotal,0) DESC, u.idUsuario ASC) AS INT) AS Posicion,
    u.idUsuario,
    (u.nombre + ' ' + u.apellido) AS Usuario,
    CAST(ISNULL(u.puntuacionTotal,0) AS INT) AS Puntos
  FROM Usuarios u
)
SELECT TOP 10 Posicion, Usuario, Puntos
FROM R
ORDER BY Posicion;", cn))
                    {
                        DataTable dt = new DataTable();
                        using (var reader = cmd.ExecuteReader())
                            dt.Load(reader);

                        dtgTop.AutoGenerateColumns = true;
                        dtgTop.DataSource = dt;
                        dtgTop.ReadOnly = true;
                        dtgTop.AllowUserToAddRows = false;
                        dtgTop.AllowUserToDeleteRows = false;
                        dtgTop.RowHeadersVisible = false;
                        dtgTop.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                        dtgTop.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                        if (dtgTop.Columns["Posicion"] != null) dtgTop.Columns["Posicion"].HeaderText = "Posición";
                        if (dtgTop.Columns["Usuario"] != null) dtgTop.Columns["Usuario"].HeaderText = "Usuario";
                        if (dtgTop.Columns["Puntos"] != null)
                        {
                            dtgTop.Columns["Puntos"].HeaderText = "Puntos";
                            dtgTop.Columns["Puntos"].DefaultCellStyle.Format = "N0";
                            dtgTop.Columns["Puntos"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        }
                    }

                    // --- TU POSICIÓN Y PUNTOS (también casteado) ---
                    using (SqlCommand cmd2 = new SqlCommand(@" WITH R AS (
                                                                  SELECT 
                                                                    CAST(ROW_NUMBER() OVER (ORDER BY ISNULL(u.puntuacionTotal,0) DESC, u.idUsuario ASC) AS INT) AS Posicion,
                                                                    u.idUsuario,
                                                                    CAST(ISNULL(u.puntuacionTotal,0) AS INT) AS Puntos
                                                                  FROM Usuarios u
                                                                )
                                                                SELECT Posicion, Puntos
                                                                FROM R
                                                                WHERE idUsuario = @idUsuario;", cn))
                    {
                        cmd2.Parameters.Add("@idUsuario", SqlDbType.Int).Value = idUsuario;

                        using (var rd = cmd2.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                int pos = Convert.ToInt32(rd["Posicion"]);
                                int pts = Convert.ToInt32(rd["Puntos"]);
                                lblTuPosicion.Text = $"{pos}";
                                lblTuPuntuacion.Text = $"{pts:N0}";
                            }
                            else
                            {
                                lblTuPosicion.Text = "";
                                lblTuPuntuacion.Text = "";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cargar el ranking: " + ex.Message, "Ranking",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Main form = new Main();
            form.Show();
            this.Hide();
        }

        private void btbActualizar_Click(object sender, EventArgs e)
        {
            CargarRanking();
            MessageBox.Show("Ranking actualizado");
        }
    }
}
