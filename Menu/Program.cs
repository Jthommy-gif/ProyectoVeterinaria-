using System;
using System.Windows.Forms;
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

        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Forms.FormMenuPrincipal());
        }

        private static void EjecutarMenuConsola()
        {
            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("==================================================");
                Console.WriteLine("      SISTEMA CLÍNICA VETERINARIA - FLUJO REAL    ");
                Console.WriteLine("==================================================");
                Console.WriteLine("  [1. REGISTRO BASE]");
                Console.WriteLine("  1. Clientes Propietarios");
                Console.WriteLine("  2. Categorías y Animales");
                Console.WriteLine("  3. Veterinarios");
                Console.WriteLine("  4. Inventario de Medicamentos");
                Console.WriteLine("  ------------------------------------------------");
                Console.WriteLine("  [2. ATENCIÓN Y FACTURACIÓN]");
                Console.WriteLine("  5. Citas Médicas");
                Console.WriteLine("  6. Diagnósticos y Tratamientos");
                Console.WriteLine("  7. Línea de Venta / Factura");
                Console.WriteLine("  ------------------------------------------------");
                Console.WriteLine("  8. Salir");
                Console.Write("\nSeleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("\n[Error]: Debe ingresar un número válido del 1 al 8.");
                    Console.ReadKey();
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        MenuClientesPropietarios();
                        break;
                    case 2:
                        MenuCategoriasYAnimales();
                        break;
                    case 3:
                        MenuVeterinarios();
                        break;
                    case 4:
                        MenuInventario();
                        break;
                    case 5:
                        MenuCitasMedicas();
                        break;
                    case 6:
                        MenuDiagnosticos();
                        break;
                    case 7:
                        MenuLineaVenta();
                        break;
                    case 8:
                        Console.WriteLine("\n¡Gracias por usar el sistema! Saliendo...");
                        break;
                    default:
                        Console.WriteLine("\n[Error]: Opción no válida (elija entre 1 y 8).");
                        break;
                }

                if (opcion != 8)
                {
                    Console.WriteLine("\nPresione cualquier tecla para volver al menú principal...");
                    Console.ReadKey();
                }

            } while (opcion != 8);
        }
    }
}