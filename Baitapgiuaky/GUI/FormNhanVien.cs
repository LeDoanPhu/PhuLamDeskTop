using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nhanvien
{
    public partial class FormNhanVIen : Form
    {
        public FormNhanVIen()
        {
            InitializeComponent();
        }

        private void lbID_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           if ( e.RowIndex >=0  )
            {
                DataGridViewRow row = dvgQLNV.Rows[e.RowIndex];
                txtID_Nv.Text = row.Cells[0].Value?.ToString();
                txtName_Nv.Text = row.Cells[1].Value?.ToString();
                if (row.Cells[2].Value != null)
                {
                    DateTime ngaySinh;
                    if (DateTime.TryParseExact(
                        row.Cells[2].Value.ToString(),   // chuỗi ngày đang có
                        "dd/MM/yyyy",                    // ép định dạng cố định
                        CultureInfo.InvariantCulture,    // không phụ thuộc ngôn ngữ máy
                        DateTimeStyles.None,
                        out ngaySinh))
                    {
                        Ngs.Value = ngaySinh;
                    }
                }
                string gt = row.Cells[3].Value?.ToString();
                radioNam.Checked = (gt == "Nam");
                radioNu.Checked = (gt == "Nữ");
                txtAddress.Text = row.Cells[4].Value?.ToString();
            }
        }
        // btn của nút thêm nè
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string manv = txtID_Nv.Text;
            string tennv = txtName_Nv.Text;
            string ngaysinh = Ngs.Value.ToString("dd/MM/yyyy");
            string gioitinh = radioNu.Checked ? "Nữ" : "Nam";
            string diachi = txtAddress.Text;
            bool valid = true;
            if (!radioNu.Checked  && !radioNam.Checked)
            {
                valid = false;
            }
            if (manv == "" || tennv == "" || diachi == "")
            {
                valid = false;
            }
            if(!valid)
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin!", "Thiếu dữ liệu",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

             // add các thông tin vô data grid view
            dvgQLNV.Rows.Add(manv, tennv, ngaysinh, gioitinh, diachi);

            // làm mới các ô nhập
            txtAddress.Clear();
            txtID_Nv.Clear();
            txtName_Nv.Clear();
            radioNu.Checked = false;
            radioNam.Checked = false;
        }
        // button của nút xóa
        private void btnDel_Click(object sender, EventArgs e)
        {
            if (dvgQLNV.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show("Bạn có muốn xóa thông tin nhân viên này? ", "Xác nhận", MessageBoxButtons.OKCancel);
                if (result == DialogResult.OK)
                {
                    for (int i = dvgQLNV.SelectedRows.Count - 1;  i >= 0; i--)
                    {
                       dvgQLNV.Rows.RemoveAt(i);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn dữ liệu cần xóa","Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAdjust_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem có chọn dòng nào chưa
            if (dvgQLNV.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy dòng đang chọn
            DataGridViewRow row = dvgQLNV.SelectedRows[0];

            // Cập nhật lại giá trị từng cột bằng dữ liệu mới trên form
            row.Cells[0].Value = txtID_Nv.Text.Trim();
            row.Cells[1].Value = txtName_Nv.Text.Trim();
            row.Cells[2].Value = Ngs.Value.ToString("dd/MM/yyyy");
            row.Cells[3].Value = radioNam.Checked ? "Nam" : "Nữ";
            row.Cells[4].Value = txtAddress.Text.Trim();

            MessageBox.Show("Đã cập nhật thông tin nhân viên!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void FormNhanVIen_Load(object sender, EventArgs e)
        {

        }
    }
}
