namespace ProyectoVeterinaria.Forms
{
    partial class FormMenuPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblBase = new Label();
            lblClinica = new Label();
            btnClientes = new Button();
            btnCategoriasAnimales = new Button();
            btnVeterinarios = new Button();
            btnInventario = new Button();
            btnCitasMedicas = new Button();
            btnDiagnosticos = new Button();
            btnLineaVenta = new Button();
            btnSalir = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.Location = new Point(215, 22);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(370, 25);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "SISTEMA CLÍNICA VETERINARIA";
            // 
            // lblBase
            // 
            lblBase.AutoSize = true;
            lblBase.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBase.Location = new Point(65, 72);
            lblBase.Name = "lblBase";
            lblBase.Size = new Size(146, 19);
            lblBase.TabIndex = 1;
            lblBase.Text = "1. REGISTRO BASE";
            // 
            // lblClinica
            // 
            lblClinica.AutoSize = true;
            lblClinica.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblClinica.Location = new Point(425, 72);
            lblClinica.Name = "lblClinica";
            lblClinica.Size = new Size(242, 19);
            lblClinica.TabIndex = 2;
            lblClinica.Text = "2. ATENCIÓN Y FACTURACIÓN";
            // 
            // btnClientes
            // 
            btnClientes.Location = new Point(65, 105);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(270, 48);
            btnClientes.TabIndex = 3;
            btnClientes.Text = "Clientes Propietarios";
            btnClientes.UseVisualStyleBackColor = true;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnCategoriasAnimales
            // 
            btnCategoriasAnimales.Location = new Point(65, 165);
            btnCategoriasAnimales.Name = "btnCategoriasAnimales";
            btnCategoriasAnimales.Size = new Size(270, 48);
            btnCategoriasAnimales.TabIndex = 4;
            btnCategoriasAnimales.Text = "Categorías y Animales";
            btnCategoriasAnimales.UseVisualStyleBackColor = true;
            btnCategoriasAnimales.Click += btnCategoriasAnimales_Click;
            // 
            // btnVeterinarios
            // 
            btnVeterinarios.Location = new Point(65, 225);
            btnVeterinarios.Name = "btnVeterinarios";
            btnVeterinarios.Size = new Size(270, 48);
            btnVeterinarios.TabIndex = 5;
            btnVeterinarios.Text = "Veterinarios";
            btnVeterinarios.UseVisualStyleBackColor = true;
            btnVeterinarios.Click += btnVeterinarios_Click;
            // 
            // btnInventario
            // 
            btnInventario.Location = new Point(65, 285);
            btnInventario.Name = "btnInventario";
            btnInventario.Size = new Size(270, 48);
            btnInventario.TabIndex = 6;
            btnInventario.Text = "Inventario de Medicamentos";
            btnInventario.UseVisualStyleBackColor = true;
            btnInventario.Click += btnInventario_Click;
            // 
            // btnCitasMedicas
            // 
            btnCitasMedicas.Location = new Point(425, 105);
            btnCitasMedicas.Name = "btnCitasMedicas";
            btnCitasMedicas.Size = new Size(270, 48);
            btnCitasMedicas.TabIndex = 7;
            btnCitasMedicas.Text = "Citas Médicas";
            btnCitasMedicas.UseVisualStyleBackColor = true;
            btnCitasMedicas.Click += btnCitasMedicas_Click;
            // 
            // btnDiagnosticos
            // 
            btnDiagnosticos.Location = new Point(425, 165);
            btnDiagnosticos.Name = "btnDiagnosticos";
            btnDiagnosticos.Size = new Size(270, 48);
            btnDiagnosticos.TabIndex = 8;
            btnDiagnosticos.Text = "Diagnósticos y Tratamientos";
            btnDiagnosticos.UseVisualStyleBackColor = true;
            btnDiagnosticos.Click += btnDiagnosticos_Click;
            // 
            // btnLineaVenta
            // 
            btnLineaVenta.Location = new Point(425, 225);
            btnLineaVenta.Name = "btnLineaVenta";
            btnLineaVenta.Size = new Size(270, 48);
            btnLineaVenta.TabIndex = 9;
            btnLineaVenta.Text = "Línea de Venta / Factura";
            btnLineaVenta.UseVisualStyleBackColor = true;
            btnLineaVenta.Click += btnLineaVenta_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(602, 375);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(93, 45);
            btnSalir.TabIndex = 10;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // FormMenuPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSalir);
            Controls.Add(btnLineaVenta);
            Controls.Add(btnDiagnosticos);
            Controls.Add(btnCitasMedicas);
            Controls.Add(btnInventario);
            Controls.Add(btnVeterinarios);
            Controls.Add(btnCategoriasAnimales);
            Controls.Add(btnClientes);
            Controls.Add(lblClinica);
            Controls.Add(lblBase);
            Controls.Add(lblTitulo);
            Name = "FormMenuPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Menú Principal - Clínica Veterinaria";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblBase;
        private Label lblClinica;
        private Button btnClientes;
        private Button btnCategoriasAnimales;
        private Button btnVeterinarios;
        private Button btnInventario;
        private Button btnCitasMedicas;
        private Button btnDiagnosticos;
        private Button btnLineaVenta;
        private Button btnSalir;
    }
}