using System;

namespace ProyectoVeterinaria
{
    internal class InventarioDTO
    {
        public int IdInventario { get; set; }
        public int IdMedicamento { get; set; }
        public int CantidadDisponible { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public int Dosis { get; set; }
    }
}