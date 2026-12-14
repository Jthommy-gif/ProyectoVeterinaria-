using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoVeterinaria.Modelos
{
    internal class Animales
    {
        public string IdAnimal { get; set; }
        public string Nombre { get; set; }
        public string IdEspecie { get; set; }
        public int Sexo { get; set; }
        public string Raza { get; set; }
        public int Edad { get; set; }
        public float Peso { get; set; }
        public string Color { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public bool EstadoSalud { get; set; }

        public void RegistrarMascotas()
        {
            Console.WriteLine($"Mascota {Nombre} registrada con éxito.");
        }

        public void ActualizarExpediente()
        {
            Console.WriteLine($"Actualizando expediente de {Nombre}...");
        }

        public void ConsultarHistorial()
        {
            Console.WriteLine($"Consultando historial clínico de {Nombre}...");
        }
    }
}
