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
        private Label lblSubtotalTexto;
        private Label lblImpuestoTexto;
        private Label lblTotalTexto;
        private Label lblSubtotalValor;
        private Label lblImpuestoValor;
        private Label lblTotalValor;

        private Label lblIdVenta;
        private Label lblIdAnimal;
        private Label lblCantidad;
        private Label lblPrecioUnitario;

        private DataGridView dgvLineasVenta;
        private TextBox txtIdVenta;
        private TextBox txtIdAnimal;
        private ComboBox cmbAnimal;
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
            lblSubtotalTexto = new Label();
            lblSubtotalValor = new Label();
            lblImpuestoTexto = new Label();
            lblImpuestoValor = new Label();
            lblTotalTexto = new Label();
            lblTotalValor = new Label();
            lblIdVenta = new Label();
            lblIdAnimal = new Label();
            lblCantidad = new Label();
            lblPrecioUnitario = new Label();
            dgvLineasVenta = new DataGridView();
            txtIdVenta = new TextBox();
            txtIdAnimal = new TextBox();
            cmbAnimal = new ComboBox();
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
            pnlEncabezadoFactura.Size = new Size(640, 54);
            pnlEncabezadoFactura.TabIndex = 0;
            // 
            // lblTituloFactura
            // 
            lblTituloFactura.AutoSize = true;
            lblTituloFactura.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTituloFactura.Location = new Point(12, 6);
            lblTituloFactura.Name = "lblTituloFactura";
            lblTituloFactura.Size = new Size(338, 20);
            lblTituloFactura.TabIndex = 0;
            lblTituloFactura.Text = "FACTURA DE VENTA — CLÍNICA VETERINARIA";
            // 
            // lblInfoFactura
            // 
            lblInfoFactura.AutoSize = true;
            lblInfoFactura.Font = new Font("Segoe UI", 9F);
            lblInfoFactura.Location = new Point(12, 30);
            lblInfoFactura.Name = "lblInfoFactura";
            lblInfoFactura.Size = new Size(175, 15);
            lblInfoFactura.TabIndex = 1;
            lblInfoFactura.Text = "Venta #: ---   |   Fecha: --/--/----";
            // 
            // pnlTotalesFactura
            // 
            pnlTotalesFactura.BackColor = Color.FromArgb(250, 250, 250);
            pnlTotalesFactura.BorderStyle = BorderStyle.FixedSingle;
            pnlTotalesFactura.Controls.Add(lblSubtotalTexto);
            pnlTotalesFactura.Controls.Add(lblSubtotalValor);
            pnlTotalesFactura.Controls.Add(lblImpuestoTexto);
            pnlTotalesFactura.Controls.Add(lblImpuestoValor);
            pnlTotalesFactura.Controls.Add(lblTotalTexto);
            pnlTotalesFactura.Controls.Add(lblTotalValor);
            pnlTotalesFactura.Location = new Point(360, 410);
            pnlTotalesFactura.Name = "pnlTotalesFactura";
            pnlTotalesFactura.Size = new Size(300, 88);
            pnlTotalesFactura.TabIndex = 11;
            // 
            // lblSubtotalTexto
            // 
            lblSubtotalTexto.AutoSize = true;
            lblSubtotalTexto.Location = new Point(14, 12);
            lblSubtotalTexto.Name = "lblSubtotalTexto";
            lblSubtotalTexto.Size = new Size(54, 15);
            lblSubtotalTexto.TabIndex = 0;
            lblSubtotalTexto.Text = "Subtotal:";
            // 
            // lblSubtotalValor
            // 
            lblSubtotalValor.AutoSize = true;
            lblSubtotalValor.Location = new Point(165, 12);
            lblSubtotalValor.Name = "lblSubtotalValor";
            lblSubtotalValor.Size = new Size(34, 15);
            lblSubtotalValor.TabIndex = 1;
            lblSubtotalValor.Text = "₡0.00";
            // 
            // lblImpuestoTexto
            // 
            lblImpuestoTexto.AutoSize = true;
            lblImpuestoTexto.Location = new Point(14, 35);
            lblImpuestoTexto.Name = "lblImpuestoTexto";
            lblImpuestoTexto.Size = new Size(93, 15);
            lblImpuestoTexto.TabIndex = 2;
            lblImpuestoTexto.Text = "Impuesto (13%):";
            // 
            // lblImpuestoValor
            // 
            lblImpuestoValor.AutoSize = true;
            lblImpuestoValor.Location = new Point(165, 35);
            lblImpuestoValor.Name = "lblImpuestoValor";
            lblImpuestoValor.Size = new Size(34, 15);
            lblImpuestoValor.TabIndex = 3;
            lblImpuestoValor.Text = "₡0.00";
            // 
            // lblTotalTexto
            // 
            lblTotalTexto.AutoSize = true;
            lblTotalTexto.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalTexto.Location = new Point(14, 58);
            lblTotalTexto.Name = "lblTotalTexto";
            lblTotalTexto.Size = new Size(46, 19);
            lblTotalTexto.TabIndex = 4;
            lblTotalTexto.Text = "Total:";
            // 
            // lblTotalValor
            // 
            lblTotalValor.AutoSize = true;
            lblTotalValor.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalValor.Location = new Point(165, 58);
            lblTotalValor.Name = "lblTotalValor";
            lblTotalValor.Size = new Size(45, 19);
            lblTotalValor.TabIndex = 5;
            lblTotalValor.Text = "₡0.00";
            // 
            // lblIdVenta
            // 
            lblIdVenta.AutoSize = true;
            lblIdVenta.Location = new Point(20, 80);
            lblIdVenta.Name = "lblIdVenta";
            lblIdVenta.Size = new Size(53, 15);
            lblIdVenta.TabIndex = 1;
            lblIdVenta.Text = "ID Venta:";
            // 
            // lblIdAnimal
            // 
            lblIdAnimal.AutoSize = true;
            lblIdAnimal.Location = new Point(155, 80);
            lblIdAnimal.Name = "lblIdAnimal";
            lblIdAnimal.Size = new Size(62, 15);
            lblIdAnimal.TabIndex = 2;
            lblIdAnimal.Text = "Animal:";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(290, 80);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(58, 15);
            lblCantidad.TabIndex = 3;
            lblCantidad.Text = "Cantidad:";
            // 
            // lblPrecioUnitario
            // 
            lblPrecioUnitario.AutoSize = true;
            lblPrecioUnitario.Location = new Point(425, 80);
            lblPrecioUnitario.Name = "lblPrecioUnitario";
            lblPrecioUnitario.Size = new Size(88, 15);
            lblPrecioUnitario.TabIndex = 4;
            lblPrecioUnitario.Text = "Precio Unitario:";
            // 
            // dgvLineasVenta
            // 
            dgvLineasVenta.Location = new Point(20, 185);
            dgvLineasVenta.Name = "dgvLineasVenta";
            dgvLineasVenta.Size = new Size(640, 210);
            dgvLineasVenta.TabIndex = 10;
            // 
            // txtIdVenta
            // 
            txtIdVenta.Location = new Point(20, 100);
            txtIdVenta.Name = "txtIdVenta";
            txtIdVenta.Size = new Size(120, 23);
            txtIdVenta.TabIndex = 1;
            // 
            // txtIdAnimal
            // 
            txtIdAnimal.Location = new Point(155, 100);
            txtIdAnimal.Name = "txtIdAnimal";
            txtIdAnimal.Size = new Size(120, 23);
            txtIdAnimal.TabIndex = 2;
            txtIdAnimal.Visible = false;
            // 
            // cmbAnimal
            // 
            cmbAnimal.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAnimal.Location = new Point(155, 100);
            cmbAnimal.Name = "cmbAnimal";
            cmbAnimal.Size = new Size(125, 23);
            cmbAnimal.TabIndex = 2;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(290, 100);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(120, 23);
            txtCantidad.TabIndex = 3;
            // 
            // txtPrecioUnitario
            // 
            txtPrecioUnitario.Location = new Point(425, 100);
            txtPrecioUnitario.Name = "txtPrecioUnitario";
            txtPrecioUnitario.Size = new Size(135, 23);
            txtPrecioUnitario.TabIndex = 4;
            // 
            // btnBuscarVenta
            // 
            btnBuscarVenta.Location = new Point(20, 140);
            btnBuscarVenta.Name = "btnBuscarVenta";
            btnBuscarVenta.Size = new Size(115, 30);
            btnBuscarVenta.TabIndex = 5;
            btnBuscarVenta.Text = "Buscar Venta";
            btnBuscarVenta.Click += btnBuscarVenta_Click;
            // 
            // btnAgregarLinea
            // 
            btnAgregarLinea.Location = new Point(145, 140);
            btnAgregarLinea.Name = "btnAgregarLinea";
            btnAgregarLinea.Size = new Size(125, 30);
            btnAgregarLinea.TabIndex = 6;
            btnAgregarLinea.Text = "Agregar Línea";
            btnAgregarLinea.Click += btnAgregarLinea_Click;
            // 
            // btnExportar
            // 
            btnExportar.Location = new Point(280, 140);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(115, 30);
            btnExportar.TabIndex = 7;
            btnExportar.Text = "Exportar PDF";
            btnExportar.Click += btnExportar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(405, 140);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(110, 30);
            btnLimpiar.TabIndex = 8;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnRegresar
            // 
            btnRegresar.Location = new Point(525, 140);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(135, 30);
            btnRegresar.TabIndex = 9;
            btnRegresar.Text = "Regresar";
            btnRegresar.Click += btnRegresar_Click;
            // 
            // FormLineaVenta
            // 
            ClientSize = new Size(680, 512);
            Controls.Add(pnlEncabezadoFactura);
            Controls.Add(lblIdVenta);
            Controls.Add(txtIdVenta);
            Controls.Add(lblIdAnimal);
            Controls.Add(txtIdAnimal);
            Controls.Add(cmbAnimal);
            Controls.Add(lblCantidad);
            Controls.Add(txtCantidad);
            Controls.Add(lblPrecioUnitario);
            Controls.Add(txtPrecioUnitario);
            Controls.Add(btnBuscarVenta);
            Controls.Add(btnAgregarLinea);
            Controls.Add(btnExportar);
            Controls.Add(btnLimpiar);
            Controls.Add(btnRegresar);
            Controls.Add(dgvLineasVenta);
            Controls.Add(pnlTotalesFactura);
            Name = "FormLineaVenta";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Línea de Venta / Factura";
            Load += FormLineaVenta_Load_1;
            pnlEncabezadoFactura.ResumeLayout(false);
            pnlEncabezadoFactura.PerformLayout();
            pnlTotalesFactura.ResumeLayout(false);
            pnlTotalesFactura.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLineasVenta).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}