using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.buttonLogin.Click += ButtonLogin_Click;
        }

        private void ButtonLogin_Click(object sender, EventArgs e)
        {
            var username = this.textBoxUsername.Text;
            var password = this.textBoxPassword.Text;

            if (username == "admin" && password == "123456")
            {
                this.Hide();
                StudentForm main = new StudentForm();
                main.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Sai mật khẩu hoặc sai tài khoản", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
