using System;
using System.Collections.Generic;
using ProyectoVeterinaria.DTOs;
using ProyectoVeterinaria.Modelos;

namespace ProyectoVeterinaria
{
    internal partial class Program
    {
        static void MenuClientesPropietarios()
        {
            int op = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("--- CLIENTES PROPIETARIOS ---");
                Console.WriteLine("1. Registrar Cliente");
                Console.WriteLine("2. Listar Clientes");
                Console.WriteLine("3. Buscar Cliente por Identificación");
                Console.WriteLine("4. Actualizar Cliente");
                Console.WriteLine("5. Eliminar Cliente por Identificación");
                Console.WriteLine("6. Volver al Menú Principal");
                Console.Write("\nSeleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out op))
                {
                    Console.WriteLine("\n[Error]: Ingrese un número válido.");
                    Console.ReadKey();
                    continue;
                }

                switch (op)
                {
                    case 1:
                        RegistrarClienteConsola();
                        break;
                    case 2:
                        ListarClientesConsola();
                        break;
                    case 3:
                        BuscarClienteConsola();
                        break;
                    case 4:
                        ActualizarClienteConsola();
                        break;
                    case 5:
                        EliminarClienteConsola();
                        break;
                    case 6:
                        return;
                    default:
                        Console.WriteLine("\n[Error]: Opción no válida.");
                        break;
                }

                if (op != 6)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (op != 6);
        }

        private static void RegistrarClienteConsola()
        {
            Console.Clear();
            Console.WriteLine("--- REGISTRAR CLIENTE PROPIETARIO ---");
            Console.WriteLine("(Escriba CANCELAR en cualquier momento para abortar el registro)\n");

            try
            {
                var cliente = new ClientePropietarioDTO
                {
                    Identificacion = LeerTextoObligatorio("Identificación: "),
                    Nombre = LeerTextoObligatorio("Nombre completo: "),
                    Telefono = LeerTextoObligatorio("Teléfono: "),
                    Correo = LeerTextoObligatorio("Correo: "),
                    Direccion = LeerTextoObligatorio("Dirección: "),
                    FechaRegistro = DateTime.Now
                };

                int id = clienteDao.Insertar(cliente);
                Console.WriteLine($"\n¡Cliente registrado con éxito! ID asignado: #{id}");
            }
            catch (DatoInvalidoException ex)
            {
                Console.WriteLine($"\n[Aviso]: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al registrar cliente]: {ex.Message}");
            }
        }

        private static void ListarClientesConsola()
        {
            Console.Clear();
            Console.WriteLine("--- LISTADO DE CLIENTES PROPIETARIOS ---");

            try
            {
                List<ClientePropietarioDTO> lista = clienteDao.ObtenerTodos();
                if (lista.Count == 0)
                {
                    Console.WriteLine("\nNo hay clientes registrados.");
                    return;
                }

                foreach (var c in lista)
                {
                    Console.WriteLine(
                        $"#{c.IdCliente,-4} | ID: {c.Identificacion,-14} | Nombre: {c.Nombre,-22} | " +
                        $"Tel: {c.Telefono,-12} | Correo: {c.Correo}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al listar clientes]: {ex.Message}");
            }
        }

        private static void BuscarClienteConsola()
        {
            Console.Clear();
            Console.WriteLine("--- BUSCAR CLIENTE POR IDENTIFICACIÓN ---");

            try
            {
                string ident = LeerTextoObligatorio("Ingrese la identificación: ");
                ClientePropietarioDTO? c = clienteDao.ObtenerPorIdentificacion(ident);
                if (c == null)
                    throw new ClienteNoEncontradoException($"No se encontró ningún cliente con identificación '{ident}'.");

                Console.WriteLine($"\nID Cliente : #{c.IdCliente}");
                Console.WriteLine($"Identif.   : {c.Identificacion}");
                Console.WriteLine($"Nombre     : {c.Nombre}");
                Console.WriteLine($"Teléfono   : {c.Telefono}");
                Console.WriteLine($"Correo     : {c.Correo}");
                Console.WriteLine($"Dirección  : {c.Direccion}");
                Console.WriteLine($"Registro   : {c.FechaRegistro:yyyy-MM-dd HH:mm}");
            }
            catch (ClienteNoEncontradoException ex)
            {
                Console.WriteLine($"\n[Aviso]: {ex.Message}");
            }
            catch (DatoInvalidoException ex)
            {
                Console.WriteLine($"\n[Aviso]: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al buscar cliente]: {ex.Message}");
            }
        }

        private static void ActualizarClienteConsola()
        {
            Console.Clear();
            Console.WriteLine("--- ACTUALIZAR CLIENTE ---");

            try
            {
                string ident = LeerTextoObligatorio("Ingrese la identificación del cliente a actualizar: ");
                ClientePropietarioDTO? c = clienteDao.ObtenerPorIdentificacion(ident);
                if (c == null)
                    throw new ClienteNoEncontradoException($"No se encontró ningún cliente con identificación '{ident}'.");

                Console.Write($"Nombre ({c.Nombre}) [Enter = mantener]: ");
                string nombre = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(nombre)) c.Nombre = nombre;

                Console.Write($"Teléfono ({c.Telefono}) [Enter = mantener]: ");
                string tel = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(tel)) c.Telefono = tel;

                Console.Write($"Correo ({c.Correo}) [Enter = mantener]: ");
                string correo = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(correo)) c.Correo = correo;

                Console.Write($"Dirección ({c.Direccion}) [Enter = mantener]: ");
                string dir = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(dir)) c.Direccion = dir;

                bool ok = clienteDao.Actualizar(c);
                Console.WriteLine(ok ? "\n¡Cliente actualizado!" : "\n[Aviso]: No se pudo actualizar.");
            }
            catch (ClienteNoEncontradoException ex)
            {
                Console.WriteLine($"\n[Aviso]: {ex.Message}");
            }
            catch (DatoInvalidoException ex)
            {
                Console.WriteLine($"\n[Aviso]: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al actualizar cliente]: {ex.Message}");
            }
        }

        private static void EliminarClienteConsola()
        {
            Console.Clear();
            Console.WriteLine("--- ELIMINAR CLIENTE ---");

            try
            {
                string ident = LeerTextoObligatorio("Ingrese la identificación del cliente a eliminar: ");
                bool ok = clienteDao.EliminarPorIdentificacion(ident);
                if (!ok)
                    throw new ClienteNoEncontradoException($"No se encontró ningún cliente con identificación '{ident}'.");

                Console.WriteLine("\n¡Cliente eliminado!");
            }
            catch (ClienteNoEncontradoException ex)
            {
                Console.WriteLine($"\n[Aviso]: {ex.Message}");
            }
            catch (DatoInvalidoException ex)
            {
                Console.WriteLine($"\n[Aviso]: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al eliminar cliente]: {ex.Message}");
            }
        }
    }
}