#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace ProyectoVeterinaria
{
    partial class MenuPrincipalForm
    {
        private System.ComponentModel.IContainer? components = null;
        private Panel pnlEncabezado = null!;
        private Label lblTitulo = null!;
        private Button btnCitasMedicas = null!;
        private Button btnDiagnosticos = null!;
        private Button btnVeterinarios = null!;
        private Button btnCategoriasAnimales = null!;
        private Button btnClientesPropietarios = null!;
        private Button btnInventario = null!;
        private Button btnLineaVenta = null!;
        private Button btnSalir = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            btnCitasMedicas = new Button();
            btnDiagnosticos = new Button();
            btnVeterinarios = new Button();
            btnCategoriasAnimales = new Button();
            btnClientesPropietarios = new Button();
            btnInventario = new Button();
            btnLineaVenta = new Button();
            btnSalir = new Button();

            pnlEncabezado.SuspendLayout();
            SuspendLayout();

            // pnlEncabezado
            pnlEncabezado.BackColor = Color.FromArgb(30, 64, 110);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Height = 64;

            // lblTitulo
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Text = "SISTEMA CLÍNICA VETERINARIA - MENÚ";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;

            int anchoBoton = 340;
            int altoBoton = 42;
            int separacion = 10;
            int inicioY = 82;
            int izquierda = 40;

            ConfigurarBoton(btnCitasMedicas, "1. Citas Médicas", inicioY + (altoBoton + separacion) * 0, izquierda, anchoBoton, altoBoton);
            ConfigurarBoton(btnDiagnosticos, "2. Diagnósticos y Tratamientos", inicioY + (altoBoton + separacion) * 1, izquierda, anchoBoton, altoBoton);
            ConfigurarBoton(btnVeterinarios, "3. Veterinarios", inicioY + (altoBoton + separacion) * 2, izquierda, anchoBoton, altoBoton);
            ConfigurarBoton(btnCategoriasAnimales, "4. Categorías y Animales", inicioY + (altoBoton + separacion) * 3, izquierda, anchoBoton, altoBoton);
            ConfigurarBoton(btnClientesPropietarios, "5. Clientes Propietarios", inicioY + (altoBoton + separacion) * 4, izquierda, anchoBoton, altoBoton);
            ConfigurarBoton(btnInventario, "6. Inventario", inicioY + (altoBoton + separacion) * 5, izquierda, anchoBoton, altoBoton);
            ConfigurarBoton(btnLineaVenta, "7. Línea de Venta / Factura", inicioY + (altoBoton + separacion) * 6, izquierda, anchoBoton, altoBoton);

            // btnSalir
            btnSalir.BackColor = Color.FromArgb(175, 45, 45);
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.Font = new System.Drawing.Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnSalir.ForeColor = Color.White;
            btnSalir.Location = new Point(izquierda, inicioY + (altoBoton + separacion) * 7);
            btnSalir.Size = new Size(anchoBoton, altoBoton);
            btnSalir.Text = "8. Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += BtnSalir_Click;

            // MenuPrincipalForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(420, 520);
            Controls.Add(pnlEncabezado);
            Controls.Add(btnCitasMedicas);
            Controls.Add(btnDiagnosticos);
            Controls.Add(btnVeterinarios);
            Controls.Add(btnCategoriasAnimales);
            Controls.Add(btnClientesPropietarios);
            Controls.Add(btnInventario);
            Controls.Add(btnLineaVenta);
            Controls.Add(btnSalir);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MenuPrincipalForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema Clínica Veterinaria";

            pnlEncabezado.ResumeLayout(false);
            ResumeLayout(false);
        }

        private void ConfigurarBoton(Button btn, string texto, int top, int left, int width, int height)
        {
            btn.BackColor = Color.White;
            btn.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 220);
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new System.Drawing.Font("Segoe UI", 10.5F, FontStyle.Regular);
            btn.ForeColor = Color.FromArgb(30, 35, 45);
            btn.Location = new Point(left, top);
            btn.Size = new Size(width, height);
            btn.Text = texto;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(14, 0, 0, 0);
            btn.UseVisualStyleBackColor = false;
        }
    }
}