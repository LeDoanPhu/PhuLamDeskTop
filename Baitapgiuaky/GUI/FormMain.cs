using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Baitapgiuaky.GUI;
using HoaDon;
using Nhanvien;

namespace BaiTap3_4
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            
        }
        private void FormMain_Load(object sender, EventArgs e)
        {
            // bật timer cho chạy mỗi giây
            timer1.Interval = 1000;
            timer1.Start();

            // Hiển thị người dùng
            lbUser.Text = "Người dùng";

            // Hiển thị form trang chủ
            lbForm.Text = "Form: Trang chủ";

        }

        // Hiển thị thời gian sử dụng
        private void timer1_Tick(object sender, EventArgs e)
        {
            lbThoigian.Text = DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy");
        }

        // Hiển thị tên Form
        private void FormMain_MdiChildActivate(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild != null)
            {
                lbForm.Text = "Form hiện tại: " + ActiveMdiChild.Text;
            }
            else
            {
                lbForm.Text = "Form hiện tại: Trang chủ";
            }
        }
        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.ShowInTaskbar = true;
            notifyIcon1.Visible = false;
        }
        private void FormMain_Resize_1(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Minimized)
            {
                notifyIcon1.Visible = true;
                this.ShowInTaskbar = false;
                this.Hide();

                notifyIcon1.ShowBalloonTip(
                    1000,
                    "Ứng dụng đang chạy nền",
                    "Nhấn vào icon để mở lại",
                    ToolTipIcon.Info
                );
            }
        }

        private void toolStripTextBox1_TextChanged(object sender, EventArgs e)
        {
            // Lấy form con hiện tại
            Form activeChild = this.ActiveMdiChild;
        }

        private void OpenMdiChildren(Form frm)
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f.GetType() == frm.GetType())
                {
                    f.Activate(); return;
                }
            }
            frm.MdiParent = this;
            frm.FormBorderStyle = FormBorderStyle.None;  // nếu muốn giống MISA
            frm.Dock = DockStyle.Fill;                   // full màn hình
            frm.Show();

        }

        private void Nvtoolstrip_Click(object sender, EventArgs e)
        {
            OpenMdiChildren(new FormNhanVIen());
        }

        private void Sptoolstrip_Click(object sender, EventArgs e)
        {
            OpenMdiChildren(new FormSanPham());
        }

        private void HDtoolstrip_Click(object sender, EventArgs e)
        {
            OpenMdiChildren(new FormHoaDon());
        }

        private void DNtoolstrip_Click(object sender, EventArgs e)
        {
            FormDangNhap f = new FormDangNhap();
            f.ShowDialog();

        }
    }
}
