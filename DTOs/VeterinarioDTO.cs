using System;

namespace ProyectoVeterinaria.DTOs
{
    public class VeterinarioDTO
    {
        public int IdVeterinario { get; set; }
        public string IdCodigoVeterinario { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Especialidad { get; set; } = string.Empty;
        public string Horario { get; set; } = string.Empty;
        public int AnhosExperiencia { get; set; }
        public decimal Salario { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
    }
}