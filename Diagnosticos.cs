using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoVeterinaria
{
    internal class Diagnosticos
    {
        public int IdTratamiento { get; set; }
        public string TratamientoEspecial { get; set; }
        public string NombreMedicamen { get; set; }
        public int ControlPeriodico { get; set; }
        public string NombreTratamiento { get; set; }
        public float PrecioTratamiento { get; set; }
        public string DescripTratamiento { get; set; }
        public int DuracionTratamiento { get; set; }
        public string Observaciones { get; set; }

        public void RegistrarDiagnostico()
        {
            Console.WriteLine("Diagnóstico registrado.");
        }
        public void AsignarTratamientos()
        {
            Console.WriteLine("Tratamiento asignado.");
        }
        public void RegistrarVacunas()
        {
            Console.WriteLine("Vacuna registrada.");
        }
    }
}
