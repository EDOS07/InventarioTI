using Npgsql;
using InventarioTI.Modelos;
using System;
using System.Collections.Generic;

namespace InventarioTI.Datos
{
    public class EquipoDatos
    {
        /// <summary>
        /// Inserta un nuevo equipo en PostgreSQL.
        /// </summary>
        public static bool GuardarEquipo(Equipo equipo)
        {
            string sql = @"
                INSERT INTO inventario_ti (
                    codigo_barras, estado, nombre_usuario, area, 
                    tipo_equipo, marca, modelo, numero_serie, tiene_eliminador,
                    procesador, sistema_operativo, arquitectura, ram_cantidad_gb, 
                    ram_tipo, ram_modulos_instalados, almacenamiento, 
                    url_imagen_equipo, factura_numero, url_archivo_factura, 
                    url_carta_responsiva, comentarios
                ) VALUES (
                    @codigo_barras, @estado, @nombre_usuario, @area, 
                    @tipo_equipo, @marca, @modelo, @numero_serie, @tiene_eliminador,
                    @procesador, @sistema_operativo, @arquitectura, @ram_cantidad_gb, 
                    @ram_tipo, @ram_modulos_instalados, @almacenamiento::jsonb, 
                    @url_imagen_equipo, @factura_numero, @url_archivo_factura, 
                    @url_carta_responsiva, @comentarios
                );";

            using (var conn = ConexionBD.ObtenerConexion())
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@codigo_barras", equipo.CodigoBarras);
                cmd.Parameters.AddWithValue("@estado", equipo.Estado);
                cmd.Parameters.AddWithValue("@nombre_usuario", equipo.NombreUsuario);
                cmd.Parameters.AddWithValue("@area", equipo.Area);
                cmd.Parameters.AddWithValue("@tipo_equipo", equipo.TipoEquipo);
                cmd.Parameters.AddWithValue("@marca", equipo.Marca);
                cmd.Parameters.AddWithValue("@modelo", equipo.Modelo);
                cmd.Parameters.AddWithValue("@numero_serie", equipo.NumeroSerie);
                cmd.Parameters.AddWithValue("@tiene_eliminador", equipo.TieneEliminador);
                cmd.Parameters.AddWithValue("@procesador", equipo.Procesador);
                cmd.Parameters.AddWithValue("@sistema_operativo", equipo.SistemaOperativo);
                cmd.Parameters.AddWithValue("@arquitectura", equipo.Arquitectura);
                cmd.Parameters.AddWithValue("@ram_cantidad_gb", equipo.RamCantidadGb);
                cmd.Parameters.AddWithValue("@ram_tipo", equipo.RamTipo);
                cmd.Parameters.AddWithValue("@ram_modulos_instalados", equipo.RamModulosInstalados);
                cmd.Parameters.AddWithValue("@almacenamiento", equipo.AlmacenamientoJson);
                cmd.Parameters.AddWithValue("@url_imagen_equipo", equipo.UrlImagenEquipo ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@factura_numero", equipo.FacturaNumero ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@url_archivo_factura", equipo.UrlArchivoFactura ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@url_carta_responsiva", equipo.UrlCartaResponsiva ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@comentarios", equipo.Comentarios ?? (object)DBNull.Value);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>
        /// Obtiene todos los equipos para mostrarlos en el DataGridView.
        /// </summary>
        public static List<Equipo> ObtenerTodos()
        {
            var lista = new List<Equipo>();
            string sql = "SELECT * FROM inventario_ti ORDER BY id DESC;";

            using (var conn = ConexionBD.ObtenerConexion())
            using (var cmd = new NpgsqlCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    lista.Add(new Equipo
                    {
                        Id = Convert.ToInt32(reader["id"]),
                        CodigoBarras = reader["codigo_barras"].ToString()!,
                        FechaRegistro = Convert.ToDateTime(reader["fecha_registro"]),
                        Estado = reader["estado"].ToString()!,
                        NombreUsuario = reader["nombre_usuario"].ToString()!,
                        Area = reader["area"].ToString()!,
                        TipoEquipo = reader["tipo_equipo"].ToString()!,
                        Marca = reader["marca"].ToString()!,
                        Modelo = reader["modelo"].ToString()!,
                        NumeroSerie = reader["numero_serie"].ToString()!,
                        TieneEliminador = Convert.ToBoolean(reader["tiene_eliminador"]),
                        Procesador = reader["procesador"].ToString()!,
                        SistemaOperativo = reader["sistema_operativo"].ToString()!,
                        Arquitectura = Convert.ToInt32(reader["arquitectura"]),
                        RamCantidadGb = Convert.ToInt32(reader["ram_cantidad_gb"]),
                        RamTipo = reader["ram_tipo"].ToString()!,
                        RamModulosInstalados = Convert.ToInt32(reader["ram_modulos_instalados"]),
                        AlmacenamientoJson = reader["almacenamiento"].ToString()!,
                        UrlImagenEquipo = reader["url_imagen_equipo"]?.ToString() ?? "",
                        FacturaNumero = reader["factura_numero"]?.ToString() ?? "",
                        UrlArchivoFactura = reader["url_archivo_factura"]?.ToString() ?? "",
                        UrlCartaResponsiva = reader["url_carta_responsiva"]?.ToString() ?? "",
                        Comentarios = reader["comentarios"]?.ToString() ?? ""
                    });
                }
            }
            return lista;
        }
    }
}