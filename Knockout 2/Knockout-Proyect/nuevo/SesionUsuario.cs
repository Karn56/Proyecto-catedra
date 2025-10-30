namespace Proyecto_knockout
{
    public static class SesionUsuario
    {
        public static int IdUsuario { get; set; }
        public static string Email { get; set; }
        public static string NombreCompleto { get; set; }

        public static void Limpiar()
        {
            IdUsuario = 0;
            Email = null;
            NombreCompleto = null;
        }
    }
}