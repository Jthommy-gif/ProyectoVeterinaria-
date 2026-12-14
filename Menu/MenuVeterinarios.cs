using System;
using System.Collections.Generic;
using ProyectoVeterinaria.DTOs;

namespace ProyectoVeterinaria
{
    internal partial class Program
    {
        static void MenuVeterinarios()
        {
            int opcionVet = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("--- GESTIÓN DE VETERINARIOS ---");
                Console.WriteLine("1. Registrar Veterinario");
                Console.WriteLine("2. Listar Veterinarios");
                Console.WriteLine("3. Actualizar Veterinario");
                Console.WriteLine("4. Eliminar Veterinario");
                Console.WriteLine("5. Volver al Menú Principal");
                Console.Write("\nSeleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcionVet))
                {
                    Console.WriteLine("\n[Error]: Debe ingresar un número válido.");
                    Console.ReadKey();
                    continue;
                }

                switch (opcionVet)
                {
                    case 1:
                        RegistrarVeterinarioConsola();
                        break;
                    case 2:
                        ListarVeterinariosConsola();
                        break;
                    case 3:
                        ActualizarVeterinarioConsola();
                        break;
                    case 4:
                        EliminarVeterinarioConsola();
                        break;
                    case 5:
                        return;
                    default:
                        Console.WriteLine("\n[Error]: Opción no válida.");
                        break;
                }

                if (opcionVet != 5)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcionVet != 5);
        }

        private static void RegistrarVeterinarioConsola()
        {
            Console.Clear();
            Console.WriteLine("==================================================");
            Console.WriteLine("            REGISTRAR NUEVO VETERINARIO           ");
            Console.WriteLine("==================================================");

            try
            {
                var vet = new VeterinarioDTO();

                Console.Write("1. Código del Veterinario (ej. VET-001): ");
                vet.IdCodigoVeterinario = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("2. Nombre completo: ");
                vet.Nombre = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("3. Especialidad (ej. Cirugía, Dermatología): ");
                vet.Especialidad = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("4. Horario (ej. L-V 08:00-17:00): ");
                vet.Horario = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("5. Años de experiencia (número entero): ");
                if (!int.TryParse(Console.ReadLine(), out int anhos) || anhos < 0)
                {
                    Console.WriteLine("\n[Error]: Años de experiencia inválidos.");
                    return;
                }
                vet.AnhosExperiencia = anhos;

                Console.Write("6. Salario: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal salario) || salario < 0)
                {
                    Console.WriteLine("\n[Error]: Salario inválido.");
                    return;
                }
                vet.Salario = salario;

                Console.Write("7. Teléfono: ");
                vet.Telefono = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("8. Correo electrónico: ");
                vet.Correo = Console.ReadLine()?.Trim() ?? string.Empty;

                int nuevoId = veterinarioDao.Insertar(vet);
                Console.WriteLine($"\n¡Veterinario registrado con éxito! ID asignado: #{nuevoId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al registrar]: {ex.Message}");
            }
        }

        private static void ListarVeterinariosConsola()
        {
            Console.Clear();
            Console.WriteLine("======================================================================");
            Console.WriteLine("                       LISTADO DE VETERINARIOS                        ");
            Console.WriteLine("======================================================================");

            try
            {
                List<VeterinarioDTO> lista = veterinarioDao.ObtenerTodos();
                if (lista.Count == 0)
                {
                    Console.WriteLine("\nNo hay veterinarios registrados.");
                    return;
                }

                foreach (var v in lista)
                {
                    Console.WriteLine("----------------------------------------------------------------------");
                    Console.WriteLine($" ID        : #{v.IdVeterinario,-5} | Código      : {v.IdCodigoVeterinario}");
                    Console.WriteLine($" Nombre    : {v.Nombre,-25} | Especialidad: {v.Especialidad}");
                    Console.WriteLine($" Horario   : {v.Horario,-25} | Experiencia : {v.AnhosExperiencia} año(s)");
                    Console.WriteLine($" Salario   : {v.Salario:N2}");
                    Console.WriteLine($" Teléfono  : {v.Telefono,-25} | Correo      : {v.Correo}");
                }
                Console.WriteLine("----------------------------------------------------------------------");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al listar]: {ex.Message}");
            }
        }

        private static void ActualizarVeterinarioConsola()
        {
            Console.Clear();
            Console.WriteLine("--- ACTUALIZAR VETERINARIO ---");

            try
            {
                Console.Write("Ingrese el ID del Veterinario a actualizar: ");
                if (!int.TryParse(Console.ReadLine(), out int idVet))
                {
                    Console.WriteLine("\n[Error]: ID inválido.");
                    return;
                }

                VeterinarioDTO? existente = veterinarioDao.ObtenerPorId(idVet);
                if (existente == null)
                {
                    Console.WriteLine("\n[Aviso]: No se encontró ningún veterinario con ese ID.");
                    return;
                }

                Console.Write($"Código ({existente.IdCodigoVeterinario}): ");
                string codigo = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(codigo)) existente.IdCodigoVeterinario = codigo;

                Console.Write($"Nombre ({existente.Nombre}): ");
                string nombre = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(nombre)) existente.Nombre = nombre;

                Console.Write($"Especialidad ({existente.Especialidad}): ");
                string esp = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(esp)) existente.Especialidad = esp;

                Console.Write($"Horario ({existente.Horario}): ");
                string horario = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(horario)) existente.Horario = horario;

                Console.Write($"Años experiencia ({existente.AnhosExperiencia}): ");
                string expInput = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(expInput) && int.TryParse(expInput, out int anhos) && anhos >= 0)
                    existente.AnhosExperiencia = anhos;

                Console.Write($"Salario ({existente.Salario:N2}): ");
                string salInput = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(salInput) && decimal.TryParse(salInput, out decimal salario) && salario >= 0)
                    existente.Salario = salario;

                Console.Write($"Teléfono ({existente.Telefono}): ");
                string tel = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(tel)) existente.Telefono = tel;

                Console.Write($"Correo ({existente.Correo}): ");
                string correo = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(correo)) existente.Correo = correo;

                bool actualizado = veterinarioDao.Actualizar(existente);
                Console.WriteLine(actualizado
                    ? "\n¡Veterinario actualizado con éxito!"
                    : "\n[Aviso]: No se pudo actualizar el registro.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al actualizar]: {ex.Message}");
            }
        }

        private static void EliminarVeterinarioConsola()
        {
            Console.Clear();
            Console.WriteLine("--- ELIMINAR VETERINARIO ---");
            Console.Write("Ingrese el ID del Veterinario a eliminar: ");
            if (!int.TryParse(Console.ReadLine(), out int idVet))
            {
                Console.WriteLine("\n[Error]: ID inválido.");
                return;
            }

            try
            {
                bool eliminado = veterinarioDao.Eliminar(idVet);
                Console.WriteLine(eliminado
                    ? "\n¡Veterinario eliminado con éxito!"
                    : "\n[Aviso]: No se encontró el veterinario o no pudo eliminarse.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al eliminar]: {ex.Message}");
            }
        }
    }
}