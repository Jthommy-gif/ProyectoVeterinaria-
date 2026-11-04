using System;

namespace ProyectoVeterinaria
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