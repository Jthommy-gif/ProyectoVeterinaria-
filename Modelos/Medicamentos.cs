using System;
using System.Collections.Generic;
using System.Text;
namespace ProyectoVeterinaria.Modelos
{
    internal class Medicamentos
    {
        public int IdMedicamento { get; set; }
        public string NombreMedicamen { get; set; } = string.Empty;
        public string? LaboratorioFabric { get; set; }
        public string LaboratorioFabricante { get; set; } = string.Empty;

        public void RegistrarMedicamentos()
        {
            Console.WriteLine($"Medicamento {NombreMedicamen} preparado para registro.");
        }

        public void GenerarReportes()
        {
            Console.WriteLine($"Reporte -> ID: {IdMedicamento} | Nombre: {NombreMedicamen} | Fabricante: {LaboratorioFabricante}");
        }
    }
}