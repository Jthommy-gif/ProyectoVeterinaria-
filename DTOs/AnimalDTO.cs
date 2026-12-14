using System;

namespace ProyectoVeterinaria.DTOs
{
    internal class AnimalDTO
    {
        public int IdAnimal { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int IdEspecie { get; set; }
        public string? NombreCategoria { get; set; }
        public int IdCliente { get; set; }
        public string? NombreCliente { get; set; }
        public string? IdentificacionCliente { get; set; }
        public string Sexo { get; set; } = string.Empty;
        public string Raza { get; set; } = string.Empty;
        public int Edad { get; set; }
        public float Peso { get; set; }
        public string Color { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public bool EstadoSalud { get; set; }
    }
}