namespace ProyectoVeterinaria.Forms
{
    partial class FormClientesPropietarios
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
            lblIdentificacion = new Label();
            txtIdentificacion = new TextBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            lblCorreo = new Label();
            txtCorreo = new TextBox();
            lblDireccion = new Label();
            txtDireccion = new TextBox();
            dgvClientes = new DataGridView();
            btnRegistrar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            btnRegresar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();
            // 
            // lblIdentificacion
            // 
            lblIdentificacion.AutoSize = true;
            lblIdentificacion.Location = new Point(24, 20);
            lblIdentificacion.Name = "lblIdentificacion";
            lblIdentificacion.Size = new Size(88, 15);
            lblIdentificacion.TabIndex = 0;
            lblIdentificacion.Text = "Identificación";
            // 
            // txtIdentificacion
            // 
            txtIdentificacion.Location = new Point(24, 38);
            txtIdentificacion.Name = "txtIdentificacion";
            txtIdentificacion.Size = new Size(125, 23);
            txtIdentificacion.TabIndex = 1;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(161, 20);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(54, 15);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(161, 38);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(155, 23);
            txtNombre.TabIndex = 3;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(328, 20);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(56, 15);
            lblTelefono.TabIndex = 4;
            lblTelefono.Text = "Teléfono";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(328, 38);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(115, 23);
            txtTelefono.TabIndex = 5;
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(455, 20);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(44, 15);
            lblCorreo.TabIndex = 6;
            lblCorreo.Text = "Correo";
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(455, 38);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(155, 23);
            txtCorreo.TabIndex = 7;
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(622, 20);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(57, 15);
            lblDireccion.TabIndex = 8;
            lblDireccion.Text = "Dirección";
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(622, 38);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(154, 23);
            txtDireccion.TabIndex = 9;
            // 
            // dgvClientes
            // 
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new Point(24, 78);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.ReadOnly = true;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.Size = new Size(612, 275);
            dgvClientes.TabIndex = 10;
            dgvClientes.CellClick += dgvClientes_CellClick;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(24, 372);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(115, 52);
            btnRegistrar.TabIndex = 11;
            btnRegistrar.Text = "Agregar nuevo registro";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(155, 372);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(115, 52);
            btnEditar.TabIndex = 12;
            btnEditar.Text = "Actualizar registro";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(286, 372);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(115, 52);
            btnEliminar.TabIndex = 13;
            btnEliminar.Text = "Eliminar registro";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(655, 96);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(121, 44);
            btnLimpiar.TabIndex = 14;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnRegresar
            // 
            btnRegresar.Location = new Point(655, 372);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(121, 52);
            btnRegresar.TabIndex = 15;
            btnRegresar.Text = "Regresar";
            btnRegresar.UseVisualStyleBackColor = true;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // FormClientesPropietarios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRegresar);
            Controls.Add(btnLimpiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnRegistrar);
            Controls.Add(dgvClientes);
            Controls.Add(txtDireccion);
            Controls.Add(lblDireccion);
            Controls.Add(txtCorreo);
            lblCorreo.BringToFront();
            Controls.Add(lblCorreo);
            Controls.Add(txtTelefono);
            Controls.Add(lblTelefono);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(txtIdentificacion);
            Controls.Add(lblIdentificacion);
            Name = "FormClientesPropietarios";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Clientes Propietarios";
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblIdentificacion;
        private TextBox txtIdentificacion;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblTelefono;
        private TextBox txtTelefono;
        private Label lblCorreo;
        private TextBox txtCorreo;
        private Label lblDireccion;
        private TextBox txtDireccion;
        private DataGridView dgvClientes;
        private Button btnRegistrar;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private Button btnRegresar;
    }
}