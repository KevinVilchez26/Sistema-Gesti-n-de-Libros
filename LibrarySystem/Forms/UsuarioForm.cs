using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LibrarySystem.Forms
{
    public class UsuarioForm : Form
    {
        private DataGridView dgvUsuarios = null!;
        private TextBox txtNombre = null!;
        private TextBox txtTelefono = null!;
        private TextBox txtDireccion = null!;

        public UsuarioForm()
        {
            InitializeComponent();
            CargarUsuarios();
        }

        private void InitializeComponent()
        {
            this.BackColor = Color.White;

            Label lblTitle = new Label { Text = "Gestión de Usuarios", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.FromArgb(41, 128, 185), AutoSize = true, Location = new Point(20, 20) };
            this.Controls.Add(lblTitle);

            // Inputs
            int yPoints = 70;
            Label lblNombre = new Label { Text = "Nombre:", Location = new Point(20, yPoints), AutoSize = true };
            txtNombre = new TextBox { Location = new Point(100, yPoints), Width = 200 };

            Label lblTelefono = new Label { Text = "Teléfono:", Location = new Point(320, yPoints), AutoSize = true };
            txtTelefono = new TextBox { Location = new Point(390, yPoints), Width = 150 };

            Label lblDireccion = new Label { Text = "Dirección:", Location = new Point(20, yPoints + 40), AutoSize = true };
            txtDireccion = new TextBox { Location = new Point(100, yPoints + 40), Width = 440 };

            Button btnGuardar = new Button { Text = "Guardar Usuario", Location = new Point(560, yPoints + 35), Width = 150, Height = 30, BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += BtnGuardar_Click;

            this.Controls.Add(lblNombre); this.Controls.Add(txtNombre);
            this.Controls.Add(lblTelefono); this.Controls.Add(txtTelefono);
            this.Controls.Add(lblDireccion); this.Controls.Add(txtDireccion);
            this.Controls.Add(btnGuardar);

            // Grid
            dgvUsuarios = new DataGridView
            {
                Location = new Point(20, 160),
                Width = 700,
                Height = 350,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None
            };
            this.Controls.Add(dgvUsuarios);
        }

        private void CargarUsuarios()
        {
            try
            {
                string query = "SELECT Id, Nombre, Telefono as Teléfono, Direccion as Dirección, FechaRegistro FROM Usuarios";
                dgvUsuarios.DataSource = DataAccess.ExecuteQuery(query);
            }
            catch (Exception ex) { MessageBox.Show("Error cargando usuarios: " + ex.Message); }
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio");
                return;
            }

            try
            {
                string query = "INSERT INTO Usuarios (Nombre, Telefono, Direccion) VALUES (@Nombre, @Telefono, @Direccion)";
                SqlParameter[] parameters = {
                    new SqlParameter("@Nombre", txtNombre.Text),
                    new SqlParameter("@Telefono", (object?)txtTelefono.Text ?? DBNull.Value),
                    new SqlParameter("@Direccion", (object?)txtDireccion.Text ?? DBNull.Value)
                };

                DataAccess.ExecuteNonQuery(query, parameters);
                MessageBox.Show("Usuario guardado exitosamente.");
                txtNombre.Clear(); txtTelefono.Clear(); txtDireccion.Clear();
                CargarUsuarios();
            }
            catch (Exception ex) { MessageBox.Show("Error guardando usuario: " + ex.Message); }
        }
    }
}
