using System;
using System.Drawing;
using System.Windows.Forms;

namespace ProyectoVeterinaria.Forms
{
    partial class FormLineaVenta
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlEncabezadoFactura;
        private Panel pnlTotalesFactura;
        private Label lblTituloFactura;
        private Label lblInfoFactura;
        private Label lblSubtotalValor;
        private Label lblImpuestoValor;
        private Label lblTotalValor;

        private DataGridView dgvLineasVenta;
        private TextBox txtIdVenta;
        private TextBox txtIdAnimal;
        private TextBox txtCantidad;
        private TextBox txtPrecioUnitario;
        private Button btnAgregarLinea;
        private Button btnBuscarVenta;
        private Button btnExportar;
        private Button btnLimpiar;
        private Button btnRegresar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlEncabezadoFactura = new Panel();
            lblTituloFactura = new Label();
            lblInfoFactura = new Label();
            pnlTotalesFactura = new Panel();
            lblSubtotalValor = new Label();
            lblImpuestoValor = new Label();
            lblTotalValor = new Label();
            dgvLineasVenta = new DataGridView();
            txtIdVenta = new TextBox();
            txtIdAnimal = new TextBox();
            txtCantidad = new TextBox();
            txtPrecioUnitario = new TextBox();
            btnAgregarLinea = new Button();
            btnBuscarVenta = new Button();
            btnExportar = new Button();
            btnLimpiar = new Button();
            btnRegresar = new Button();
            pnlEncabezadoFactura.SuspendLayout();
            pnlTotalesFactura.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLineasVenta).BeginInit();
            SuspendLayout();
            // 
            // pnlEncabezadoFactura
            // 
            pnlEncabezadoFactura.BackColor = Color.FromArgb(245, 247, 250);
            pnlEncabezadoFactura.BorderStyle = BorderStyle.FixedSingle;
            pnlEncabezadoFactura.Controls.Add(lblTituloFactura);
            pnlEncabezadoFactura.Controls.Add(lblInfoFactura);
            pnlEncabezadoFactura.Location = new Point(20, 12);
            pnlEncabezadoFactura.Name = "pnlEncabezadoFactura";
            pnlEncabezadoFactura.Size = new Size(640, 52);
            pnlEncabezadoFactura.TabIndex = 0;
            // 
            // lblTituloFactura
            // 
            lblTituloFactura.AutoSize = true;
            lblTituloFactura.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTituloFactura.Location = new Point(3, 8);
            lblTituloFactura.Name = "lblTituloFactura";
            lblTituloFactura.Size = new Size(338, 20);
            lblTituloFactura.TabIndex = 0;
            lblTituloFactura.Text = "FACTURA DE VENTA — CLÍNICA VETERINARIA";
            // 
            // lblInfoFactura
            // 
            lblInfoFactura.AutoSize = true;
            lblInfoFactura.Font = new Font("Segoe UI", 9F);
            lblInfoFactura.Location = new Point(12, 28);
            lblInfoFactura.Name = "lblInfoFactura";
            lblInfoFactura.Size = new Size(175, 15);
            lblInfoFactura.TabIndex = 1;
            lblInfoFactura.Text = "Venta #: ---   |   Fecha: --/--/----";
            // 
            // pnlTotalesFactura
            // 
            pnlTotalesFactura.BackColor = Color.FromArgb(250, 250, 250);
            pnlTotalesFactura.BorderStyle = BorderStyle.FixedSingle;
            pnlTotalesFactura.Controls.Add(lblSubtotalValor);
            pnlTotalesFactura.Controls.Add(lblImpuestoValor);
            pnlTotalesFactura.Controls.Add(lblTotalValor);
            pnlTotalesFactura.Location = new Point(360, 410);
            pnlTotalesFactura.Name = "pnlTotalesFactura";
            pnlTotalesFactura.Size = new Size(300, 86);
            pnlTotalesFactura.TabIndex = 10;
            // 
            // lblSubtotalValor
            // 
            lblSubtotalValor.AutoSize = true;
            lblSubtotalValor.Location = new Point(150, 10);
            lblSubtotalValor.Name = "lblSubtotalValor";
            lblSubtotalValor.Size = new Size(34, 15);
            lblSubtotalValor.TabIndex = 0;
            lblSubtotalValor.Text = "₡0.00";
            // 
            // lblImpuestoValor
            // 
            lblImpuestoValor.AutoSize = true;
            lblImpuestoValor.Location = new Point(150, 32);
            lblImpuestoValor.Name = "lblImpuestoValor";
            lblImpuestoValor.Size = new Size(34, 15);
            lblImpuestoValor.TabIndex = 1;
            lblImpuestoValor.Text = "₡0.00";
            // 
            // lblTotalValor
            // 
            lblTotalValor.AutoSize = true;
            lblTotalValor.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalValor.Location = new Point(150, 56);
            lblTotalValor.Name = "lblTotalValor";
            lblTotalValor.Size = new Size(45, 19);
            lblTotalValor.TabIndex = 2;
            lblTotalValor.Text = "₡0.00";
            // 
            // dgvLineasVenta
            // 
            dgvLineasVenta.Location = new Point(20, 215);
            dgvLineasVenta.Name = "dgvLineasVenta";
            dgvLineasVenta.Size = new Size(640, 185);
            dgvLineasVenta.TabIndex = 8;
            // 
            // txtIdVenta
            // 
            txtIdVenta.Location = new Point(0, 0);
            txtIdVenta.Name = "txtIdVenta";
            txtIdVenta.Size = new Size(100, 23);
            txtIdVenta.TabIndex = 1;
            // 
            // txtIdAnimal
            // 
            txtIdAnimal.Location = new Point(0, 0);
            txtIdAnimal.Name = "txtIdAnimal";
            txtIdAnimal.Size = new Size(100, 23);
            txtIdAnimal.TabIndex = 2;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(0, 0);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(100, 23);
            txtCantidad.TabIndex = 3;
            // 
            // txtPrecioUnitario
            // 
            txtPrecioUnitario.Location = new Point(0, 0);
            txtPrecioUnitario.Name = "txtPrecioUnitario";
            txtPrecioUnitario.Size = new Size(100, 23);
            txtPrecioUnitario.TabIndex = 4;
            // 
            // btnAgregarLinea
            // 
            btnAgregarLinea.Location = new Point(0, 0);
            btnAgregarLinea.Name = "btnAgregarLinea";
            btnAgregarLinea.Size = new Size(75, 23);
            btnAgregarLinea.TabIndex = 5;
            // 
            // btnBuscarVenta
            // 
            btnBuscarVenta.Location = new Point(0, 0);
            btnBuscarVenta.Name = "btnBuscarVenta";
            btnBuscarVenta.Size = new Size(75, 23);
            btnBuscarVenta.TabIndex = 6;
            // 
            // btnExportar
            // 
            btnExportar.Location = new Point(0, 0);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(75, 23);
            btnExportar.TabIndex = 7;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(0, 0);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 8;
            // 
            // btnRegresar
            // 
            btnRegresar.Location = new Point(0, 0);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(75, 23);
            btnRegresar.TabIndex = 9;
            // 
            // FormLineaVenta
            // 
            ClientSize = new Size(680, 512);
            Controls.Add(pnlEncabezadoFactura);
            Controls.Add(txtIdVenta);
            Controls.Add(txtIdAnimal);
            Controls.Add(txtCantidad);
            Controls.Add(txtPrecioUnitario);
            Controls.Add(btnAgregarLinea);
            Controls.Add(btnBuscarVenta);
            Controls.Add(btnExportar);
            Controls.Add(btnLimpiar);
            Controls.Add(btnRegresar);
            Controls.Add(dgvLineasVenta);
            Controls.Add(pnlTotalesFactura);
            Name = "FormLineaVenta";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Línea de Venta / Factura";
            pnlEncabezadoFactura.ResumeLayout(false);
            pnlEncabezadoFactura.PerformLayout();
            pnlTotalesFactura.ResumeLayout(false);
            pnlTotalesFactura.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLineasVenta).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private static Label CrearLabel(string texto, int x, int y)
        {
            return new Label
            {
                Text = texto,
                Location = new Point(x, y),
                AutoSize = true
            };
        }

        private static void ConfigurarTextBox(TextBox tb, int x, int y, int ancho)
        {
            tb.Location = new Point(x, y);
            tb.Size = new Size(ancho, 23);
        }

        private static void ConfigurarBoton(Button btn, string texto, int x, int y, EventHandler onClick)
        {
            btn.Text = texto;
            btn.Location = new Point(x, y);
            btn.Size = new Size(125, 28);
            btn.Click += onClick;
        }
    }
}