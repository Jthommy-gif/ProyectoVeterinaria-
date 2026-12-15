using System;
using System.Drawing;
using System.Windows.Forms;

namespace ProyectoVeterinaria.Forms
{
    partial class FormDiagnosticos
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgvDiagnosticos;
        private TextBox txtIdAnimal;
        private TextBox txtTratamientoEspecial;
        private TextBox txtNombreMedicamento;
        private TextBox txtControlPeriodico;
        private TextBox txtNombreTratamiento;
        private TextBox txtPrecioTratamiento;
        private TextBox txtDuracionTratamiento;
        private TextBox txtDescripTratamiento;
        private TextBox txtObservaciones;
        private Button btnRegistrar;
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
            dgvDiagnosticos = new DataGridView();
            txtIdAnimal = new TextBox();
            txtTratamientoEspecial = new TextBox();
            txtNombreMedicamento = new TextBox();
            txtControlPeriodico = new TextBox();
            txtNombreTratamiento = new TextBox();
            txtPrecioTratamiento = new TextBox();
            txtDuracionTratamiento = new TextBox();
            txtDescripTratamiento = new TextBox();
            txtObservaciones = new TextBox();
            btnRegistrar = new Button();
            btnLimpiar = new Button();
            btnRegresar = new Button();

            ((System.ComponentModel.ISupportInitialize)dgvDiagnosticos).BeginInit();
            SuspendLayout();

            Label lblIdAnimal = CrearLabel("ID Animal:", 20, 20);
            Label lblNombreTratamiento = CrearLabel("Tratamiento:", 20, 52);
            Label lblNombreMedicamento = CrearLabel("Medicamento:", 20, 84);
            Label lblTratamientoEspecial = CrearLabel("Trat. Especial:", 20, 116);
            Label lblControlPeriodico = CrearLabel("Control:", 20, 148);

            Label lblPrecioTratamiento = CrearLabel("Precio:", 275, 20);
            Label lblDuracionTratamiento = CrearLabel("Duración (días):", 275, 52);
            Label lblDescripTratamiento = CrearLabel("Descripción:", 275, 84);
            Label lblObservaciones = CrearLabel("Observaciones:", 275, 116);

            ConfigurarTextBox(txtIdAnimal, 125, 17, 120, 0);
            ConfigurarTextBox(txtNombreTratamiento, 125, 49, 120, 1);
            ConfigurarTextBox(txtNombreMedicamento, 125, 81, 120, 2);
            ConfigurarTextBox(txtTratamientoEspecial, 125, 113, 120, 3);
            ConfigurarTextBox(txtControlPeriodico, 125, 145, 120, 4);

            ConfigurarTextBox(txtPrecioTratamiento, 385, 17, 210, 5);
            ConfigurarTextBox(txtDuracionTratamiento, 385, 49, 210, 6);
            ConfigurarTextBox(txtDescripTratamiento, 385, 81, 210, 7);
            ConfigurarTextBox(txtObservaciones, 385, 113, 210, 8);

            ConfigurarBoton(btnRegistrar, "Registrar", 625, 17, 9, btnRegistrar_Click);
            ConfigurarBoton(btnLimpiar, "Limpiar", 625, 52, 10, btnLimpiar_Click);
            ConfigurarBoton(btnRegresar, "Regresar", 625, 87, 11, btnRegresar_Click);

            //
            // dgvDiagnosticos
            //
            dgvDiagnosticos.Location = new Point(20, 190);
            dgvDiagnosticos.Name = "dgvDiagnosticos";
            dgvDiagnosticos.Size = new Size(735, 240);
            dgvDiagnosticos.TabIndex = 12;
            dgvDiagnosticos.CellClick += dgvDiagnosticos_CellClick;

            //
            // FormDiagnosticos
            //
            ClientSize = new Size(775, 450);
            Name = "FormDiagnosticos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Diagnósticos y Tratamientos";
            Load += FormDiagnosticos_Load_1;

            Controls.AddRange(new Control[]
            {
                lblIdAnimal, txtIdAnimal,
                lblNombreTratamiento, txtNombreTratamiento,
                lblNombreMedicamento, txtNombreMedicamento,
                lblTratamientoEspecial, txtTratamientoEspecial,
                lblControlPeriodico, txtControlPeriodico,
                lblPrecioTratamiento, txtPrecioTratamiento,
                lblDuracionTratamiento, txtDuracionTratamiento,
                lblDescripTratamiento, txtDescripTratamiento,
                lblObservaciones, txtObservaciones,
                btnRegistrar, btnLimpiar, btnRegresar,
                dgvDiagnosticos
            });

            ((System.ComponentModel.ISupportInitialize)dgvDiagnosticos).EndInit();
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

        private static void ConfigurarTextBox(TextBox tb, int x, int y, int ancho, int tabIndex)
        {
            tb.Location = new Point(x, y);
            tb.Size = new Size(ancho, 23);
            tb.TabIndex = tabIndex;
        }

        private static void ConfigurarBoton(Button btn, string texto, int x, int y, int tabIndex, EventHandler onClick)
        {
            btn.Text = texto;
            btn.Location = new Point(x, y);
            btn.Size = new Size(125, 28);
            btn.TabIndex = tabIndex;
            btn.Click += onClick;
        }
    }
}