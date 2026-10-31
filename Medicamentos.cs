using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoVeterinaria
{
    internal class Medicamentos
    {
        public string NombreMedicamen { get; set; }
        public string IdMedicamento { get; set; }
        public string LaboratorioFabric { get; set; }

        public void RegistrarMedicamentos()
        {
            Console.WriteLine($"Medicamento {NombreMedicamen} registrado.");
        }
        public void GenerarReportes()
        {
            Console.WriteLine("Generando reporte...");
        }
    }
}
