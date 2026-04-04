using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibrarySystem.Forms
{
    public class MainForm : Form
    {
        private Panel sideMenu = null!;
        private Panel mainPanel = null!;
        private Label lblTitle = null!;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Sistema de Gestión de Libros";
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 246, 250);

            // Side Menu
            sideMenu = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = Color.FromArgb(44, 62, 80)
            };

            Label lblLogo = new Label
            {
                Text = " BIBLIOTECA\nCENTRAL",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Top,
                Height = 100,
                TextAlign = ContentAlignment.MiddleCenter
            };
            sideMenu.Controls.Add(lblLogo);

            Button btnUsers = CreateMenuButton("👥 Gestionar Usuarios", 100);
            btnUsers.Click += (s, e) => LoadForm(new UsuarioForm());
            sideMenu.Controls.Add(btnUsers);

            Button btnBooks = CreateMenuButton("📚 Gestionar Libros", 150);
            btnBooks.Click += (s, e) => LoadForm(new LibroForm());
            sideMenu.Controls.Add(btnBooks);

            Button btnLoans = CreateMenuButton("🔄 Préstamos", 200);
            btnLoans.Click += (s, e) => LoadForm(new PrestamoForm());
            sideMenu.Controls.Add(btnLoans);

            // Main Panel
            mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            string imgPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Images\library_background.png");
            if (System.IO.File.Exists(imgPath))
            {
                mainPanel.BackgroundImage = Image.FromFile(imgPath);
                mainPanel.BackgroundImageLayout = ImageLayout.Stretch;
            }

            Panel overlayPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(200, 255, 255, 255) };
            mainPanel.Controls.Add(overlayPanel);

            lblTitle = new Label
            {
                Text = "BIENVENIDO AL SISTEMA DE BIBLIOTECA",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.FromArgb(41, 128, 185),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            overlayPanel.Controls.Add(lblTitle);

            this.Controls.Add(mainPanel);
            this.Controls.Add(sideMenu);
        }

        private Button CreateMenuButton(string text, int y)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(0, y),
                Width = 220,
                Height = 50,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 73, 94);
            return btn;
        }

        private void LoadForm(Form form)
        {
            mainPanel.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            mainPanel.Controls.Add(form);
            form.Show();
        }
    }
}
