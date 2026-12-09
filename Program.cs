using System;
using System.Collections.Generic;
using System.Linq;
using ProyectoVeterinaria.DTOs;

namespace ProyectoVeterinaria
{
    internal class Program
    {
        private static readonly CitasMedicasDAO citasDao = new CitasMedicasDAO();
        private static readonly DiagnosticoDAO diagnosticosDao = new DiagnosticoDAO();
        private static readonly InventarioDAO inventarioDao = new InventarioDAO();
        private static readonly LineaVentaDAO lineaVentaDao = new LineaVentaDAO();
        private static readonly VeterinarioDAO veterinarioDao = new VeterinarioDAO(
            "Server=localhost;Database=VeterinariaDB;Trusted_Connection=True;TrustServerCertificate=True;");

        static void Main(string[] args)
        {
            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("==========================================");
                Console.WriteLine("     SISTEMA VETERINARIA - MÓDULO CITAS    ");
                Console.WriteLine("==========================================");
                Console.WriteLine("1. Programar Cita Médica");
                Console.WriteLine("2. Actualizar / Atender Cita");
                Console.WriteLine("3. Consultar Información");
                Console.WriteLine("4. Diagnósticos y Tratamientos");
                Console.WriteLine("5. Gestión de Veterinarios");
                Console.WriteLine("6. Línea de Venta / Factura");
                Console.WriteLine("7. Salir");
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
                        ProgramarCita();
                        break;
                    case 2:
                        ActualizarCita();
                        break;
                    case 3:
                        MenuConsultarInformacion();
                        break;
                    case 4:
                        MenuDiagnosticos();
                        break;
                    case 5:
                        MenuVeterinarios();
                        break;
                    case 6:
                        MenuLineaVenta();
                        break;
                    case 7:
                        Console.WriteLine("\n¡Gracias por usar el sistema! Saliendo...");
                        break;
                    default:
                        Console.WriteLine("\nOpción no válida.");
                        break;
                }

                if (opcion != 7)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 7);
        }

        static void MenuLineaVenta()
        {
            int opcionVenta = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("--- LÍNEA DE VENTA Y FACTURACIÓN ---");
                Console.WriteLine("1. Registrar Línea de Venta");
                Console.WriteLine("2. Ver Factura por ID de Venta");
                Console.WriteLine("3. Volver al Menú Principal");
                Console.Write("\nSeleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcionVenta))
                {
                    Console.WriteLine("\n[Error]: Debe ingresar un número válido.");
                    Console.ReadKey();
                    continue;
                }

                switch (opcionVenta)
                {
                    case 1:
                        RegistrarLineaVentaConsola();
                        break;
                    case 2:
                        VerFacturaPorVentaConsola();
                        break;
                    case 3:
                        return;
                    default:
                        Console.WriteLine("\n[Error]: Opción no válida.");
                        break;
                }

                if (opcionVenta != 3)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcionVenta != 3);
        }

        private static void RegistrarLineaVentaConsola()
        {
            Console.Clear();
            Console.WriteLine("==================================================");
            Console.WriteLine("            REGISTRAR LÍNEA DE VENTA              ");
            Console.WriteLine("==================================================");

            try
            {
                Console.Write("1. ID de Venta (número entero): ");
                if (!int.TryParse(Console.ReadLine(), out int idVenta) || idVenta <= 0)
                {
                    Console.WriteLine("\n[Error]: ID de venta inválido.");
                    return;
                }

                Console.Write("2. ID del Animal (número entero): ");
                if (!int.TryParse(Console.ReadLine(), out int idAnimal) || idAnimal <= 0)
                {
                    Console.WriteLine("\n[Error]: ID de animal inválido.");
                    return;
                }

                Console.Write("3. Cantidad (número entero): ");
                if (!int.TryParse(Console.ReadLine(), out int cantidad) || cantidad <= 0)
                {
                    Console.WriteLine("\n[Error]: Cantidad inválida.");
                    return;
                }

                Console.Write("4. Total de la línea (ej. 15000.00): ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal totalLinea) || totalLinea < 0)
                {
                    Console.WriteLine("\n[Error]: Total de línea inválido.");
                    return;
                }

                var linea = new LineaVentaDTO
                {
                    IdVenta = idVenta,
                    IdAnimal = idAnimal,
                    Cantidad = cantidad,
                    TotalLinea = totalLinea
                };

                lineaVentaDao.RegistrarLineaVenta(linea);
                Console.WriteLine("\n¡Línea de venta registrada con éxito!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al registrar línea]: {ex.Message}");
            }
        }

        private static void VerFacturaPorVentaConsola()
        {
            Console.Clear();
            Console.Write("Ingrese el ID de Venta a consultar: ");
            if (!int.TryParse(Console.ReadLine(), out int idVenta) || idVenta <= 0)
            {
                Console.WriteLine("\n[Error]: ID de venta inválido.");
                return;
            }

            try
            {
                List<LineaVentaDTO> lineas = lineaVentaDao.ListarPorVenta(idVenta);

                Console.Clear();
                Console.WriteLine("======================================================================");
                Console.WriteLine("                     CLÍNICA VETERINARIA - FACTURA                    ");
                Console.WriteLine("======================================================================");
                Console.WriteLine($" Venta # : {idVenta,-15} | Fecha emisión : {DateTime.Now:yyyy-MM-dd HH:mm}");
                Console.WriteLine("----------------------------------------------------------------------");

                if (lineas.Count == 0)
                {
                    Console.WriteLine("\nNo se encontraron líneas de venta registradas para este ID.");
                    Console.WriteLine("======================================================================");
                    return;
                }

                Console.WriteLine($" {"DETALLE",-10} | {"ID ANIMAL",-10} | {"CANTIDAD",-10} | {"TOTAL LÍNEA",15}");
                Console.WriteLine("----------------------------------------------------------------------");

                decimal totalFactura = 0m;
                int totalUnidades = 0;

                foreach (var l in lineas)
                {
                    totalFactura += l.TotalLinea;
                    totalUnidades += l.Cantidad;

                    Console.WriteLine($" #{l.IdDetalle,-9} | {l.IdAnimal,-10} | {l.Cantidad,-10} | {l.TotalLinea,15:N2}");
                }

                Console.WriteLine("----------------------------------------------------------------------");
                Console.WriteLine($" Ítems / Líneas : {lineas.Count,-10} | Unidades      : {totalUnidades}");
                Console.WriteLine($" TOTAL A PAGAR  : {totalFactura,51:N2}");
                Console.WriteLine("======================================================================");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al generar factura]: {ex.Message}");
            }
        }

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

                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();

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
                VeterinarioDTO vet = new VeterinarioDTO();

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

                Console.Write("6. Salario (ej. 1200.50 o 850000): ");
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

                Console.WriteLine($"Total de registros: {lista.Count}\n");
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
                existente.IdCodigoVeterinario = string.IsNullOrWhiteSpace(codigo) ? existente.IdCodigoVeterinario : codigo;

                Console.Write($"Nombre ({existente.Nombre}): ");
                string nombre = Console.ReadLine()?.Trim() ?? string.Empty;
                existente.Nombre = string.IsNullOrWhiteSpace(nombre) ? existente.Nombre : nombre;

                Console.Write($"Especialidad ({existente.Especialidad}): ");
                string esp = Console.ReadLine()?.Trim() ?? string.Empty;
                existente.Especialidad = string.IsNullOrWhiteSpace(esp) ? existente.Especialidad : esp;

                Console.Write($"Horario ({existente.Horario}): ");
                string horario = Console.ReadLine()?.Trim() ?? string.Empty;
                existente.Horario = string.IsNullOrWhiteSpace(horario) ? existente.Horario : horario;

                Console.Write($"Años experiencia ({existente.AnhosExperiencia}): ");
                string expInput = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(expInput))
                {
                    if (!int.TryParse(expInput, out int anhos) || anhos < 0)
                    {
                        Console.WriteLine("\n[Error]: Años de experiencia inválidos.");
                        return;
                    }
                    existente.AnhosExperiencia = anhos;
                }

                Console.Write($"Salario ({existente.Salario:N2}): ");
                string salInput = Console.ReadLine()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(salInput))
                {
                    if (!decimal.TryParse(salInput, out decimal salario) || salario < 0)
                    {
                        Console.WriteLine("\n[Error]: Salario inválido.");
                        return;
                    }
                    existente.Salario = salario;
                }

                Console.Write($"Teléfono ({existente.Telefono}): ");
                string tel = Console.ReadLine()?.Trim() ?? string.Empty;
                existente.Telefono = string.IsNullOrWhiteSpace(tel) ? existente.Telefono : tel;

                Console.Write($"Correo ({existente.Correo}): ");
                string correo = Console.ReadLine()?.Trim() ?? string.Empty;
                existente.Correo = string.IsNullOrWhiteSpace(correo) ? existente.Correo : correo;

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

            try
            {
                Console.Write("Ingrese el ID del Veterinario a eliminar: ");
                if (!int.TryParse(Console.ReadLine(), out int idVet))
                {
                    Console.WriteLine("\n[Error]: ID inválido.");
                    return;
                }

                bool eliminado = veterinarioDao.Eliminar(idVet);
                Console.WriteLine(eliminado
                    ? "\n¡Veterinario eliminado con éxito!"
                    : "\n[Aviso]: No se encontró ningún veterinario con ese ID.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al eliminar]: {ex.Message}");
            }
        }

        static void MenuDiagnosticos()
        {
            int opcionDiag = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("--- DIAGNÓSTICOS, TRATAMIENTOS Y VACUNAS ---");
                Console.WriteLine("1. Registrar Diagnóstico");
                Console.WriteLine("2. Listar Diagnósticos");
                Console.WriteLine("3. Registrar Inventario / Vacunas");
                Console.WriteLine("4. Consultar Inventario");
                Console.WriteLine("5. Descontar Stock de Inventario");
                Console.WriteLine("6. Volver al Menú Principal");
                Console.Write("\nSeleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcionDiag))
                {
                    Console.WriteLine("\n[Error]: Debe ingresar un número válido.");
                    Console.ReadKey();
                    continue;
                }

                switch (opcionDiag)
                {
                    case 1:
                        RegistrarDiagnosticoConsola();
                        break;
                    case 2:
                        ListarDiagnosticosConsola();
                        break;
                    case 3:
                        RegistrarInventarioConsola();
                        break;
                    case 4:
                        ConsultarInventarioConsola();
                        break;
                    case 5:
                        DescontarStockConsola();
                        break;
                    case 6:
                        return;
                    default:
                        Console.WriteLine("\n[Error]: Opción no válida.");
                        break;
                }

                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();

            } while (opcionDiag != 6);
        }

        private static void RegistrarDiagnosticoConsola()
        {
            Console.Clear();
            Console.WriteLine("==================================================");
            Console.WriteLine("           REGISTRAR NUEVO DIAGNÓSTICO            ");
            Console.WriteLine("==================================================");
            Console.WriteLine("Complete los siguientes datos (siga los ejemplos):\n");

            try
            {
                DiagnosticoDTO diag = new DiagnosticoDTO();

                Console.Write("1. ID del Animal (número entero, ej. 1): ");
                if (!int.TryParse(Console.ReadLine(), out int idAnimal) || idAnimal <= 0)
                {
                    Console.WriteLine("\n[Error]: Debe ingresar un ID de animal válido (mayor a 0).");
                    return;
                }
                diag.IdAnimal = idAnimal;

                Console.Write("2. Tratamiento especial (ej. Control de peso, Calcio extra | Enter = 'Ninguno'): ");
                string tratEspecial = Console.ReadLine()?.Trim() ?? string.Empty;
                diag.TratamientoEspecial = string.IsNullOrWhiteSpace(tratEspecial) ? "Ninguno" : tratEspecial;

                Console.Write("3. Nombre del medicamento (ej. Amoxicilina 500mg, Desparasitante X): ");
                diag.NombreMedicamento = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("4. Control periódico / frecuencia (ej. Cada 8 horas, Mensual, Trimestral, Anual): ");
                diag.ControlPeriodico = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("5. Nombre del tratamiento (ej. Limpieza y Antibiótico, Desparasitación): ");
                diag.NombreTratamiento = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("6. Precio del tratamiento en colones/moneda local (solo número, ej. 25,00 o 15000): ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal precio) || precio < 0)
                {
                    Console.WriteLine("\n[Error]: Precio inválido. Ingrese un valor numérico positivo.");
                    return;
                }
                diag.PrecioTratamiento = precio;

                Console.Write("7. Descripción del tratamiento (ej. Infección leve en oído, Aplicación de dosis): ");
                diag.DescripTratamiento = Console.ReadLine()?.Trim() ?? string.Empty;

                Console.Write("8. Duración del tratamiento en días (número entero, ej. 7, 15): ");
                if (!int.TryParse(Console.ReadLine(), out int duracion) || duracion <= 0)
                {
                    Console.WriteLine("\n[Error]: Duración inválida. Ingrese la cantidad de días (mayor a 0).");
                    return;
                }
                diag.DuracionTratamiento = duracion;

                Console.Write("9. Observaciones (ej. Revisar evolución en 7 días | Enter = 'Sin observaciones'): ");
                string obs = Console.ReadLine()?.Trim() ?? string.Empty;
                diag.Observaciones = string.IsNullOrWhiteSpace(obs) ? "Sin observaciones" : obs;

                diagnosticosDao.RegistrarDiagnostico(diag);
                Console.WriteLine("\n==================================================");
                Console.WriteLine("¡Diagnóstico registrado con éxito en la base de datos!");
                Console.WriteLine("==================================================");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al registrar]: {ex.Message}");
            }
        }

        private static void ListarDiagnosticosConsola()
        {
            Console.Clear();
            Console.WriteLine("======================================================================");
            Console.WriteLine("                 LISTADO DE DIAGNÓSTICOS Y TRATAMIENTOS               ");
            Console.WriteLine("======================================================================");

            try
            {
                List<DiagnosticoDTO> lista = diagnosticosDao.ListarDiagnosticos();
                if (lista.Count == 0)
                {
                    Console.WriteLine("\nNo hay diagnósticos registrados en el sistema.");
                    return;
                }

                Console.WriteLine($"Total de registros encontrados: {lista.Count}\n");

                foreach (var d in lista)
                {
                    Console.WriteLine("----------------------------------------------------------------------");
                    Console.WriteLine($" ID Tratamiento : #{d.IdTratamiento,-6} | ID Animal : {d.IdAnimal}");
                    Console.WriteLine($" Tratamiento    : {d.NombreTratamiento}");
                    Console.WriteLine($" Trat. Especial : {d.TratamientoEspecial}");
                    Console.WriteLine($" Medicamento    : {d.NombreMedicamento}");
                    Console.WriteLine($" Control        : {d.ControlPeriodico,-20} | Duración : {d.DuracionTratamiento} día(s)");
                    Console.WriteLine($" Precio         : {d.PrecioTratamiento:N2}");
                    Console.WriteLine($" Descripción    : {d.DescripTratamiento}");
                    Console.WriteLine($" Observaciones  : {d.Observaciones}");
                }
                Console.WriteLine("----------------------------------------------------------------------");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error al listar]: {ex.Message}");
            }
        }

        private static void RegistrarInventarioConsola()
        {
            Console.Clear();
            Console.WriteLine("--- REGISTRAR INVENTARIO / VACUNA ---");

            try
            {
                InventarioDTO inv = new InventarioDTO();

                Console.Write("ID Medicamento (número): ");
                if (!int.TryParse(Console.ReadLine(), out int idMedicamento))
                {
                    Console.WriteLine("\n[Error]: ID de medicamento inválido.");
                    return;
                }
                inv.IdMedicamento = idMedicamento;

                Console.Write("Cantidad disponible (número): ");
                if (!int.TryParse(Console.ReadLine(), out int cant))
                {
                    Console.WriteLine("\n[Error]: Cantidad inválida.");
                    return;
                }
                inv.CantidadDisponible = cant;

                Console.Write("Fecha vencimiento (YYYY-MM-DD): ");
                if (!DateTime.TryParse(Console.ReadLine(), out DateTime fechaVenc))
                {
                    Console.WriteLine("\n[Error]: Fecha inválida.");
                    return;
                }
                inv.FechaVencimiento = fechaVenc;

                Console.Write("Dosis (número): ");
                if (!int.TryParse(Console.ReadLine(), out int dosis))
                {
                    Console.WriteLine("\n[Error]: Dosis inválida.");
                    return;
                }
                inv.Dosis = dosis;

                inventarioDao.RegistrarInventario(inv);
                Console.WriteLine("\n¡Registro agregado al inventario con éxito!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error]: {ex.Message}");
            }
        }

        private static void ConsultarInventarioConsola()
        {
            Console.Clear();
            Console.WriteLine("--- INVENTARIO DISPONIBLE ---");

            try
            {
                List<InventarioDTO> lista = inventarioDao.ConsultarInventario();
                if (lista.Count == 0)
                {
                    Console.WriteLine("\nNo hay registros en el inventario.");
                    return;
                }

                foreach (var item in lista)
                {
                    Console.WriteLine($"ID Inv: {item.IdInventario} | Med: {item.IdMedicamento} | Stock: {item.CantidadDisponible} | Vence: {item.FechaVencimiento:yyyy-MM-dd} | Dosis: {item.Dosis}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error]: {ex.Message}");
            }
        }

        private static void DescontarStockConsola()
        {
            Console.Clear();
            Console.WriteLine("--- DESCONTAR STOCK DE INVENTARIO ---");

            try
            {
                Console.Write("Ingrese el ID de Inventario (número): ");
                if (!int.TryParse(Console.ReadLine(), out int idInv))
                {
                    Console.WriteLine("\n[Error]: ID de inventario inválido.");
                    return;
                }

                Console.Write("Cantidad a descontar: ");
                if (!int.TryParse(Console.ReadLine(), out int cantidad) || cantidad <= 0)
                {
                    Console.WriteLine("\n[Error]: Cantidad inválida.");
                    return;
                }

                bool descontado = inventarioDao.DescontarStock(idInv, cantidad);
                Console.WriteLine(descontado
                    ? "\n¡Stock actualizado con éxito!"
                    : "\n[Aviso]: No se encontró el registro o no hay suficiente stock disponible.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error]: {ex.Message}");
            }
        }

        static void ProgramarCita()
        {
            Console.Clear();
            Console.WriteLine("--- PROGRAMAR NUEVA CITA MÉDICA ---");

            try
            {
                List<VeterinarioDTO> veterinarios = citasDao.ObtenerVeterinarios();
                if (veterinarios.Count == 0)
                {
                    Console.WriteLine("\n[Advertencia]: No hay veterinarios registrados en la base de datos.");
                    return;
                }

                Console.WriteLine("\n[Doctores Disponibles]:");
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("CÓDIGO\t| NOMBRE\t\t| ESPECIALIDAD");
                Console.WriteLine("--------------------------------------------------");
                foreach (var vet in veterinarios)
                {
                    Console.WriteLine($"{vet.IdCodigoVeterinario}\t| {vet.Nombre}\t| {vet.Especialidad}");
                }
                Console.WriteLine("--------------------------------------------------");

                string codigoVet;
                while (true)
                {
                    Console.Write("\nIngrese el Código del Veterinario (ej. VET-001): ");
                    codigoVet = Console.ReadLine()?.Trim() ?? string.Empty;

                    if (veterinarios.Any(v => v.IdCodigoVeterinario.Equals(codigoVet, StringComparison.OrdinalIgnoreCase)))
                    {
                        codigoVet = veterinarios.First(v => v.IdCodigoVeterinario.Equals(codigoVet, StringComparison.OrdinalIgnoreCase)).IdCodigoVeterinario;
                        break;
                    }

                    Console.WriteLine("\n[Error]: El código ingresado no existe. Intente de nuevo.");
                }

                Console.Write("Ingrese la Fecha de la cita (Formato: YYYY-MM-DD, ej. 2026-11-15): ");
                if (!DateTime.TryParse(Console.ReadLine(), out DateTime fechaCita))
                {
                    Console.WriteLine("\n[Error]: Formato de fecha inválido.");
                    return;
                }

                Console.Write("Ingrese la Hora de la cita (Formato: HH:mm, ej. 14:30): ");
                if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan horaCita))
                {
                    Console.WriteLine("\n[Error]: Formato de hora inválido.");
                    return;
                }

                Console.Write("Ingrese el Motivo de la Consulta: ");
                string motivo = Console.ReadLine() ?? string.Empty;

                var nuevaCita = new CitaMedicaDTO
                {
                    IdCodigoVeterinario = codigoVet,
                    Fecha = fechaCita,
                    Hora = horaCita,
                    MotivoConsulta = motivo,
                    EstadoCita = true
                };

                citasDao.ProgramarCita(nuevaCita);
                Console.WriteLine("\n¡Cita médica programada con éxito en estado [Pendiente]!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error]: {ex.Message}");
            }
        }

        static void ActualizarCita()
        {
            Console.Clear();
            Console.WriteLine("--- ACTUALIZAR CITA MÉDICA ---");

            try
            {
                var citas = citasDao.ListarCitas();
                if (citas.Count == 0)
                {
                    Console.WriteLine("\n[Advertencia]: No hay citas registradas para actualizar.");
                    return;
                }

                Console.WriteLine("\n[Citas Registradas]:");
                Console.WriteLine("--------------------------------------------------------------------------------");
                Console.WriteLine("ID Cita | Dr. Código | Fecha      | Hora     | Motivo             | Estado");
                Console.WriteLine("--------------------------------------------------------------------------------");
                foreach (var c in citas)
                {
                    string estadoTexto = c.EstadoCita ? "Pendiente" : "Terminada";
                    Console.WriteLine($"{c.IdCita,-7} | {c.IdCodigoVeterinario,-10} | {c.Fecha:yyyy-MM-dd} | {c.Hora:hh\\:mm}    | {c.MotivoConsulta,-18} | {estadoTexto}");
                }
                Console.WriteLine("--------------------------------------------------------------------------------");

                Console.Write("\nIngrese el ID de la Cita que desea actualizar: ");
                if (!int.TryParse(Console.ReadLine(), out int idCitaModificar))
                {
                    Console.WriteLine("\n[Error]: ID inválido.");
                    return;
                }

                Console.WriteLine("\n¿Qué desea actualizar?");
                Console.WriteLine("1. Cambiar Estado (0: Terminada, 1: Pendiente)");
                Console.WriteLine("2. Cambiar Motivo de Consulta");
                Console.Write("Seleccione una opción: ");
                string opcionMod = Console.ReadLine() ?? string.Empty;

                bool actualizado;
                if (opcionMod == "1")
                {
                    Console.Write("Ingrese el nuevo estado (0: Terminada, 1: Pendiente): ");
                    if (!int.TryParse(Console.ReadLine(), out int valEstado) || (valEstado != 0 && valEstado != 1))
                    {
                        Console.WriteLine("\n[Error]: Estado inválido.");
                        return;
                    }
                    actualizado = citasDao.ActualizarEstadoCita(idCitaModificar, valEstado == 1);
                }
                else if (opcionMod == "2")
                {
                    Console.Write("Ingrese el nuevo motivo de consulta: ");
                    string nuevoMotivo = Console.ReadLine() ?? string.Empty;
                    actualizado = citasDao.ActualizarMotivoCita(idCitaModificar, nuevoMotivo);
                }
                else
                {
                    Console.WriteLine("\n[Error]: Opción no válida.");
                    return;
                }

                Console.WriteLine(actualizado
                    ? "\n¡Cita actualizada con éxito!"
                    : "\n[Aviso]: No se encontró ninguna cita con ese ID.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error]: {ex.Message}");
            }
        }

        static void MenuConsultarInformacion()
        {
            int opcionConsulta = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("--- MENÚ DE CONSULTAS DE CITAS ---");
                Console.WriteLine("1. Mostrar lista de todas las citas activas");
                Console.WriteLine("2. Consultar citas por Código de Veterinario");
                Console.WriteLine("3. Volver al Menú Principal");
                Console.Write("\nSeleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcionConsulta))
                {
                    Console.WriteLine("\n[Error]: Debe ingresar un número válido.");
                    Console.ReadKey();
                    continue;
                }

                switch (opcionConsulta)
                {
                    case 1:
                        ListarCitasActivas();
                        break;
                    case 2:
                        ConsultarCitasPorVeterinario();
                        break;
                    case 3:
                        return;
                    default:
                        Console.WriteLine("\n[Error]: Opción no válida.");
                        break;
                }

                if (opcionConsulta != 3)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcionConsulta != 3);
        }

        static void ListarCitasActivas()
        {
            Console.Clear();
            Console.WriteLine("--- LISTA DE CITAS ACTIVAS (PENDIENTES) ---");

            try
            {
                var citas = citasDao.ListarCitas(soloActivas: true);
                if (citas.Count == 0)
                {
                    Console.WriteLine("\nNo hay citas activas registradas en este momento.");
                    return;
                }

                Console.WriteLine("--------------------------------------------------------------------------------------------------");
                Console.WriteLine("ID Cita | Dr. Código | Veterinario          | Fecha      | Hora     | Motivo");
                Console.WriteLine("--------------------------------------------------------------------------------------------------");
                foreach (var c in citas)
                {
                    Console.WriteLine($"{c.IdCita,-7} | {c.IdCodigoVeterinario,-10} | {c.NombreVeterinario,-20} | {c.Fecha:yyyy-MM-dd} | {c.Hora:hh\\:mm}    | {c.MotivoConsulta}");
                }
                Console.WriteLine("--------------------------------------------------------------------------------------------------");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error]: {ex.Message}");
            }
        }

        static void ConsultarCitasPorVeterinario()
        {
            Console.Clear();
            Console.WriteLine("--- CONSULTAR CITAS POR CÓDIGO DE VETERINARIO ---");

            try
            {
                var veterinarios = citasDao.ObtenerVeterinarios();
                if (veterinarios.Count == 0)
                {
                    Console.WriteLine("\n[Advertencia]: No hay veterinarios registrados en la base de datos.");
                    return;
                }

                Console.WriteLine("\n[Veterinarios Registrados]:");
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("CÓDIGO\t| NOMBRE\t\t| ESPECIALIDAD");
                Console.WriteLine("--------------------------------------------------");
                foreach (var v in veterinarios)
                {
                    Console.WriteLine($"{v.IdCodigoVeterinario}\t| {v.Nombre}\t| {v.Especialidad}");
                }
                Console.WriteLine("--------------------------------------------------");

                Console.Write("\nIngrese el código del veterinario que desea consultar (ej. VET-001): ");
                string codigoVet = Console.ReadLine()?.Trim() ?? string.Empty;

                var vetEncontrado = veterinarios.FirstOrDefault(v =>
                    v.IdCodigoVeterinario.Equals(codigoVet, StringComparison.OrdinalIgnoreCase));

                if (vetEncontrado == null)
                {
                    Console.WriteLine("\n[Error]: El código ingresado no existe en el sistema.");
                    return;
                }

                var citas = citasDao.ListarCitas(codigoVeterinario: vetEncontrado.IdCodigoVeterinario);
                if (citas.Count == 0)
                {
                    Console.WriteLine($"\nNo se encontraron citas registradas para el veterinario '{vetEncontrado.IdCodigoVeterinario}'.");
                    return;
                }

                Console.WriteLine($"\n[Citas para el Veterinario: {vetEncontrado.IdCodigoVeterinario}]");
                Console.WriteLine("----------------------------------------------------------------------------------");
                Console.WriteLine("ID Cita | Fecha      | Hora     | Motivo                         | Estado");
                Console.WriteLine("----------------------------------------------------------------------------------");
                foreach (var c in citas)
                {
                    string estadoTxt = c.EstadoCita ? "Pendiente" : "Terminada";
                    Console.WriteLine($"{c.IdCita,-7} | {c.Fecha:yyyy-MM-dd} | {c.Hora:hh\\:mm}    | {c.MotivoConsulta,-30} | {estadoTxt}");
                }
                Console.WriteLine("----------------------------------------------------------------------------------");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error]: {ex.Message}");
            }
        }
    }
}