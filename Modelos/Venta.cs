using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoVeterinaria.Modelos
{
    internal class Venta
    {
        public string Id { get; set; }
        public string IdcodigoVeterinario { get; set; }
        public string IdCliente { get; set; }
        public DateTime Fecha { get; set; }
        public string MetodoPago { get; set; }
        public float Subtotal { get; set; }
        public float Impuesto { get; set; }
        public float Total { get; set; }

        public void CalcularSubtotal() 
        { 
            Subtotal = 0f; 
        }
        public void CalcularImpuesto()
        {
            Impuesto = Subtotal * 0.13f;
        }
        public void CalcularTotal() { 
            Total = Subtotal + Impuesto;
        }
        public void AplicarDescuento(float p) 
        { 
            Total -= Total * (p / 100); 
        }
        public void MostrarComprasPorCliente() 
        { 
            Console.WriteLine($"Compras del cliente: {IdCliente}"); 
        }
        public void GenerarFactura()
        {
            Console.WriteLine($"Factura generada. Total: ₡{Total}");
        }
        public void RegistrarPago() 
        { 
            Console.WriteLine("Pago registrado.");
        }
    }
}
