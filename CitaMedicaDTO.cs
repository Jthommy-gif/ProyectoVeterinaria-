namespace ProyectoVeterinaria
{
    public class CitaMedicaDTO
    {
        public int IdCita { get; set; }
        public string IdCodigoVeterinario { get; set; } = string.Empty;
        public string NombreVeterinario { get; set; } = string.Empty; // Viene por JOIN con Veterinarios
        public int? IdTratamiento { get; set; } // Puede ser NULL al programar una cita nueva
        public DateTime Fecha { get; set; }
        public TimeSpan Hora { get; set; }
        public string MotivoConsulta { get; set; } = string.Empty;
        public bool EstadoCita { get; set; }
    }
}