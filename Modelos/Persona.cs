using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoVeterinaria.Modelos
{
    internal class Persona
    {
        public string Id { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }

        public bool ValidarDatos()
        {
            return !string.IsNullOrEmpty(Id) && !string.IsNullOrEmpty(Nombre);
        }
    }
}
