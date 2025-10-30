using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;           // para validar email
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace Proyecto_knockout
{
    public partial class Resgistrarse : Form
    {
        private readonly conexion conexion = new conexion();

        public Resgistrarse()
        {
            InitializeComponent();
            this.Text = "KnockOut — Registrarse";
            //Ocultar contraseñas
            try { txtpassword.UseSystemPasswordChar = true; } catch { }
            try { txtconfirmarpassword.UseSystemPasswordChar = true; } catch { }
        }


        // Utilidades
        //Validar formato de email (@.dominio)
        private static bool EsEmailValido(string email)
        {
            try { var _ = new MailAddress(email); return true; }
            catch { return false; }
        }
        //Convertir contraseñas a HASH
        private static byte[] SHA256Hash(string input)
        {
            using (var sha = SHA256.Create())
                return sha.ComputeHash(Encoding.UTF8.GetBytes(input));
        }

        //Se leen los valores ingresados en los texbox
        private void btn_Registrarse_Click(object sender, EventArgs e)
        {
            string usuario = (txtUsuario.Text ?? "").Trim();     // nombre completo en un solo campo
            string email = (txtEmail.Text ?? "").Trim();
            string pass = txtpassword.Text ?? "";
            string confirm = txtconfirmarpassword.Text ?? "";

            // Validaciones para evitar campos vacíos y demás
            if (usuario.Length == 0 || email.Length == 0 || pass.Length == 0 || confirm.Length == 0)
            {
                MessageBox.Show("Completa todos los campos.", "Registro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!EsEmailValido(email))
            {
                MessageBox.Show("Correo inválido.", "Registro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (pass != confirm)
            {
                MessageBox.Show("Las contraseñas no coinciden.", "Registro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (pass.Length < 6)
            {
                MessageBox.Show("La contraseña debe tener al menos 6 caracteres.", "Registro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Separar nombre y apellido. (SI solo hay una palabra, Apellido queda NULL)
            string nombre = usuario, apellido = "";
            var parts = usuario.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length > 1)
            {
                nombre = parts[0];
                apellido = string.Join(" ", parts.Skip(1));
            }
            else
            {
                nombre = usuario;
                apellido = ""; // la columna es NOT NULL, pero se permite vacío
            }

            //Hasear contraseña
            byte[] hash = SHA256Hash(pass); 

            //Validar que el EMAIL no se repita, abrimos base de datos.
            try
            {
                using (SqlConnection cn = conexion.AbrirConexion())
                {
                    // ¿Ya existe el correo?
                    using (var check = new SqlCommand("SELECT COUNT(1) FROM Usuarios WHERE email = @correo", cn))
                    {
                        check.Parameters.Add("@correo", SqlDbType.VarChar, 150).Value = email;
                        int existe = Convert.ToInt32(check.ExecuteScalar());
                        if (existe > 0)
                        {
                            MessageBox.Show("Este correo ya está registrado.", "Registro",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }

                    // Insertar Información a las tablas
                    using (var cmd = new SqlCommand(@"
                        INSERT INTO Usuarios (nombre, apellido, email, contrasena)
                        VALUES (@n, @a, @e, @p);", cn))
                    {
                        cmd.Parameters.Add("@n", SqlDbType.VarChar, 100).Value = nombre;
                        cmd.Parameters.Add("@a", SqlDbType.VarChar, 100).Value = apellido;
                        cmd.Parameters.Add("@e", SqlDbType.VarChar, 150).Value = email;
                        cmd.Parameters.Add("@p", SqlDbType.VarBinary, 32).Value = hash;

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("¡Cuenta creada! Ya puedes iniciar sesión.", "Registro",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                //Regresamos al login
                var login = new Form1();
                login.Show();
                this.Close();
            }
            //DEBUG
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar: " + ex.Message, "Registro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
   }

