using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SiPustakkkkkaaaaaaaa.Helpers;

namespace SiPustakkkkkaaaaaaaa.Forms
{
    public partial class FormLogin : Form
    {
        TextBox txtEmail = new TextBox();
        TextBox txtPassword = new TextBox();
        RippleButton btnLogin = new RippleButton();
        RippleButton btnRegister = new RippleButton();

        public FormLogin()
        {
            this.Text = "Login";
            this.Size = new Size(350, 300);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lbl1 = new Label() { Text = "Email", Location = new Point(50, 40) };
            Label lbl2 = new Label() { Text = "Password", Location = new Point(50, 90) };

            txtEmail.Location = new Point(50, 60);
            txtEmail.Width = 200;

            txtPassword.Location = new Point(50, 110);
            txtPassword.Width = 200;
            txtPassword.UseSystemPasswordChar = true;

            btnLogin.Text = "Login";
            btnLogin.Location = new Point(50, 160);
            btnLogin.Width = 90;
            btnLogin.Click += BtnLogin_Click;

            btnRegister.Text = "Register";
            btnRegister.Location = new Point(160, 160);
            btnRegister.Width = 90;
            btnRegister.Click += (s, e) =>
            {
                FormTransition.FadeOut(this, new FormRegister());
            };

            Controls.Add(lbl1);
            Controls.Add(lbl2);
            Controls.Add(txtEmail);
            Controls.Add(txtPassword);
            Controls.Add(btnLogin);
            Controls.Add(btnRegister);

            FormTransition.FadeIn(this);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            using (var conn = DBHelper.GetConnection())
            {
                conn.Open();

                var cmd = new SqlCommand(
                    "SELECT * FROM Petugas WHERE Email=@e AND Password=@p", conn);

                cmd.Parameters.AddWithValue("@e", txtEmail.Text);
                cmd.Parameters.AddWithValue("@p", txtPassword.Text);

                var r = cmd.ExecuteReader();

                if (r.Read())
                {
                    FormTransition.FadeOut(this, new FormMain());
                }
                else
                {
                    MessageBox.Show("Login gagal!");
                }
            }
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }
    }
}