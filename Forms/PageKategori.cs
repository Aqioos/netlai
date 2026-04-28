using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SiPustakkkkkaaaaaaaa.Helpers;

namespace SiPustakkkkkaaaaaaaa.Forms
{
    public partial class PageKategori : UserControl
    {
        DataGridView dgv;

        public PageKategori()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;

            InitUI();
            LoadData();
        }

        void InitUI()
        {
            // TITLE
            Label title = new Label()
            {
                Text = "🏷️ Data Kategori",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 50,
                Padding = new Padding(20, 10, 0, 0)
            };

            // DATAGRID
            dgv = new DataGridView();
            dgv.Dock = DockStyle.Fill;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;

            // STYLE
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 60);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // CONTAINER
            Panel container = new Panel();
            container.Dock = DockStyle.Fill;
            container.Padding = new Padding(20);
            container.Controls.Add(dgv);

            this.Controls.Add(container);
            this.Controls.Add(title);
        }

        void LoadData()
        {
            try
            {
                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT * FROM Kategori ORDER BY id_Kategori DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgv.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal load data kategori: " + ex.Message);
            }
        }

        private void PageKategori_Load(object sender, EventArgs e)
        {

        }
    }
}