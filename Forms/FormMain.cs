using System;
using System.Drawing;
using System.Windows.Forms;
using SiPustakkkkkaaaaaaaa.Helpers;
using SiPustakkkkkaaaaaaaa.Forms;

namespace SiPustakkkkkaaaaaaaa.Forms
{
    public partial class FormMain : Form
    {
        Panel sidebar = new Panel();
        Panel topbar = new Panel();
        Panel content = new Panel();

        Label lblTitle = new Label();
        Button btnToggle = new Button();

        bool isCollapsed = false;

        public FormMain()
        {
            this.Text = "SiPustaka";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(245, 247, 250);

            InitSidebar();
            InitTopbar();
            InitContent();

            LoadPage(new PageDashboard(), "Dashboard");
        }

        void InitSidebar()
        {
            sidebar.Width = 220;
            sidebar.Dock = DockStyle.Left;
            sidebar.BackColor = Color.FromArgb(30, 30, 60);

            sidebar.Controls.Add(new Label()
            {
                Text = "📚 SiPustaka",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true,
                Name = "lblLogo"
            });

            AddMenu("Dashboard", 80, () => LoadPage(new PageDashboard(), "Dashboard"));
            AddMenu("Buku", 130, () => LoadPage(new PageBuku(), "Buku"));
            AddMenu("Kategori", 180, () => LoadPage(new PageKategori(), "Kategori"));
            AddMenu("Anggota", 230, () => LoadPage(new PageAnggota(), "Anggota"));
            AddMenu("Peminjaman", 280, () => LoadPage(new PagePeminjaman(), "Peminjaman"));

            Controls.Add(sidebar);
        }

        void AddMenu(string text, int top, Action click)
        {
            RippleButton btn = new RippleButton();
            btn.Text = text;
            btn.Size = new Size(180, 40);
            btn.Location = new Point(20, top);
            btn.BackColor = Color.FromArgb(30, 30, 60);
            btn.ForeColor = Color.White;

            btn.Click += (s, e) => click();

            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(50, 50, 90);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.FromArgb(30, 30, 60);

            sidebar.Controls.Add(btn);
        }

        void InitTopbar()
        {
            topbar.Height = 60;
            topbar.Dock = DockStyle.Top;
            topbar.BackColor = Color.White;

            // 🔥 BUTTON TOGGLE
            btnToggle.Text = "☰";
            btnToggle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            btnToggle.Size = new Size(40, 40);
            btnToggle.Location = new Point(10, 10);
            btnToggle.FlatStyle = FlatStyle.Flat;
            btnToggle.FlatAppearance.BorderSize = 0;

            btnToggle.Click += (s, e) => ToggleSidebar();

            lblTitle.Text = "Dashboard";
            lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitle.Location = new Point(60, 18);
            lblTitle.AutoSize = true;

            topbar.Controls.Add(btnToggle);
            topbar.Controls.Add(lblTitle);

            Controls.Add(topbar);
        }

        void InitContent()
        {
            content.Dock = DockStyle.Fill;
            content.BackColor = Color.FromArgb(245, 247, 250);
            Controls.Add(content);
        }

        void ToggleSidebar()
        {
            if (isCollapsed)
            {
                sidebar.Width = 220;

                foreach (Control c in sidebar.Controls)
                {
                    if (c is Button btn)
                    {
                        btn.Text = btn.Tag?.ToString() ?? btn.Text;
                    }
                }

                var logo = sidebar.Controls["lblLogo"];
                if (logo != null) logo.Visible = true;

                isCollapsed = false;
            }
            else
            {
                sidebar.Width = 60;

                foreach (Control c in sidebar.Controls)
                {
                    if (c is Button btn)
                    {
                        btn.Tag = btn.Text;
                        btn.Text = ""; // sembunyikan text
                    }
                }

                var logo = sidebar.Controls["lblLogo"];
                if (logo != null) logo.Visible = false;

                isCollapsed = true;
            }
        }

        void LoadPage(UserControl page, string title)
        {
            content.Controls.Clear();
            page.Dock = DockStyle.Fill;
            content.Controls.Add(page);
            lblTitle.Text = "📊 " + title;
        }
        private void FormMain_Load(object sender, EventArgs e)
        {

        }
    }
}