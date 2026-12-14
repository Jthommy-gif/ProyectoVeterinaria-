using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoVeterinaria.Modelos
{
    internal class CistasMedicas
    {
        public string IdcodigoVeterinario { get; set; }
        public string NombreVeterinario { get; set; }
        public int IdTratamiento { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan Hora { get; set; }
        public string MotivoConsulta { get; set; }
        public bool EstadoCita { get; set; }

        public void ProgramarCitas() 
        { 
            Console.WriteLine($"Cita con Dr. {NombreVeterinario} programada."); 
        }
        public void CancelarCitas() 
        { 
            EstadoCita = false; Console.WriteLine("Cita cancelada.");
        }
        public void ConsultarCitasPend()
        {
            Console.WriteLine("Consultando citas pendientes...");
        }
    }
}
