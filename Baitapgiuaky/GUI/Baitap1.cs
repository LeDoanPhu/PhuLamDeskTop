using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace desktopb1
{
    public partial class BaiTap1 : Form
    {
        public BaiTap1()
        {
            InitializeComponent();

            // Bắt sự kiện nhấn phím trong Form
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;

            // Bắt sự kiện chuột
            this.MouseClick += Form1_MouseClick;

            // Gán sự kiện cho các nút
            btnHienThi.Click += BtnHienThi_Click;
            btnThoat.Click += BtnThoat_Click;

            // Sự kiện Form Load
            this.Load += BaiTap1_Load;
        }

        // a) Hỏi khi Form Load
        private void BaiTap1_Load(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có muốn mở ứng dụng không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No)
            {
                // Nếu chọn No thì đóng ứng dụng
                this.Close();
            }
        }

        // b) Nhấn nút Hiển thị -> Hiển thị nội dung textbox
        private void BtnHienThi_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Nội dung bạn nhập là: " + txtNoiDung.Text,
                "Thông báo"
            );
        }

        // c) ALT + H -> Hiện “Xin chào Khoa CNTTKD” trong textbox
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Alt && e.KeyCode == Keys.H)
            {
                txtNoiDung.Text = "Xin chào Khoa CNTTKD";
            }
        }

        // d) Click chuột trái / phải / giữa
        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                MessageBox.Show("Bạn vừa nhấp chuột phải");
            }
            else if (e.Button == MouseButtons.Left)
            {
                MessageBox.Show("Bạn vừa nhấp chuột trái");
            }
            else if (e.Button == MouseButtons.Middle)
            {
                MessageBox.Show("Bạn vừa nhấp chuột giữa");
            }
        }

        // e) Nhấn nút Thoát -> hỏi xác nhận
        private void BtnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn thoát không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void txtNoiDung_TextChanged(object sender, EventArgs e)
        {

        }

        private void BaiTap1_Load_1(object sender, EventArgs e)
        {

        }
    }
}

