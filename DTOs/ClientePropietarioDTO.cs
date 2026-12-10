using System;

namespace ProyectoVeterinaria.DTOs
{
    internal class ClientePropietarioDTO
    {
        public int IdCliente { get; set; }
        public string Identificacion { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
    }
}