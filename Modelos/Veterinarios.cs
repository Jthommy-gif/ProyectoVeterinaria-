using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ProyectoVeterinaria.Modelos
{
    internal class Veterinarios : Persona
    {
        public string IdcodigoVeterinario { get; set; }
        public string Especialidad { get; set; }
        public DateTime Horario { get; set; }
        public int AnhosExperiencia { get; set; }
        public decimal Salario { get; set; }

        public void RegistrarEmpleados()
        {
            Console.WriteLine($"Registrando al veterinario: {Nombre}");
        }

        public void AsignarEmpleadoDep()
        {
            Console.WriteLine($"Asignando departamento al veterinario {Nombre}");
        }
    }
}
