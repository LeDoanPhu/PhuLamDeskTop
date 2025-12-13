using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Nhanvien
{
    public partial class FormSanPham : Form
    {
        // Danh sách dữ liệu mẫu
        private Dictionary<string, List<SanPham>> duLieu = new Dictionary<string, List<SanPham>>();

        public FormSanPham()
        {
            InitializeComponent();
        }

        // Khi form tải
        private void FormSanPham_Load(object sender, EventArgs e)
        {
            KhoiTaoDuLieu();

        }

        // ======== Khởi tạo dữ liệu mẫu ========
        private void KhoiTaoDuLieu()
        {
            duLieu["Thực Phẩm"] = new List<SanPham>()
            {
                new SanPham("TP01", "Gạo thơm", 25000, 100),
                new SanPham("TP02", "Mì gói", 4000, 200)
            };

            duLieu["Đồ Uống"] = new List<SanPham>()
            {
                new SanPham("DU01", "Coca Cola", 12000, 150),
                new SanPham("DU02", "Trà xanh 0 độ", 10000, 180)
            };

            duLieu["Gia Vị"] = new List<SanPham>()
            {
                new SanPham("GV01", "Nước mắm", 20000, 50),
                new SanPham("GV02", "Muối i-ốt", 8000, 80)
            };

            duLieu["Đồ Gia Dụng"] = new List<SanPham>()
            {
                new SanPham("GD01", "Chảo chống dính", 150000, 20),
                new SanPham("GD02", "Nồi cơm điện", 500000, 10)
            };
        }


        // ======== Khi chọn danh mục ========
        private void tvSanPham_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string danhMuc = e.Node.Text;
            lvSanPham.Items.Clear();

            if (duLieu.ContainsKey(danhMuc))
            {
                foreach (SanPham sp in duLieu[danhMuc])
                {
                    ListViewItem item = new ListViewItem(sp.Ma);
                    item.SubItems.Add(sp.Ten);
                    item.SubItems.Add(sp.Gia.ToString("N0"));
                    item.SubItems.Add(sp.TonKho.ToString());
                    lvSanPham.Items.Add(item);
                }
            }
        }

        // ======== Sự kiện chuột phải - Xem chi tiết ========
        private void xemChiTiếtToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (lvSanPham.SelectedItems.Count > 0)
            {
                var item = lvSanPham.SelectedItems[0];
                MessageBox.Show(
                    $"Mã: {item.SubItems[0].Text}\n" +
                    $"Tên: {item.SubItems[1].Text}\n" +
                    $"Giá: {item.SubItems[2].Text}\n" +
                    $"Tồn kho: {item.SubItems[3].Text}",
                    "Chi tiết sản phẩm", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sản phẩm trước.", "Thông báo");
            }
        }

        // ======== Sự kiện chuột phải - Xóa sản phẩm ========
        private void xóaSảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (lvSanPham.SelectedItems.Count > 0)
            {
                var item = lvSanPham.SelectedItems[0];
                lvSanPham.Items.Remove(item);
                MessageBox.Show("Đã xóa sản phẩm.", "Thông báo");
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa.", "Thông báo");
            }
        }

        // ======== Lớp sản phẩm ========
        public class SanPham
        {
            public string Ma { get; set; }
            public string Ten { get; set; }
            public decimal Gia { get; set; }
            public int TonKho { get; set; }

            public SanPham(string ma, string ten, decimal gia, int tonKho)
            {
                Ma = ma;
                Ten = ten;
                Gia = gia;
                TonKho = tonKho;
            }
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "CSV files (*.csv)|*.csv";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                lvSanPham.Items.Clear();
                string[] lines = File.ReadAllLines(ofd.FileName);

                for (int i = 1; i < lines.Length; i++)
                {
                    string[] data = lines[i].Split(',');
                    ListViewItem item = new ListViewItem(data[0]);
                    item.SubItems.Add(data[1]);
                    item.SubItems.Add(data[2]);
                    item.SubItems.Add(data[3]);
                    lvSanPham.Items.Add(item);
                }

                MessageBox.Show("Import thành công!");
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV files (*.csv)|*.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                List<string> lines = new List<string>();

                foreach (ListViewItem item in lvSanPham.Items)
                {
                    lines.Add(string.Join(",",
                        item.SubItems[0].Text,
                        item.SubItems[1].Text,
                        item.SubItems[2].Text,
                        item.SubItems[3].Text
                    ));
                }

                File.WriteAllLines(sfd.FileName, lines.ToArray());
                MessageBox.Show("Export thành công!");
            }
        }

        private async void btnMockExport_Click(object sender, EventArgs e)
        {
            if (lvSanPham.Items.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để export!");
                return;
            }

            // Hiện progress bar
            progressLoad.Visible = true;
            progressLoad.Value = 0;
            progressLoad.Maximum = lvSanPham.Items.Count;
            progressLoad.Step = 1;

            // Mô phỏng export từng dòng 1 giây
            for (int i = 0; i < lvSanPham.Items.Count; i++)
            {
                await Task.Delay(1000);
                progressLoad.PerformStep();
            }

            MessageBox.Show("Mô phỏng Export hoàn tất!");

            // Ẩn progress bar khi xong
            progressLoad.Visible = false;
        }

        private void btnTao_Click(object sender, EventArgs e)
        {
            if (txtMaSanPham.Text == "" || txtGia.Text == "" || txtTenSanPham.Text == "" || txtTonKho.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            ListViewItem item = new ListViewItem(txtMaSanPham.Text);
            item.SubItems.Add(txtTenSanPham.Text);
            item.SubItems.Add(txtGia.Text);
            item.SubItems.Add(txtTonKho.Text);

            lvSanPham.Items.Add(item);

            
        }

        private void lvSanPham_Click(object sender, EventArgs e)
        {
            if (lvSanPham.SelectedItems.Count > 0)
            {
                ListViewItem select = lvSanPham.SelectedItems[0];

                txtMaSanPham.Text = select.SubItems[0].Text;
                txtTenSanPham.Text = select.SubItems[1].Text;
                txtGia.Text = select.SubItems[2].Text;
                txtTonKho.Text = select.SubItems[3].Text;
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (lvSanPham.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để sửa!");
                return;
            }

            ListViewItem select = lvSanPham.SelectedItems[0];
            select.SubItems[0].Text = txtMaSanPham.Text;
            select.SubItems[1].Text = txtTenSanPham.Text;
            select.SubItems[2].Text = txtGia.Text;
            select.SubItems[3].Text = txtTonKho.Text;

            ClearInput();
        }
        private void ClearInput()
        {
            // Đổi tên cho khớp với control của bạn
            txtMaSanPham.Clear();
            txtTenSanPham.Clear();
            txtGia.Clear();
            txtTonKho.Clear();

            

            // Bỏ chọn item trong ListView nếu muốn
            if (lvSanPham.SelectedItems.Count > 0)
                lvSanPham.SelectedItems[0].Selected = false;

            // Đưa focus về ô đầu tiên
            txtMaSanPham.Focus();
        }
        public void TimKiemNhanh(string tuKhoa)
        {
            tuKhoa = tuKhoa.Trim().ToLower();

            if (string.IsNullOrEmpty(tuKhoa))
            {
                if (tvSanPham.SelectedNode != null)
                {
                    tvSanPham_AfterSelect(tvSanPham, new TreeViewEventArgs(tvSanPham.SelectedNode));
                }
                return;
            }

            lvSanPham.Items.Clear();

            foreach (var danhMuc in duLieu)
            {
                foreach (SanPham sp in danhMuc.Value)
                {
                    if (sp.Ma.ToLower().Contains(tuKhoa) || sp.Ten.ToLower().Contains(tuKhoa))
                    {
                        ListViewItem item = new ListViewItem(sp.Ma);
                        item.SubItems.Add(sp.Ten);
                        item.SubItems.Add(sp.Gia.ToString("N0"));
                        item.SubItems.Add(sp.TonKho.ToString());
                        lvSanPham.Items.Add(item);
                    }
                }
            }
        }
    }
}
