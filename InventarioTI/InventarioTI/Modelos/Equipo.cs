using System;

namespace InventarioTI.Modelos
{
    public class Equipo
    {
        public int Id { get; set; }
        public string CodigoBarras { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
        public string Estado { get; set; } = "En Resguardo";
        public string NombreUsuario { get; set; } = "N/A";
        public string Area { get; set; } = "Sistemas";

        // Hardware Principal
        public string TipoEquipo { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string NumeroSerie { get; set; } = string.Empty;
        public bool TieneEliminador { get; set; } = true;

        // Especificaciones
        public string Procesador { get; set; } = string.Empty;
        public string SistemaOperativo { get; set; } = string.Empty;
        public int Arquitectura { get; set; } = 64;
        public int RamCantidadGb { get; set; }
        public string RamTipo { get; set; } = "DDR4";
        public int RamModulosInstalados { get; set; } = 1;

        // Discos (Formato JSON)
        public string AlmacenamientoJson { get; set; } = "[]";

        // Archivos y Facturación
        public string UrlImagenEquipo { get; set; } = string.Empty;
        public string FacturaNumero { get; set; } = string.Empty;
        public string UrlArchivoFactura { get; set; } = string.Empty;
        public string UrlCartaResponsiva { get; set; } = string.Empty;
        public string Comentarios { get; set; } = string.Empty;
    }
}