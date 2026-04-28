using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SiPustakkkkkaaaaaaaa.Helpers;
using SiPustakkkkkaaaaaaaa.Helpers;

namespace SiPustakkkkkaaaaaaaa.Forms
{
    public partial class FormRegister : Form
    {
        TextBox txtNama = new TextBox();
        TextBox txtEmail = new TextBox();
        TextBox txtPassword = new TextBox();
        RippleButton btnDaftar = new RippleButton();

        public FormRegister()
        {
            this.Text = "Register";
            this.Size = new Size(350, 300);

            txtNama.Location = new Point(50, 50);
            txtEmail.Location = new Point(50, 90);
            txtPassword.Location = new Point(50, 130);

            btnDaftar.Text = "Daftar";
            btnDaftar.Location = new Point(50, 180);

            btnDaftar.Click += (s, e) =>
            {
                using (var conn = DBHelper.GetConnection())
                {
                    conn.Open();

                    var cmd = new SqlCommand(
                        "INSERT INTO Petugas VALUES (@id,@nama,@email,@pass)", conn);

                    cmd.Parameters.AddWithValue("@id", "PT" + DateTime.Now.Ticks);
                    cmd.Parameters.AddWithValue("@nama", txtNama.Text);
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@pass", txtPassword.Text);

                    cmd.ExecuteNonQuery();
                }
                    
                MessageBox.Show("Berhasil!");
                FormTransition.FadeOut(this, new FormLogin());
            };

            Controls.Add(txtNama);
            Controls.Add(txtEmail);
            Controls.Add(txtPassword);
            Controls.Add(btnDaftar);

            FormTransition.FadeIn(this);
        }

        private void FormRegister_Load(object sender, EventArgs e)
        {

        }
    }
}