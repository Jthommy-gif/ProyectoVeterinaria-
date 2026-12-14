using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoVeterinaria.Modelos
{
    internal class Categoria
    {
        public string IdEspecie { get; set; }
        public string NombreCategoria { get; set; }

        public void ConsultarCategoria()
        {
            Console.WriteLine($"Categoría: {NombreCategoria}");
        }
    }
}
