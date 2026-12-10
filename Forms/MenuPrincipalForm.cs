using System;
using System.Windows.Forms;

namespace ProyectoVeterinaria
{
    public partial class MenuPrincipalForm : Form
    {
        public MenuPrincipalForm()
        {
            InitializeComponent();

            btnCitasMedicas.Click += (_, _) => AbrirModulo("1. Citas Médicas");
            btnDiagnosticos.Click += (_, _) => AbrirModulo("2. Diagnósticos y Tratamientos");
            btnVeterinarios.Click += (_, _) => AbrirModulo("3. Veterinarios");
            btnCategoriasAnimales.Click += (_, _) => AbrirModulo("4. Categorías y Animales");
            btnClientesPropietarios.Click += (_, _) => AbrirModulo("5. Clientes Propietarios");
            btnInventario.Click += (_, _) => AbrirModulo("6. Inventario");
            btnLineaVenta.Click += (_, _) => AbrirModulo("7. Línea de Venta / Factura");
        }

        private void AbrirModulo(string nombreOpcion)
        {
            MessageBox.Show(
                $"Aquí se abrirá el módulo: {nombreOpcion}",
                "Menú Principal",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void BtnSalir_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}