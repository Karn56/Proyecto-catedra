using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Proyecto_knockout
{
    public partial class Preguntas : Form
    {
        // Campos
        private conexion conexion = new conexion();
        private List<Pregunta> preguntas = new List<Pregunta>();
        private int indicePregunta = 0;
        private int puntosTotales = 0;

        private readonly int idUsuario;
        private readonly int idMateria;
        private readonly string nombreMateria;

        //Modelo simple para la Clase Pregunta: Almacena todo lo necesario en la memoria
        private class Pregunta
        {
            public int IdPregunta { get; set; }
            public string Enunciado { get; set; }
            public string OpcionA { get; set; }
            public string OpcionB { get; set; }
            public string OpcionC { get; set; }
            public string OpcionD { get; set; }
            public string RespuestaCorrecta { get; set; } // "A","B","C","D"
            public int PuntosMaximos { get; set; }        // por defecto; 1000
        }

        //Constructor (recibe el IDusuario y materia del form Quiz)
        public Preguntas(int idUsuarioLogueado, int idMateriaSeleccionada, string nombreMateriaSeleccionada)
        {
            InitializeComponent();
            idUsuario = idUsuarioLogueado;
            idMateria = idMateriaSeleccionada;
            nombreMateria = nombreMateriaSeleccionada;
            this.Text = $"KnockOut - {nombreMateria}";

            //Cargar las preguntas
            CargarPreguntas();
        }

        //Carga 10 preguntas al azar
        private void CargarPreguntas()
        {
            try
            {
                using (SqlConnection cn = conexion.AbrirConexion())
                    //Cargamos 10 preguntas y las guardamos en la list
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT TOP 10
                           idPregunta, enunciado, opcionA, opcionB, opcionC, opcionD, respuestaCorrecta, puntosMaximos
                    FROM Preguntas
                    WHERE idMateria = @idMateria
                    ORDER BY NEWID();", cn))
                {
                    cmd.Parameters.Add("@idMateria", SqlDbType.Int).Value = idMateria;

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        preguntas.Clear();
                        while (r.Read())
                        {
                            preguntas.Add(new Pregunta
                            {
                                IdPregunta = Convert.ToInt32(r["idPregunta"]),
                                Enunciado = r["enunciado"]?.ToString() ?? "",
                                OpcionA = r["opcionA"]?.ToString() ?? "",
                                OpcionB = r["opcionB"]?.ToString() ?? "",
                                OpcionC = r["opcionC"] == DBNull.Value ? "" : r["opcionC"].ToString(),
                                OpcionD = r["opcionD"] == DBNull.Value ? "" : r["opcionD"].ToString(),
                                RespuestaCorrecta = r["respuestaCorrecta"]?.ToString()?.Trim().ToUpper() ?? "A",
                                PuntosMaximos = r["puntosMaximos"] == DBNull.Value ? 1000 : Convert.ToInt32(r["puntosMaximos"])
                            });
                        }
                    }
                }
                //DEBUG al no haber o no cargar preguntas desde la DB
                if (preguntas.Count == 0)
                {
                    MessageBox.Show("No hay preguntas para esta materia.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                    return;
                }

                indicePregunta = 0;
                puntosTotales = 0;
                lblPuntos.Text = "Puntos: 0";
                MostrarPregunta();
            }
 
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar preguntas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        //Muestrar la pregunta actual. Se cambian datos del form
        private void MostrarPregunta()
        {
            if (indicePregunta >= preguntas.Count) return;

            var p = preguntas[indicePregunta];

            lblEnunciado.Text = $"Pregunta {indicePregunta + 1}/{preguntas.Count}\n\n{p.Enunciado}";
            lblA.Text = "A) " + p.OpcionA;
            lblB.Text = "B) " + p.OpcionB;
            lblC.Text = "C) " + p.OpcionC;
            lblD.Text = "D) " + p.OpcionD;

            // Reset visual básico
            btnA.BackColor = btnB.BackColor = btnC.BackColor = btnD.BackColor = Color.LightGray;
            btnA.Enabled = btnB.Enabled = btnC.Enabled = btnD.Enabled = true;
        }

        //Clicks de opciones
        private void btnA_Click(object sender, EventArgs e) => VerificarRespuesta("A");
        private void btnB_Click(object sender, EventArgs e) => VerificarRespuesta("B");
        private void btnC_Click(object sender, EventArgs e) => VerificarRespuesta("C");
        private void btnD_Click(object sender, EventArgs e) => VerificarRespuesta("D");

        //Verificar pregunta, puntuar, guardar y avanzar
        private void VerificarRespuesta(string respuestaUsuario)
        {
            var p = preguntas[indicePregunta];
            string respUser = (respuestaUsuario ?? "A").ToUpper();
            bool correcta = respUser == (p.RespuestaCorrecta ?? "A").ToUpper();

            int puntos = correcta ? p.PuntosMaximos : 0;
            puntosTotales += puntos;
            lblPuntos.Text = $"Puntos: {puntosTotales}";

            //Marcar Verde respuesta correcta
            GetButton(respUser).BackColor = correcta ? Color.LightGreen : Color.IndianRed;

            // Guardar en BD esta respuesta 
            try
            {
                InsertarRespuesta(idUsuario, p.IdPregunta, respUser, puntos, correcta);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo registrar la respuesta: " + ex.Message, "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // Pasar a la siguiente pregunta
            indicePregunta++;
            if (indicePregunta < preguntas.Count)
            {
                MostrarPregunta();
            }
            else
            {
                FinalizarExamen();
            }
        }

        //Inserta fila en Respuestas (sencillo)
        private void InsertarRespuesta(int idUser, int idPregunta, string resp, int puntosObtenidos, bool esCorrecta)
        {
            using (SqlConnection cn = conexion.AbrirConexion())
            using (SqlCommand cmd = new SqlCommand(@"
                INSERT INTO Respuestas
                (idUsuario, idPregunta, respuestaUsuario, tiempoRespuesta, puntosObtenidos, esCorrecta)
                VALUES
                (@idUsuario, @idPregunta, @respuestaUsuario, @tiempoRespuesta, @puntosObtenidos, @esCorrecta);", cn))
            {
                cmd.Parameters.Add("@idUsuario", SqlDbType.Int).Value = idUser;
                cmd.Parameters.Add("@idPregunta", SqlDbType.Int).Value = idPregunta;
                cmd.Parameters.Add("@respuestaUsuario", SqlDbType.VarChar, 1).Value =
                    string.IsNullOrWhiteSpace(resp) ? (object)DBNull.Value : resp;
                cmd.Parameters.Add("@tiempoRespuesta", SqlDbType.Int).Value = DBNull.Value; // simplificado
                cmd.Parameters.Add("@puntosObtenidos", SqlDbType.Int).Value = puntosObtenidos;
                cmd.Parameters.Add("@esCorrecta", SqlDbType.Bit).Value = esCorrecta ? 1 : 0;

                cmd.ExecuteNonQuery();
            }
        }

        //Suma puntos al usuario y cierra
        private void FinalizarExamen()
        {
            try
            {
                using (SqlConnection cn = conexion.AbrirConexion())
                using (SqlCommand cmd = new SqlCommand(@"
                    UPDATE Usuarios
                    SET puntuacionTotal = ISNULL(puntuacionTotal, 0) + @puntos
                    WHERE idUsuario = @idUsuario;", cn))
                {
                    cmd.Parameters.Add("@puntos", SqlDbType.Int).Value = puntosTotales;
                    cmd.Parameters.Add("@idUsuario", SqlDbType.Int).Value = idUsuario;
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo actualizar la puntuación total: " + ex.Message, "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            MessageBox.Show(
                $"¡EXAMEN TERMINADO!\n{nombreMateria}\nPuntos: {puntosTotales}/{preguntas.Count * 1000}",
                "Finalizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            var main = Application.OpenForms["Main"] as Main ?? new Main();
            main.Show();
            this.Hide();
        }

        // ===== Utilidad mínima para colorear el botón elegido
        private Button GetButton(string letra)
        {
            string l = (letra ?? "A").ToUpper();
            if (l == "A") return btnA;
            if (l == "B") return btnB;
            if (l == "C") return btnC;
            return btnD;
        }
    }
}
