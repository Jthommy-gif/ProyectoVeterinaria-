using ProyectoVeterinaria;
using System;


namespace TuProyecto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            

            ClientePropietario miCliente = new ClientePropietario();
            miCliente.Id = "1";
            miCliente.Nombre = "Jim Thommy";
            miCliente.Telefono = "8888-8888";
            miCliente.Correo = "jim@correo.com";
            miCliente.Direccion = "Miramar, Puntarenas";

            // Usando un método heredado de la clase base 'Persona'
            if (miCliente.ValidarDatos())
            {
                miCliente.MostrarInformacion();
            }

            // Ejemplo con Veterinario (que también hereda de Persona)
            Veterinarios miVet = new Veterinarios();
            miVet.Nombre = "Dr. Carlos";
            miVet.Especialidad = "Cirugía Menor";
            miVet.RegistrarEmpleados();
        }
    }
}
