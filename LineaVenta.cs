using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoVeterinaria
{
    internal class LineaVenta
    {
        public string Id { get; set; }
        public string IdAnimal { get; set; }
        public int Cantidad { get; set; }
        public float Total { get; set; }

        public void CalcularTotal(float precioUnitario)
        {
            Total = Cantidad * precioUnitario;
        }
    }
}
