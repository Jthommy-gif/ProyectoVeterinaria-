using System;

namespace ProyectoVeterinaria.DTOs
{
    public class CategoriaDTO
    {
        public int IdEspecie { get; set; }
        public string NombreCategoria { get; set; } = string.Empty;
    }

    public class AnimalDTO
    {
        public int IdAnimal { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int IdEspecie { get; set; }
        public string? NombreCategoria { get; set; }
        public string Sexo { get; set; } = string.Empty;
        public string Raza { get; set; } = string.Empty;
        public int Edad { get; set; }
        public float Peso { get; set; }
        public string Color { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public bool EstadoSalud { get; set; }
    }

    public class ClientePropietarioDTO
    {
        public int IdCliente { get; set; }
        public string Identificacion { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
    }

    public class InventarioDTO
    {
        public int IdInventario { get; set; }
        public int IdMedicamento { get; set; }
        public string? NombreMedicamento { get; set; }
        public int CantidadDisponible { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public int Dosis { get; set; }
    }
}