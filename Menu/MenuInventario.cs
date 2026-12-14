using System;
using System.Collections.Generic;
using ProyectoVeterinaria.DTOs;
using ProyectoVeterinaria.Modelos;

namespace ProyectoVeterinaria
{
    internal partial class Program
    {
        static void MenuInventario()
        {
            int opcionInv = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("--- CONTROL DE INVENTARIO ---");
                Console.WriteLine("1. Registrar Ítem de Inventario");
                Console.WriteLine("2. Consultar Inventario");
                Console.WriteLine("3. Actualizar Cantidad Disponible");
                Console.WriteLine("4. Registrar Salida de Inventario");
                Console.WriteLine("5. Volver al Menú Principal");
                Console.Write("\nSeleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcionInv))
                {
                    Console.WriteLine("\n[Error]: Debe ingresar un número válido.");
                    Console.ReadKey();
                    continue;
                }

                switch (opcionInv)
                {
                    case 1:
                        RegistrarInventarioConsola();
                        break;
                    case 2:
                        ListarInventarioConsola();
                        break;
                    case 3:
                        ActualizarCantidadDisponibleConsola();
                        break;
                    case 4:
                        RegistrarSalidaInventarioConsola();
                        break;
                    case 5:
                        return;
                    default:
                        Console.WriteLine("\n[Error]: Opción no válida.");
                        break;
                }

                if (opcionInv != 5)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcionInv != 5);
        }

        private static void RegistrarInventarioConsola()
        {
            Console.Clear();
            Console.WriteLine("--- REGISTRAR INVENTARIO ---");
            Console.WriteLine("(Escriba CANCELAR en cualquier momento para abortar)\n");

            try
            {
                var item = new InventarioDTO
                {
                    IdMedicamento = LeerEntero("ID Medicamento (entero >= 0, 0 para autoasignar): ", minValor: 0),
                    NombreMedicamento = LeerTextoObligatorio("Nombre del medicamento: "),
                    LaboratorioFabricante = LeerTextoObligatorio("Laboratorio fabricante (ej. General): "),
                    CantidadDisponible = LeerEntero("Cantidad disponible: ", minValor: 0),
                    Dosis = LeerEntero("Dosis (entero): ", minValor: 0),
                    FechaVencimiento = LeerFecha("Fecha de vencimiento (yyyy-MM-dd): ")
                };

                int idInv = inventarioDao.RegistrarInventario(item);
                Console.WriteLine($"\n¡Inventario registrado con éxito! ID Inventario: #{idInv}");
            }
            catch (DatoInvalidoException ex)
            {
                Console.WriteLine($"\n[Aviso]: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al registrar inventario]: {ex.Message}");
            }
        }

        private static void ListarInventarioConsola()
        {
            Console.Clear();
            Console.WriteLine("======================================================================");
            Console.WriteLine("                        INVENTARIO DISPONIBLE                         ");
            Console.WriteLine("======================================================================");

            try
            {
                List<InventarioDTO> items = inventarioDao.ListarInventario();
                if (items.Count == 0)
                {
                    Console.WriteLine("\nNo hay registros en el inventario.");
                    return;
                }

                foreach (var item in items)
                {
                    Console.WriteLine(
                        $"ID Inv: #{item.IdInventario,-4} | ID Med: {item.IdMedicamento,-4} | " +
                        $"Nombre: {item.NombreMedicamento,-18} | Stock: {item.CantidadDisponible,-5} | " +
                        $"Dosis: {item.Dosis,-4} | Vence: {item.FechaVencimiento:yyyy-MM-dd}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al consultar inventario]: {ex.Message}");
            }
        }

        private static void ActualizarCantidadDisponibleConsola()
        {
            Console.Clear();
            Console.WriteLine("--- ACTUALIZAR CANTIDAD DISPONIBLE ---");

            try
            {
                int idInv = LeerEntero("ID de Inventario: ", minValor: 1);
                int nuevaCantidad = LeerEntero("Nueva cantidad disponible: ", minValor: 0);

                bool ok = inventarioDao.ActualizarCantidadDisp(idInv, nuevaCantidad);
                Console.WriteLine(ok
                    ? "\n¡Cantidad disponible actualizada con éxito!"
                    : "\n[Aviso]: No se encontró el registro de inventario.");
            }
            catch (DatoInvalidoException ex)
            {
                Console.WriteLine($"\n[Aviso]: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al actualizar cantidad]: {ex.Message}");
            }
        }

        private static void RegistrarSalidaInventarioConsola()
        {
            Console.Clear();
            Console.WriteLine("--- REGISTRAR SALIDA DE INVENTARIO ---");

            try
            {
                int idInv = LeerEntero("ID de Inventario: ", minValor: 1);
                int cantidad = LeerEntero("Cantidad a descontar: ", minValor: 1);

                bool ok = inventarioDao.RegistrarSalidaInventario(idInv, cantidad);
                Console.WriteLine(ok
                    ? "\n¡Salida de inventario registrada y stock actualizado!"
                    : "\n[Aviso]: No se encontró el registro o no hay suficiente stock disponible.");
            }
            catch (DatoInvalidoException ex)
            {
                Console.WriteLine($"\n[Aviso]: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al registrar salida]: {ex.Message}");
            }
        }
    }
}