using System;
using System.Windows.Forms;

namespace ProyectoVeterinaria.Forms
{
    public partial class FormMenuPrincipal : Form
    {
        public FormMenuPrincipal()
        {
            InitializeComponent();
        }

        private void AbrirModuloEnConstruccion(string nombreModulo)
        {
            MessageBox.Show(
                $"El formulario de '{nombreModulo}' se conectará aquí usando los DAOs y DTOs del proyecto.",
                "Sistema",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            FormClientesPropietarios ventanaClientes = new FormClientesPropietarios();
            ventanaClientes.ShowDialog();
        }

        private void btnCategoriasAnimales_Click(object sender, EventArgs e)
        {
            using var frm = new FormCategoriasAnimales();
            frm.ShowDialog();
        }

        private void btnVeterinarios_Click(object sender, EventArgs e)
        {
           using var frm = new FormVeterinarios();
    frm.ShowDialog();
        }

        private void btnInventario_Click(object sender, EventArgs e)
        {
            using var frm = new FormInventario();
            frm.ShowDialog();
        }

        private void btnCitasMedicas_Click(object sender, EventArgs e)
        {
            using var frm = new FormCitasMedicas();
            frm.ShowDialog();
        }

        private void btnDiagnosticos_Click(object sender, EventArgs e)
        {
            
                using FormDiagnosticos ventanaDiagnosticos = new FormDiagnosticos();
                ventanaDiagnosticos.ShowDialog();
            
        }

        private void btnLineaVenta_Click(object sender, EventArgs e)
        {
            using FormLineaVenta ventanaLineaVenta = new FormLineaVenta();
            ventanaLineaVenta.ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
