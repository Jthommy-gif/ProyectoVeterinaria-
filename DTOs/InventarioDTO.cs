using System;

namespace ProyectoVeterinaria.DTOs
{
    internal class InventarioDTO
    {
        public int IdInventario { get; set; }
        public int IdMedicamento { get; set; }
        public string NombreMedicamento { get; set; } = string.Empty;
        public string LaboratorioFabricante { get; set; } = string.Empty;
        public int CantidadDisponible { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public int Dosis { get; set; }
    }
}