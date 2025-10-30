using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D; // para GraphicsPath
using System.Security.Cryptography; // para SHA256
using System.Text;
using System.Windows.Forms;

namespace Proyecto_knockout
{
    public partial class Form1 : Form
    {
        private readonly conexion conexion = new conexion();

        public Form1()
        {
            InitializeComponent();
            this.Text = "KnockOut — Iniciar sesión";
            this.AcceptButton = btn_Ingresar; // Enter inicia sesión

            // Enmascarar contraseña si el TextBox lo permite
            try { textBox2.UseSystemPasswordChar = true; } catch { /* ignora si no aplica */ }
        }

        // LOGIN
        private void btn_Ingresar_Click(object sender, EventArgs e)
        {
            string email = (textBox1.Text ?? "").Trim();
            string contrasena = (textBox2.Text ?? "").Trim();

            //Validaciones para evitar campos vacios
            if (email.Length == 0 || contrasena.Length == 0)
            {
                MessageBox.Show("Completa todos los campos.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!EsEmailValido(email))
            {
                MessageBox.Show("Correo inválido.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Convertimos la contraseña a HASH SHA-256 (32 bytes)
            byte[] hashBytes = SHA256Hash(contrasena); 

            try
            {
                using (SqlConnection cn = conexion.AbrirConexion())

                    //SI existen las filas, es porque la contraseña y el email coinciden con la BD.
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT idUsuario, nombre, apellido
                    FROM Usuarios
                    WHERE email = @correo AND contrasena = @pass;", cn))
                {
                    cmd.Parameters.Add("@correo", SqlDbType.VarChar, 150).Value = email;
                    cmd.Parameters.Add("@pass", SqlDbType.VarBinary, 32).Value = hashBytes;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            //Obtenemos las posiciones de las columnas
                            int ordId = reader.GetOrdinal("idUsuario");
                            int ordN = reader.GetOrdinal("nombre");
                            int ordA = reader.GetOrdinal("apellido");

                            //Leemos los valores de cada columna
                            int idUsuario = reader.GetInt32(ordId);
                            string nombre = reader.IsDBNull(ordN) ? "" : reader.GetString(ordN);
                            string apellido = reader.IsDBNull(ordA) ? "" : reader.GetString(ordA);

                            // Guardar sesión para usar en otras ventanas
                            SesionUsuario.IdUsuario = idUsuario;
                            SesionUsuario.Email = email;
                            SesionUsuario.NombreCompleto = $"{nombre} {apellido}".Trim();

                            MessageBox.Show($"¡Bienvenido, {SesionUsuario.NombreCompleto}!", "Login",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            var main = new Main();
                            // Al cerrar Main, cerrar también el Login para terminar la app
                            main.FormClosed += (s, args) => this.Close();
                            main.Show();
                            this.Hide();
                        }
                        else
                        {
                            //No se encuentran filas
                            MessageBox.Show("Usuario o contraseña incorrectos.", "Login",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            textBox2.Clear();
                            textBox2.Focus();
                        }
                    }
                }
            }
            //DEBUG de conexion
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message, "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Se cierra ventana Login y abre registrarse
        private void btn_registrarse_Click(object sender, EventArgs e)
        {
            try
            {
                var registro = new Resgistrarse(); 
                registro.FormClosed += (s, args) => this.Show(); 
                registro.Show();
                this.Hide();
            }
            //DEBUG 
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo abrir el formulario de registro: " + ex.Message,
                    "Registro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_registroFormulario_Click(object sender, EventArgs e)
            => btn_registrarse_Click(sender, e);

        //Se cambia el cursor al pasar encima de los botones
        private void btn_Ingresar_MouseEnter(object sender, EventArgs e)
        {
            try { btn_Ingresar.Cursor = Cursors.Hand; } catch { }
            try { btn_registroFormulario.Cursor = Cursors.Hand; } catch { }
        }

        // Redondear botón 
        private void btn_registrarse_Paint(object sender, PaintEventArgs e)
        {
            if (sender is Button btn)
            {
                int radius = 50;
                using (var path = new GraphicsPath())
                {
                    path.AddArc(0, 0, radius, radius, 180, 90);                                        // sup-izq
                    path.AddArc(btn.Width - radius, 0, radius, radius, 270, 90);                       // sup-der
                    path.AddArc(btn.Width - radius, btn.Height - radius, radius, radius, 0, 90);       // inf-der
                    path.AddArc(0, btn.Height - radius, radius, radius, 90, 90);                       // inf-izq
                    path.CloseFigure();
                    btn.Region = new Region(path);
                }
            }
        }

        // Pasar contraseña a HASH para comparar con la BD
        private static byte[] SHA256Hash(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                return sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
            }
        }

        //Validar formato de email (@.dominio)
        private static bool EsEmailValido(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch { return false; }
        }
    }
}
