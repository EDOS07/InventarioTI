using Npgsql;
using System;

namespace InventarioTI.Datos
{
    public class ConexionBD
    {
        // Cadena de conexión hacia tu servidor local de Postgres
        private static readonly string cadenaConexion =
            "Host=localhost;" +
            "Port=5432;" +
            "Username=postgres;" +
            "Password=admin;" +
            "Database=Inventario;";

        /// <summary>
        /// Obtiene y abre una nueva conexión con PostgreSQL.
        /// </summary>
        public static NpgsqlConnection ObtenerConexion()
        {
            var conexion = new NpgsqlConnection(cadenaConexion);
            conexion.Open();
            return conexion;
        }

        /// <summary>
        /// Prueba si la base de datos responde correctamente.
        /// </summary>
        public static bool ProbarConexion(out string mensajeError)
        {
            try
            {
                using (var conn = ObtenerConexion())
                {
                    mensajeError = string.Empty;
                    return true;
                }
            }
            catch (Exception ex)
            {
                mensajeError = ex.Message;
                return false;
            }
        }
    }
}