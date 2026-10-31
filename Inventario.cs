using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoVeterinaria
{
    internal class Inventario
    {
        public string IdInventario { get; set; }
        public string IdMedicamento { get; set; }
        public int CantidadDisponible { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public int Dosis { get; set; }

        public void RegistrarInventario()
        {
            Console.WriteLine("Inventario registrado.");
        }
        public void ActualizarCantidadDisp()
        {
            Console.WriteLine("Stock actualizado.");
        }
        public void ConsultarInventario()
        {
            Console.WriteLine($"Disponible: {CantidadDisponible}");
        }
        public void SalidasInventario()
        {
            Console.WriteLine("Salida registrada.");
        }
    }
}
