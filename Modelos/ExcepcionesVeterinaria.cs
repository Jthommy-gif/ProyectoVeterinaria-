using System;

namespace ProyectoVeterinaria.Modelos
{
    public class ClienteNoEncontradoException : Exception
    {
        public ClienteNoEncontradoException(string mensaje) : base(mensaje) { }
    }

    public class DatoInvalidoException : Exception
    {
        public DatoInvalidoException(string mensaje) : base(mensaje) { }
    }
}