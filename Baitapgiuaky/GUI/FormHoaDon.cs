using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace HoaDon
{
    public partial class FormHoaDon : Form
    {
        public FormHoaDon()
        {
            InitializeComponent();
            printDocument1.PrintPage += printDocument1_PrintPage;
        }

        private void btnTao_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoaDon.Text) ||
                string.IsNullOrWhiteSpace(txtTenHang.Text) ||
                string.IsNullOrWhiteSpace(txtDonGia.Text) ||
                numericSL.Value <= 0)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin mặt hàng!");
                return;
            }

            string maHD = txtHoaDon.Text;
            string tenHang = txtTenHang.Text;
            int soLuong = (int)numericSL.Value;
            decimal donGia = decimal.Parse(txtDonGia.Text);
            decimal thanhTien = soLuong * donGia;

            txtThanhTien.Text = thanhTien.ToString("N0");

            // ✅ Thêm dữ liệu vào DataGridView
            dataGridView1.Rows.Add(maHD, tenHang, soLuong, donGia, thanhTien);

            // ✅ Xóa các ô nhập để thêm sản phẩm mới
            txtTenHang.Clear();
            txtDonGia.Clear();
            numericSL.Value = 0;
            txtThanhTien.Clear();
            txtTenHang.Focus();
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = printDocument1;
            preview.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Font titleFont = new Font("Arial", 18, FontStyle.Bold);
            Font font = new Font("Arial", 10);
            int y = 20;

            // LOGO
            if (pictureLogo.Image != null)
                e.Graphics.DrawImage(pictureLogo.Image, 30, y, 120, 120);

            // TIÊU ĐỀ
            e.Graphics.DrawString("HÓA ĐƠN BÁN HÀNG", titleFont, Brushes.Black, 230, y + 40);
            y += 100;

            //  THÔNG TIN CHUNG
            e.Graphics.DrawString("Mã hóa đơn: " + txtHoaDon.Text, font, Brushes.Black, 50, y); y += 20;
            e.Graphics.DrawString("Ngày lập: " + dtNgay.Value.ToString("dd/MM/yyyy"), font, Brushes.Black, 50, y); y += 20;
            e.Graphics.DrawString("Tên khách hàng: " + txtTenKhachHang.Text, font, Brushes.Black, 50, y); y += 20;
            e.Graphics.DrawString("Số điện thoại: " + txtSDT.Text, font, Brushes.Black, 50, y); y += 30;

            // TIÊU ĐỀ CỘT
            e.Graphics.DrawString("Tên hàng", font, Brushes.Black, 50, y);
            e.Graphics.DrawString("SL", font, Brushes.Black, 200, y);
            e.Graphics.DrawString("Đơn giá", font, Brushes.Black, 250, y);
            e.Graphics.DrawString("Thành tiền", font, Brushes.Black, 450, y);
            y += 25;

            decimal tong = 0;

            //IN DỮ LIỆU TỪ DATAGRIDVIEW
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["TenHang"].Value == null) continue;

                string tenHang = row.Cells["TenHang"].Value.ToString();
                string sl = row.Cells["SoLuong"].Value.ToString();
                string donGia = row.Cells["DonGia"].Value.ToString();
                string thanhTien = row.Cells["ThanhTien"].Value.ToString();

                e.Graphics.DrawString(tenHang, font, Brushes.Black, 50, y);
                e.Graphics.DrawString(sl, font, Brushes.Black, 200, y);
                e.Graphics.DrawString(donGia, font, Brushes.Black, 250, y);
                e.Graphics.DrawString(thanhTien, font, Brushes.Black, 450, y);

                tong += Convert.ToDecimal(thanhTien.Replace(",", ""));
                y += 20;
            }

            // TỔNG TIỀN
            y += 20;
            e.Graphics.DrawString("------------------------------", font, Brushes.Black, 50, y);
            y += 20;
            e.Graphics.DrawString("TỔNG CỘNG: " + tong.ToString("N0") + " VND",
                                   new Font("Arial", 12, FontStyle.Bold), Brushes.Red, 50, y);
            y += 40;

            e.Graphics.DrawString("Xin cảm ơn quý khách!", font, Brushes.Black, 250, y);
        }

        private void FormHoaDon_Load(object sender, EventArgs e)
        {
            // Có thể bỏ trống nếu không cần
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Lưu hóa đơn ra PDF";
            saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf";
            saveFileDialog.FileName = "HoaDon_" + txtHoaDon.Text + ".pdf";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                printDocument1.PrinterSettings = new PrinterSettings()
                {
                    PrinterName = "Microsoft Print to PDF",
                    PrintToFile = true,
                    PrintFileName = saveFileDialog.FileName
                };

                printDocument1.Print();
                MessageBox.Show("Đã lưu PDF thành công!", "Thông báo");
            }
        }
    }
}
