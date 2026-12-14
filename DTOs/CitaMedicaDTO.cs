using System;

namespace ProyectoVeterinaria
{
    public class CitaMedicaDTO
    {
        public int IdCita { get; set; }
        public string IdCodigoVeterinario { get; set; } = string.Empty;
        public string NombreVeterinario { get; set; } = string.Empty;
        public int? IdTratamiento { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan Hora { get; set; }
        public string MotivoConsulta { get; set; } = string.Empty;
        public bool EstadoCita { get; set; }
    }
}