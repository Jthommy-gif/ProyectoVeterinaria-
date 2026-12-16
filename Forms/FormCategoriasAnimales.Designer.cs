using System;
using System.Drawing;
using System.Windows.Forms;

namespace ProyectoVeterinaria.Forms
{
    partial class FormCategoriasAnimales
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtNombreCategoria;
        private Button btnRegistrarCategoria;
        private DataGridView dgvCategorias;

        private TextBox txtNombreAnimal;
        private ComboBox cmbEspecie;
        private ComboBox cmbCliente;
        private ComboBox cmbSexo;
        private TextBox txtRaza;
        private TextBox txtColor;
        private TextBox txtEdad;
        private TextBox txtPeso;
        private DateTimePicker dtpFechaNacimiento;
        private CheckBox chkEstadoSalud;
        private Button btnRegistrarAnimal;
        private Button btnActualizarEstadoSalud;
        private Button btnLimpiar;
        private Button btnRegresar;
        private DataGridView dgvAnimales;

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
            txtNombreCategoria = new TextBox();
            btnRegistrarCategoria = new Button();
            dgvCategorias = new DataGridView();

            txtNombreAnimal = new TextBox();
            cmbEspecie = new ComboBox();
            cmbCliente = new ComboBox();
            cmbSexo = new ComboBox();
            txtRaza = new TextBox();
            txtColor = new TextBox();
            txtEdad = new TextBox();
            txtPeso = new TextBox();
            dtpFechaNacimiento = new DateTimePicker();
            chkEstadoSalud = new CheckBox();
            btnRegistrarAnimal = new Button();
            btnActualizarEstadoSalud = new Button();
            btnLimpiar = new Button();
            btnRegresar = new Button();
            dgvAnimales = new DataGridView();

            // Sección Categorías (izquierda)
            Label lblNombreCategoria = CrearLabel("Categoría:", 20, 20);
            ConfigurarTextBox(txtNombreCategoria, 95, 17, 175);
            ConfigurarBoton(btnRegistrarCategoria, "Reg. Categoría", 20, 49, btnRegistrarCategoria_Click);
            btnRegistrarCategoria.Size = new Size(250, 28);

            dgvCategorias.Location = new Point(20, 86);
            dgvCategorias.Size = new Size(250, 340);

            // Sección Animales (derecha)
            Label lblNombreAnimal = CrearLabel("Nombre:", 290, 20);
            Label lblEspecie = CrearLabel("Especie:", 290, 52);
            Label lblCliente = CrearLabel("Dueño:", 290, 84);
            Label lblSexo = CrearLabel("Sexo:", 290, 116);
            Label lblRaza = CrearLabel("Raza:", 290, 148);

            Label lblColor = CrearLabel("Color:", 520, 20);
            Label lblEdad = CrearLabel("Edad:", 520, 52);
            Label lblPeso = CrearLabel("Peso:", 520, 84);
            Label lblFechaNac = CrearLabel("Nacimiento:", 520, 116);

            ConfigurarTextBox(txtNombreAnimal, 360, 17, 145);

            cmbEspecie.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEspecie.Location = new Point(360, 49);
            cmbEspecie.Size = new Size(145, 23);

            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCliente.Location = new Point(360, 81);
            cmbCliente.Size = new Size(145, 23);

            cmbSexo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSexo.Items.AddRange(new object[] { "Macho", "Hembra" });
            cmbSexo.Location = new Point(360, 113);
            cmbSexo.Size = new Size(145, 23);

            ConfigurarTextBox(txtRaza, 360, 145, 145);

            ConfigurarTextBox(txtColor, 600, 17, 140);
            ConfigurarTextBox(txtEdad, 600, 49, 140);
            ConfigurarTextBox(txtPeso, 600, 81, 140);

            dtpFechaNacimiento.Format = DateTimePickerFormat.Short;
            dtpFechaNacimiento.Location = new Point(600, 113);
            dtpFechaNacimiento.Size = new Size(140, 23);

            chkEstadoSalud.Text = "Sano / Estable";
            chkEstadoSalud.Checked = true;
            chkEstadoSalud.Location = new Point(600, 146);
            chkEstadoSalud.AutoSize = true;

            ConfigurarBoton(btnRegistrarAnimal, "Registrar Animal", 760, 17, btnRegistrarAnimal_Click);
            ConfigurarBoton(btnActualizarEstadoSalud, "Act. Salud", 760, 52, btnActualizarEstadoSalud_Click);
            ConfigurarBoton(btnLimpiar, "Limpiar", 760, 87, btnLimpiar_Click);
            ConfigurarBoton(btnRegresar, "Regresar", 760, 122, btnRegresar_Click);

            dgvAnimales.Location = new Point(290, 185);
            dgvAnimales.Size = new Size(580, 241);
            dgvAnimales.CellClick += dgvAnimales_CellClick;

            ClientSize = new Size(890, 445);
            Text = "Categorías y Animales";
            StartPosition = FormStartPosition.CenterScreen;

            Controls.AddRange(new Control[]
            {
                lblNombreCategoria, txtNombreCategoria, btnRegistrarCategoria, dgvCategorias,
                lblNombreAnimal, txtNombreAnimal,
                lblEspecie, cmbEspecie,
                lblCliente, cmbCliente,
                lblSexo, cmbSexo,
                lblRaza, txtRaza,
                lblColor, txtColor,
                lblEdad, txtEdad,
                lblPeso, txtPeso,
                lblFechaNac, dtpFechaNacimiento,
                chkEstadoSalud,
                btnRegistrarAnimal, btnActualizarEstadoSalud, btnLimpiar, btnRegresar,
                dgvAnimales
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