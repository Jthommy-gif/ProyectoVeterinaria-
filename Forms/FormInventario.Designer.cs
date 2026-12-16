using System;
using System.Drawing;
using System.Windows.Forms;

namespace ProyectoVeterinaria.Forms
{
    partial class FormInventario
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgvInventario;
        private TextBox txtIdMedicamento;
        private TextBox txtNombreMedicamento;
        private TextBox txtLaboratorio;
        private TextBox txtCantidad;
        private TextBox txtDosis;
        private DateTimePicker dtpFechaVencimiento;
        private TextBox txtCantidadSalida;
        private Button btnRegistrar;
        private Button btnActualizarCantidad;
        private Button btnRegistrarSalida;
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
            dgvInventario = new DataGridView();
            txtIdMedicamento = new TextBox();
            txtNombreMedicamento = new TextBox();
            txtLaboratorio = new TextBox();
            txtCantidad = new TextBox();
            txtDosis = new TextBox();
            dtpFechaVencimiento = new DateTimePicker();
            txtCantidadSalida = new TextBox();
            btnRegistrar = new Button();
            btnActualizarCantidad = new Button();
            btnRegistrarSalida = new Button();
            btnLimpiar = new Button();
            btnRegresar = new Button();

            Label lblIdMedicamento = CrearLabel("ID Med. (0=Auto):", 20, 20);
            Label lblNombreMedicamento = CrearLabel("Medicamento:", 20, 52);
            Label lblLaboratorio = CrearLabel("Laboratorio:", 20, 84);
            Label lblFechaVencimiento = CrearLabel("Vencimiento:", 20, 116);

            Label lblCantidad = CrearLabel("Cant. Disp.:", 320, 20);
            Label lblDosis = CrearLabel("Dosis:", 320, 52);
            Label lblSalida = CrearLabel("Cant. Salida:", 320, 84);

            ConfigurarTextBox(txtIdMedicamento, 140, 17, 150);
            txtIdMedicamento.Text = "0";
            ConfigurarTextBox(txtNombreMedicamento, 140, 49, 150);
            ConfigurarTextBox(txtLaboratorio, 140, 81, 150);

            dtpFechaVencimiento.Format = DateTimePickerFormat.Short;
            dtpFechaVencimiento.Location = new Point(140, 113);
            dtpFechaVencimiento.Size = new Size(150, 23);

            ConfigurarTextBox(txtCantidad, 420, 17, 160);
            ConfigurarTextBox(txtDosis, 420, 49, 160);
            ConfigurarTextBox(txtCantidadSalida, 420, 81, 160);

            ConfigurarBoton(btnRegistrar, "Registrar", 610, 17, btnRegistrar_Click);
            ConfigurarBoton(btnActualizarCantidad, "Act. Cantidad", 610, 52, btnActualizarCantidad_Click);
            ConfigurarBoton(btnRegistrarSalida, "Reg. Salida", 610, 87, btnRegistrarSalida_Click);
            ConfigurarBoton(btnLimpiar, "Limpiar", 610, 122, btnLimpiar_Click);
            ConfigurarBoton(btnRegresar, "Regresar", 610, 157, btnRegresar_Click);

            dgvInventario.Location = new Point(20, 195);
            dgvInventario.Size = new Size(700, 230);
            dgvInventario.TabIndex = 13;
            dgvInventario.CellClick += dgvInventario_CellClick;

            ClientSize = new Size(740, 445);
            Text = "Inventario de Medicamentos";
            StartPosition = FormStartPosition.CenterScreen;

            Controls.AddRange(new Control[]
            {
                lblIdMedicamento, txtIdMedicamento,
                lblNombreMedicamento, txtNombreMedicamento,
                lblLaboratorio, txtLaboratorio,
                lblFechaVencimiento, dtpFechaVencimiento,
                lblCantidad, txtCantidad,
                lblDosis, txtDosis,
                lblSalida, txtCantidadSalida,
                btnRegistrar, btnActualizarCantidad, btnRegistrarSalida, btnLimpiar, btnRegresar,
                dgvInventario
            });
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
            btn.Size = new Size(110, 28);
            btn.Click += onClick;
        }
    }
}