using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Chuong2
{
    public partial class BaiTap1_C2 : Form
    {
        int tongsoluong = 0;
        public BaiTap1_C2()
        {
            InitializeComponent();

        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            cbt1.SelectedIndex = -1;
            numericUpDown1.Value = 0;

        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            string tensp = textBox1.Text;
            string loaisp = cbt1.SelectedItem?.ToString() ?? "";
            string soluong = numericUpDown1.Value.ToString();
            string tinhtrang = groupBox1.Controls.OfType<RadioButton>().FirstOrDefault(r => r.Checked)?.Text;

            if (string.IsNullOrEmpty(tensp) || string.IsNullOrEmpty(loaisp))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                errorProvider1.SetError(textBox1, "Vui lòng nhập tên sản phẩm");
                return;
            }

            if ((numericUpDown1.Value <= 0) || string.IsNullOrEmpty(soluong))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                errorProvider1.SetError(numericUpDown1, "Nhập số lượng");
                return;
            }
            // Thêm hàng cho sản phẩm
            dataGridView1.Rows.Add(tensp, loaisp, soluong, tinhtrang);

            // Hiển thị status
            tongsoluong += int.Parse(soluong);
            lblTotalProduct.Text = "Tổng số lượng " + tongsoluong.ToString();
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    DialogResult result = MessageBox.Show("Bạn có muốn xóa cái này không?", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                    if (result == DialogResult.OK)
                    {
                        foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                        {
                            int soLuong = Convert.ToInt32(row.Cells[2].Value);
                            tongsoluong -= soLuong;
                            dataGridView1.Rows.Remove(row);
                        }

                        lblTotalProduct.Text = "Tổng số lượng: " + tongsoluong;
                        MessageBox.Show("Đã xóa dòng được chọn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một dòng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }


    }
}
