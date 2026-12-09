using System;

namespace ProyectoVeterinaria
{
    internal class DiagnosticoDTO
    {
        public int IdTratamiento { get; set; }
        public int IdAnimal { get; set; }
        public string TratamientoEspecial { get; set; } = string.Empty;
        public string NombreMedicamento { get; set; } = string.Empty;
        public string ControlPeriodico { get; set; } = string.Empty;
        public string NombreTratamiento { get; set; } = string.Empty;
        public decimal PrecioTratamiento { get; set; }
        public string DescripTratamiento { get; set; } = string.Empty;
        public int DuracionTratamiento { get; set; }
        public string Observaciones { get; set; } = string.Empty;
    }
}