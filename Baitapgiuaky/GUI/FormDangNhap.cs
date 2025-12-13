using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BaiTap3_4;
using Baitapgiuaky.GUI;

namespace Baitapgiuaky.GUI
{
    
    public partial class FormDangNhap : Form
    {
        public string CurrentRole;
        public FormDangNhap()
        {
            InitializeComponent();
            this.KeyPreview = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtpassword.Text == "1234" & txtusername.Text == "admin")
            {
                CurrentRole = txtusername.Text;
                MessageBox.Show("Đăng nhập thành công");
                

            }
            else if (txtpassword.Text == "1234" & txtusername.Text == "user")
            {
               
                MessageBox.Show("Đăng nhập thành công");
                
            }
            else
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu");
            }
        }

        private void FormDangNhap_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                button1.PerformClick();
        }
    }

}
