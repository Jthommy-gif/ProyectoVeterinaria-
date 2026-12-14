using System;
using ProyectoVeterinaria.Conexiones;
using ProyectoVeterinaria.DAOs;

namespace ProyectoVeterinaria
{
    internal partial class Program
    {
        private static readonly string CadenaConexion = ConexionBD.CadenaConexion;

        private static readonly CategoriaDAO categoriaDao = new CategoriaDAO();
        private static readonly AnimalDAO animalDao = new AnimalDAO();
        private static readonly ClientePropietarioDAO clienteDao = new ClientePropietarioDAO(CadenaConexion);
        private static readonly InventarioDAO inventarioDao = new InventarioDAO();
        private static readonly LineaVentaDAO lineaVentaDao = new LineaVentaDAO();
        private static readonly VeterinarioDAO veterinarioDao = new VeterinarioDAO(CadenaConexion);
        private static readonly CitasMedicasDAO citasDao = new CitasMedicasDAO();
        private static readonly DiagnosticoDAO diagnosticosDao = new DiagnosticoDAO();

        static void Main(string[] args)
        {
            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("==================================================");
                Console.WriteLine("        SISTEMA CLÍNICA VETERINARIA - MENÚ        ");
                Console.WriteLine("==================================================");
                Console.WriteLine("1. Citas Médicas");
                Console.WriteLine("2. Diagnósticos y Tratamientos");
                Console.WriteLine("3. Veterinarios");
                Console.WriteLine("4. Categorías y Animales");
                Console.WriteLine("5. Clientes Propietarios");
                Console.WriteLine("6. Inventario");
                Console.WriteLine("7. Línea de Venta / Factura");
                Console.WriteLine("8. Salir");
                Console.Write("\nSeleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("\n[Error]: Debe ingresar un número válido.");
                    Console.ReadKey();
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        MenuCitasMedicas();
                        break;
                    case 2:
                        MenuDiagnosticos();
                        break;
                    case 3:
                        MenuVeterinarios();
                        break;
                    case 4:
                        MenuCategoriasYAnimales();
                        break;
                    case 5:
                        MenuClientesPropietarios();
                        break;
                    case 6:
                        MenuInventario();
                        break;
                    case 7:
                        MenuLineaVenta();
                        break;
                    case 8:
                        Console.WriteLine("\n¡Gracias por usar el sistema! Saliendo...");
                        break;
                    default:
                        Console.WriteLine("\n[Error]: Opción no válida.");
                        break;
                }

                if (opcion != 8)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 8);
        }
    }
}