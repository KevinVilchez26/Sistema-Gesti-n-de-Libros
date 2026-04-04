using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace LibrarySystem.Forms
{
    public class UsuarioForm : Form
    {
        private DataGridView dgvUsuarios = null!;
        private TextBox txtNombre = null!;
        private TextBox txtTelefono = null!;
        private TextBox txtDireccion = null!;
        private Button btnGuardar = null!;
        private Button btnActualizar = null!;
        private Button btnEliminar = null!;
        private int selectedId = 0;

        public UsuarioForm()
        {
            InitializeComponent();
            CargarUsuarios();
        }

        private void InitializeComponent()
        {
            this.BackColor = Color.White;
            this.Size = new Size(820, 600);
            this.StartPosition = FormStartPosition.CenterParent;

            // Load background image
            string imgPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Images\library_background.png");
            if (File.Exists(imgPath))
            {
                this.BackgroundImage = Image.FromFile(imgPath);
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }

            Panel overlayPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(220, 255, 255, 255) };
            this.Controls.Add(overlayPanel);

            Label lblTitle = new Label { Text = "Gestión de Usuarios", Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Color.FromArgb(41, 128, 185), AutoSize = true, Location = new Point(20, 20), BackColor = Color.Transparent };
            overlayPanel.Controls.Add(lblTitle);

            // Inputs
            int yPoints = 80;
            Label lblNombre = new Label { Text = "Nombre:", Location = new Point(20, yPoints), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.Transparent };
            txtNombre = new TextBox { Location = new Point(100, yPoints), Width = 200, Font = new Font("Segoe UI", 10) };

            Label lblTelefono = new Label { Text = "Teléfono:", Location = new Point(320, yPoints), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.Transparent };
            txtTelefono = new TextBox { Location = new Point(390, yPoints), Width = 150, Font = new Font("Segoe UI", 10) };

            Label lblDireccion = new Label { Text = "Dirección:", Location = new Point(20, yPoints + 40), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.Transparent };
            txtDireccion = new TextBox { Location = new Point(100, yPoints + 40), Width = 440, Font = new Font("Segoe UI", 10) };

            btnGuardar = new Button { Text = "Guardar", Location = new Point(560, yPoints), Width = 110, Height = 32, BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += BtnGuardar_Click;

            btnActualizar = new Button { Text = "Actualizar", Location = new Point(680, yPoints), Width = 110, Height = 32, BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand, Enabled = false };
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.Click += BtnActualizar_Click;

            btnEliminar = new Button { Text = "Eliminar", Location = new Point(560, yPoints + 40), Width = 110, Height = 32, BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand, Enabled = false };
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.Click += BtnEliminar_Click;

            overlayPanel.Controls.Add(lblNombre); overlayPanel.Controls.Add(txtNombre);
            overlayPanel.Controls.Add(lblTelefono); overlayPanel.Controls.Add(txtTelefono);
            overlayPanel.Controls.Add(lblDireccion); overlayPanel.Controls.Add(txtDireccion);
            overlayPanel.Controls.Add(btnGuardar);
            overlayPanel.Controls.Add(btnActualizar);
            overlayPanel.Controls.Add(btnEliminar);

            // Grid
            dgvUsuarios = new DataGridView
            {
                Location = new Point(20, 180),
                Width = 770,
                Height = 350,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 10)
            };
            dgvUsuarios.EnableHeadersVisualStyles = false;
            dgvUsuarios.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 128, 185);
            dgvUsuarios.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsuarios.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvUsuarios.CellClick += DgvUsuarios_CellClick;

            overlayPanel.Controls.Add(dgvUsuarios);
        }

        private void DgvUsuarios_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvUsuarios.Rows[e.RowIndex];
                selectedId = Convert.ToInt32(row.Cells["Id"].Value);
                txtNombre.Text = row.Cells["Nombre"].Value.ToString();
                txtTelefono.Text = row.Cells["Teléfono"].Value.ToString();
                txtDireccion.Text = row.Cells["Dirección"].Value.ToString();

                btnGuardar.Enabled = false;
                btnActualizar.Enabled = true;
                btnEliminar.Enabled = true;
            }
        }

        private void LimpiarCampos()
        {
            selectedId = 0;
            txtNombre.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
            btnGuardar.Enabled = true;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
            dgvUsuarios.ClearSelection();
        }

        private void CargarUsuarios()
        {
            try
            {
                string query = "SELECT Id, Nombre, Telefono as Teléfono, Direccion as Dirección, FechaRegistro FROM Usuarios";
                dgvUsuarios.DataSource = DataAccess.ExecuteQuery(query);
                LimpiarCampos();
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
                CargarUsuarios();
            }
            catch (Exception ex) { MessageBox.Show("Error guardando usuario: " + ex.Message); }
        }

        private void BtnActualizar_Click(object? sender, EventArgs e)
        {
            if (selectedId == 0) return;

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio");
                return;
            }

            try
            {
                string query = "UPDATE Usuarios SET Nombre = @Nombre, Telefono = @Telefono, Direccion = @Direccion WHERE Id = @Id";
                SqlParameter[] parameters = {
                    new SqlParameter("@Id", selectedId),
                    new SqlParameter("@Nombre", txtNombre.Text),
                    new SqlParameter("@Telefono", (object?)txtTelefono.Text ?? DBNull.Value),
                    new SqlParameter("@Direccion", (object?)txtDireccion.Text ?? DBNull.Value)
                };

                DataAccess.ExecuteNonQuery(query, parameters);
                MessageBox.Show("Usuario actualizado exitosamente.");
                CargarUsuarios();
            }
            catch (Exception ex) { MessageBox.Show("Error actualizando usuario: " + ex.Message); }
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (selectedId == 0) return;

            DialogResult result = MessageBox.Show("¿Está seguro que desea eliminar este usuario?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                try
                {
                    string query = "DELETE FROM Usuarios WHERE Id = @Id";
                    SqlParameter[] parameters = { new SqlParameter("@Id", selectedId) };

                    DataAccess.ExecuteNonQuery(query, parameters);
                    MessageBox.Show("Usuario eliminado exitosamente.");
                    CargarUsuarios();
                }
                catch (Exception ex) { MessageBox.Show("Error eliminando usuario (podría tener préstamos activos).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }
    }
}

