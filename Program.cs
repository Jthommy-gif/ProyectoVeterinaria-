using System;
using System.Collections.Generic;

namespace ProyectoVeterinaria
{
    internal class Program
    {
        // Listas y Colas principales del sistema
        static List<ClientePropietario> listaClientes = new List<ClientePropietario>();
        static Queue<CistasMedicas> colaCitas = new Queue<CistasMedicas>();

        static void Main(string[] args)
        {
            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("==========================================");
                Console.WriteLine("    SISTEMA DE GESTIÓN - VETERINARIA      ");
                Console.WriteLine("==========================================");
                Console.WriteLine("1. Gestión de Clientes");
                Console.WriteLine("2. Programar Cita Médica");
                Console.WriteLine("3. Atender Siguiente Cita");
                Console.WriteLine("4. Consultar Citas Pendientes");
                Console.WriteLine("5. Salir");
                Console.Write("\nSeleccione una opción: ");

                try
                {
                    string entrada = Console.ReadLine();
                    if (!int.TryParse(entrada, out opcion))
                    {
                        throw new DatoInvalidoException("Debe ingresar un número válido.");
                    }

                    switch (opcion)
                    {
                    case 1:
                        MenuClientes();
                    break;
                        case 2:
                        ProgramarCita();
                        break;
                    case 3:
                        AtenderCita();
                        break;
                    case 4:
                        ConsultarCitasPendientes();
                        break;
                    case 5:
                        Console.WriteLine("\n¡Gracias por usar el sistema! Saliendo...");
                        break;
                    default:
                        Console.WriteLine("\nOpción no válida. Intente de nuevo.");
                        break;
                    }
                }
                catch (DatoInvalidoException ex)
                {
                    Console.WriteLine($"\n[Error de Validación]: {ex.Message}");
                }
                catch (ClienteNoEncontradoException ex)
                {
                    Console.WriteLine($"\n[Error]: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[Error Inesperado]: {ex.Message}");
                }

                if (opcion != 5)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 5);
        }

        //Crud de clientes

        static void MenuClientes()
        {
            int opcionCliente = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("--- GESTIÓN DE CLIENTES PROPIETARIOS ---");
                Console.WriteLine("1. Registrar Cliente");
                Console.WriteLine("2. Consultar / Listar Clientes");
                Console.WriteLine("3. Actualizar Cliente");
                Console.WriteLine("4. Eliminar Cliente");
                Console.WriteLine("5. Volver al Menú Principal");
                Console.Write("\nSeleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcionCliente))
                {
                    throw new DatoInvalidoException("Entrada numérica inválida.");
                }

                switch (opcionCliente)
                {
                    case 1:
                        RegistrarCliente();
                        break;
                    case 2:
                        ListarClientes();
                        break;
                    case 3:
                        ActualizarCliente();
                        break;
                    case 4:
                        EliminarCliente();
                        break;
                    case 5:
                        break;
                    default:
                        Console.WriteLine("Opción incorrecta.");
                        break;
                }

                if (opcionCliente != 5)
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcionCliente != 5);
        }

        static void RegistrarCliente()
        {
            Console.Clear();
            Console.WriteLine("--- REGISTRAR NUEVO CLIENTE ---");
            ClientePropietario nuevo = new ClientePropietario();

            Console.Write("Ingrese Identificación: ");
            nuevo.Id = Console.ReadLine();

            // Validar si ya existe
            if (listaClientes.Exists(c => c.Id == nuevo.Id))
            {
                throw new DatoInvalidoException("Ya existe un cliente registrado con esta identificación.");
            }

            Console.Write("Ingrese Nombre completo: ");
            nuevo.Nombre = Console.ReadLine();

            Console.Write("Ingrese Teléfono: ");
            nuevo.Telefono = Console.ReadLine();

            Console.Write("Ingrese Correo: ");
            nuevo.Correo = Console.ReadLine();

            Console.Write("Ingrese Dirección: ");
            nuevo.Direccion = Console.ReadLine();

            nuevo.FechaRegistro = DateTime.Now;

            if (nuevo.ValidarDatos())
            {
                listaClientes.Add(nuevo);
                Console.WriteLine("\nCliente registrado exitosamente en la lista");
            }
            else
            {
                throw new DatoInvalidoException("Los datos ingresados no cumplen con las validaciones.");
            }
        }

        static void ListarClientes()
        {
            Console.Clear();
            Console.WriteLine("--- LISTA DE CLIENTES REGISTRADOS ---");
            if (listaClientes.Count == 0)
            {
                Console.WriteLine("No hay clientes registrados actualmente.");
                return;
            }

            foreach (var cliente in listaClientes)
            {
                Console.WriteLine($"-----------------------------------");
                Console.WriteLine($"ID: {cliente.Id}");
                Console.WriteLine($"Nombre: {cliente.Nombre}");
                Console.WriteLine($"Teléfono: {cliente.Telefono}");
                Console.WriteLine($"Correo: {cliente.Correo}");
                Console.WriteLine($"Dirección: {cliente.Direccion}");
                Console.WriteLine($"Fecha Registro: {cliente.FechaRegistro}");
            }
        }

        static void ActualizarCliente()
        {
            Console.Clear();
            Console.WriteLine("--- ACTUALIZAR CLIENTE ---");
            Console.Write("Ingrese la Identificación del cliente a actualizar: ");
            string idBuscado = Console.ReadLine();

            ClientePropietario cliente = listaClientes.Find(c => c.Id == idBuscado);
            if (cliente == null)
            {
                throw new ClienteNoEncontradoException("No se encontró ningún cliente con la identificación proporcionada.");
            }

            Console.Write($"Nuevo Nombre (Actual: {cliente.Nombre}): ");
            string nombre = Console.ReadLine();
            if (!string.IsNullOrEmpty(nombre)) cliente.Nombre = nombre;

            Console.Write($"Nuevo Teléfono (Actual: {cliente.Telefono}): ");
            string tel = Console.ReadLine();
            if (!string.IsNullOrEmpty(tel)) cliente.Telefono = tel;

            Console.Write($"Nuevo Correo (Actual: {cliente.Correo}): ");
            string correo = Console.ReadLine();
            if (!string.IsNullOrEmpty(correo)) cliente.Correo = correo;

            Console.Write($"Nueva Dirección (Actual: {cliente.Direccion}): ");
            string dir = Console.ReadLine();
            if (!string.IsNullOrEmpty(dir)) cliente.Direccion = dir;

            Console.WriteLine("\nCliente actualizado con éxito");
        }

        static void EliminarCliente()
        {
            Console.Clear();
            Console.WriteLine("--- ELIMINAR CLIENTE ---");
            Console.Write("Ingrese la Identificación del cliente a eliminar: ");
            string idBuscado = Console.ReadLine();

            ClientePropietario cliente = listaClientes.Find(c => c.Id == idBuscado);
            if (cliente == null)
            {
                throw new ClienteNoEncontradoException("No se encontró el cliente que desea eliminar.");
            }

            listaClientes.Remove(cliente);
            Console.WriteLine("\nCliente eliminado de la lista correctamente");
        }

        // Gestion de citas
        static void ProgramarCita()
        {
            Console.Clear();
            Console.WriteLine("--- PROGRAMAR NUEVA CITA MÉDICA ---");
            CistasMedicas nuevaCita = new CistasMedicas();

            Console.Write("Ingrese Nombre del Veterinario: ");
            nuevaCita.NombreVeterinario = Console.ReadLine();

            Console.Write("Ingrese Motivo de Consulta: ");
            nuevaCita.MotivoConsulta = Console.ReadLine();

            nuevaCita.Fecha = DateTime.Today;
            nuevaCita.Hora = DateTime.Now.TimeOfDay;
            nuevaCita.EstadoCita = true; // Activa

            // Agregar a la cola
            colaCitas.Enqueue(nuevaCita);
            nuevaCita.ProgramarCitas();
        }

        static void AtenderCita()
        {
            Console.Clear();
            Console.WriteLine("--- ATENCIÓN DE CITAS EN COLA ---");
            if (colaCitas.Count == 0)
            {
                Console.WriteLine("No hay citas pendientes en la cola.");
                return;
            }

            // Sacar de la cola la siguiente cita a atender
            CistasMedicas citaAtendida = colaCitas.Dequeue();
            Console.WriteLine($"Atendiendo cita con Dr(a). {citaAtendida.NombreVeterinario}");
            Console.WriteLine($"Motivo: {citaAtendida.MotivoConsulta}");
            Console.WriteLine("La cita ha sido procesada y removida de la cola con éxito");
        }

        static void ConsultarCitasPendientes()
        {
            Console.Clear();
            Console.WriteLine("--- CITAS PENDIENTES EN COLA ---");
            if (colaCitas.Count == 0)
            {
                Console.WriteLine("No hay citas en espera.");
                return;
            }

            int posicion = 1;
            foreach (var cita in colaCitas)
            {
                Console.WriteLine($"{posicion}. Veterinario: {cita.NombreVeterinario} | Motivo: {cita.MotivoConsulta} | Hora: {cita.Hora}");
                posicion++;
            }
        }
    }
}