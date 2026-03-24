using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibrarySystem.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtUsername = null!;
        private Button btnLogin = null!;
        private Label lblTitle = null!;

        public LoginForm()
        {
            InitializeComponent();
            txtUsername.Text = Environment.UserName; // Windows Authentication
        }

        private void InitializeComponent()
        {
            this.Text = "Login - Sistema de Gestión de Libros";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            lblTitle = new Label
            {
                Text = "Autenticación de Windows",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(41, 128, 185),
                AutoSize = true,
                Location = new Point(50, 40)
            };

            Label lblUser = new Label
            {
                Text = "Usuario Actual (Windows):",
                Font = new Font("Segoe UI", 10),
                Location = new Point(50, 100),
                AutoSize = true
            };

            txtUsername = new TextBox
            {
                Location = new Point(50, 130),
                Width = 280,
                Font = new Font("Segoe UI", 12),
                ReadOnly = true,
                BackColor = Color.FromArgb(240, 240, 240)
            };

            btnLogin = new Button
            {
                Text = "INICIAR SESIÓN",
                Location = new Point(50, 180),
                Width = 280,
                Height = 40,
                BackColor = Color.FromArgb(41, 128, 185),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUser);
            this.Controls.Add(txtUsername);
            this.Controls.Add(btnLogin);
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            try
            {
                // Test DB Connection
                DataAccess.GetConnection().Dispose(); 

                MainForm mainForm = new MainForm();
                this.Hide();
                mainForm.ShowDialog();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error conectando a la base de datos. Verifica que SQL Server esté corriendo y la cadena de conexión sea correcta.\n\n" + ex.Message, 
                    "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
