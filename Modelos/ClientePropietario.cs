using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ProyectoVeterinaria.Modelos
{
    internal class ClientePropietario : Persona
    {
        public string Direccion { get; set; }
        public DateTime FechaRegistro { get; set; }

        public void MostrarInformacion()
        {
            Console.WriteLine($"Cliente: {Nombre} | Tel: {Telefono} | Correo: {Correo}");
        }
    }
}
