using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoVeterinaria
{
    internal class LineaVentaDTO
    {
        public int IdDetalle { get; set; }
        public int IdVenta { get; set; }
        public int IdAnimal { get; set; }
        public int Cantidad { get; set; }
        public decimal TotalLinea { get; set; }

        public void CalcularTotalLinea(decimal precioUnitario)
        {
            TotalLinea = Cantidad * precioUnitario;
        }
    }
}