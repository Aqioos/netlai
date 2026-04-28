using System;
using System.Drawing;
using System.Windows.Forms;
using SiPustakkkkkaaaaaaaa.Helpers;
using SiPustakkkkkaaaaaaaa.Helpers;


namespace SiPustakkkkkaaaaaaaa.Forms
{
    public partial class PageDashboard : UserControl
    {
        Panel sidebar;
        Panel mainPanel;

        public PageDashboard()
        {
            this.Text = "SiPustaka";

            InitLayout();
            LoadDashboard();
        }

        void InitLayout()
        {
            // SIDEBAR
            sidebar = new Panel();
            sidebar.Dock = DockStyle.Left;
            sidebar.Width = 200;
            sidebar.BackColor = Color.FromArgb(30, 30, 60);

            // MAIN PANEL
            mainPanel = new Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.BackColor = Color.FromArgb(245, 247, 250);

            // PENTING: urutan add
            this.Controls.Add(mainPanel);
            this.Controls.Add(sidebar);

            // Menu sidebar
            AddMenu("Dashboard");
            AddMenu("Buku");
            AddMenu("Kategori");
            AddMenu("Anggota");
            AddMenu("Peminjaman");
            AddMenu("Pengembalian");
        }

        void AddMenu(string text)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Height = 50;
            btn.Dock = DockStyle.Top;
            btn.FlatStyle = FlatStyle.Flat;
            btn.ForeColor = Color.White;
            btn.FlatAppearance.BorderSize = 0;

            sidebar.Controls.Add(btn);
            sidebar.Controls.SetChildIndex(btn, 0); // biar urut dari atas
        }

        void LoadDashboard()
        {
            mainPanel.Controls.Clear();

            Label title = new Label();
            title.Text = "Dashboard";
            title.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            title.Location = new Point(20, 20);
            title.AutoSize = true;

            mainPanel.Controls.Add(title);

            // cards
            FlowLayoutPanel flow = new FlowLayoutPanel();
            flow.Location = new Point(20, 80);
            flow.Size = new Size(mainPanel.Width - 40, 300);
            flow.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flow.AutoSize = true;
            flow.WrapContents = true; // penting biar turun ke bawah
            flow.Margin = new Padding(0);
            flow.Padding = new Padding(0);
            flow.AutoScroll = true;

            flow.Controls.Add(CreateCard("Total Buku", "120"));
            flow.Controls.Add(CreateCard("Anggota", "45"));
            flow.Controls.Add(CreateCard("Dipinjam", "30"));

            mainPanel.Controls.Add(flow);
        }

        Panel CreateCard(string t, string v)
        {
            Panel p = new Panel();
            p.Size = new Size(250, 130);
            p.Margin = new Padding(10); // jarak antar card
            p.BackColor = Color.White;

            p.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, p.ClientRectangle,
                    Color.FromArgb(220, 220, 220), ButtonBorderStyle.Solid);
            };

            Label l1 = new Label()
            {
                Text = t,
                Location = new Point(15, 20),
                ForeColor = Color.Gray,
                AutoSize = true
            };

            Label l2 = new Label()
            {
                Text = v,
                Location = new Point(15, 50),
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                AutoSize = true
            };

            p.Controls.Add(l1);
            p.Controls.Add(l2);

            return p;
        }


        private void FormDashboard_Load(object sender, System.EventArgs e)
        {

        }
    }
}