namespace HoaDon;
    partial class FormHoaDon
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormHoaDon));
        lblHoaDon = new Label();
        btnTao = new Button();
        btnLuu = new Button();
        btnIn = new Button();
        printDocument1 = new System.Drawing.Printing.PrintDocument();
        printPreviewDialog1 = new PrintPreviewDialog();
        pictureLogo = new PictureBox();
        groupBox1 = new GroupBox();
        numericSL = new NumericUpDown();
        lbSoLuong = new Label();
        txtSDT = new TextBox();
        txtThanhTien = new TextBox();
        lbSoDienThoai = new Label();
        label2 = new Label();
        txtTenKhachHang = new TextBox();
        txtDonGia = new TextBox();
        label3 = new Label();
        lblTenKhachHang = new Label();
        dtNgay = new DateTimePicker();
        lblDienThoai = new Label();
        lblNgayLap = new Label();
        lblHD = new Label();
        txtHoaDon = new TextBox();
        txtTenHang = new TextBox();
        label4 = new Label();
        groupBox2 = new GroupBox();
        dataGridView1 = new DataGridView();
        MaHoaDon = new DataGridViewTextBoxColumn();
        tenhang = new DataGridViewTextBoxColumn();
        SoLuong = new DataGridViewTextBoxColumn();
        DonGia = new DataGridViewTextBoxColumn();
        ThanhTien = new DataGridViewTextBoxColumn();
        panel1 = new Panel();
        ((System.ComponentModel.ISupportInitialize)pictureLogo).BeginInit();
        groupBox1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numericSL).BeginInit();
        groupBox2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
        panel1.SuspendLayout();
        SuspendLayout();
        // 
        // lblHoaDon
        // 
        lblHoaDon.AutoSize = true;
        lblHoaDon.Font = new Font("Microsoft Sans Serif", 17.25F, FontStyle.Bold, GraphicsUnit.Point, 163);
        lblHoaDon.Location = new Point(242, 23);
        lblHoaDon.Name = "lblHoaDon";
        lblHoaDon.Size = new Size(234, 29);
        lblHoaDon.TabIndex = 2;
        lblHoaDon.Text = "Hóa Đơn Bán Hàng";
        // 
        // btnTao
        // 
        btnTao.Font = new Font("Verdana", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnTao.Location = new Point(302, 5);
        btnTao.Name = "btnTao";
        btnTao.Size = new Size(88, 35);
        btnTao.TabIndex = 20;
        btnTao.Text = "Tạo ";
        btnTao.UseVisualStyleBackColor = true;
        btnTao.Click += btnTao_Click;
        // 
        // btnLuu
        // 
        btnLuu.Font = new Font("Verdana", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnLuu.Location = new Point(105, 5);
        btnLuu.Name = "btnLuu";
        btnLuu.Size = new Size(88, 35);
        btnLuu.TabIndex = 21;
        btnLuu.Text = "Lưu";
        btnLuu.UseVisualStyleBackColor = true;
        btnLuu.Click += btnLuu_Click;
        // 
        // btnIn
        // 
        btnIn.Font = new Font("Verdana", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnIn.Location = new Point(524, 5);
        btnIn.Name = "btnIn";
        btnIn.Size = new Size(88, 35);
        btnIn.TabIndex = 22;
        btnIn.Text = "In";
        btnIn.UseVisualStyleBackColor = true;
        btnIn.Click += btnIn_Click;
        // 
        // printPreviewDialog1
        // 
        printPreviewDialog1.AutoScrollMargin = new Size(0, 0);
        printPreviewDialog1.AutoScrollMinSize = new Size(0, 0);
        printPreviewDialog1.ClientSize = new Size(400, 300);
        printPreviewDialog1.Enabled = true;
        printPreviewDialog1.Icon = (Icon)resources.GetObject("printPreviewDialog1.Icon");
        printPreviewDialog1.Name = "printPreviewDialog1";
        printPreviewDialog1.Visible = false;
        // 
        // pictureLogo
        // 
        pictureLogo.BackgroundImageLayout = ImageLayout.None;
        pictureLogo.Image = (Image)resources.GetObject("pictureLogo.Image");
        pictureLogo.InitialImage = null;
        pictureLogo.Location = new Point(11, 11);
        pictureLogo.Name = "pictureLogo";
        pictureLogo.Size = new Size(84, 56);
        pictureLogo.SizeMode = PictureBoxSizeMode.StretchImage;
        pictureLogo.TabIndex = 23;
        pictureLogo.TabStop = false;
        // 
        // groupBox1
        // 
        groupBox1.BackColor = Color.PapayaWhip;
        groupBox1.Controls.Add(numericSL);
        groupBox1.Controls.Add(lbSoLuong);
        groupBox1.Controls.Add(txtSDT);
        groupBox1.Controls.Add(txtThanhTien);
        groupBox1.Controls.Add(lbSoDienThoai);
        groupBox1.Controls.Add(label2);
        groupBox1.Controls.Add(txtTenKhachHang);
        groupBox1.Controls.Add(txtDonGia);
        groupBox1.Controls.Add(label3);
        groupBox1.Controls.Add(lblTenKhachHang);
        groupBox1.Controls.Add(dtNgay);
        groupBox1.Controls.Add(lblDienThoai);
        groupBox1.Controls.Add(lblNgayLap);
        groupBox1.Controls.Add(lblHD);
        groupBox1.Controls.Add(txtHoaDon);
        groupBox1.Controls.Add(txtTenHang);
        groupBox1.Controls.Add(label4);
        groupBox1.FlatStyle = FlatStyle.System;
        groupBox1.Location = new Point(3, 73);
        groupBox1.Name = "groupBox1";
        groupBox1.Size = new Size(732, 181);
        groupBox1.TabIndex = 24;
        groupBox1.TabStop = false;
        groupBox1.Text = "Thông tin Chung";
        // 
        // numericSL
        // 
        numericSL.Location = new Point(117, 146);
        numericSL.Name = "numericSL";
        numericSL.Size = new Size(181, 23);
        numericSL.TabIndex = 30;
        // 
        // lbSoLuong
        // 
        lbSoLuong.AutoSize = true;
        lbSoLuong.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lbSoLuong.Location = new Point(33, 150);
        lbSoLuong.Name = "lbSoLuong";
        lbSoLuong.Size = new Size(56, 15);
        lbSoLuong.TabIndex = 29;
        lbSoLuong.Text = "Số lượng";
        // 
        // txtSDT
        // 
        txtSDT.Location = new Point(483, 71);
        txtSDT.Name = "txtSDT";
        txtSDT.Size = new Size(217, 23);
        txtSDT.TabIndex = 17;
        // 
        // txtThanhTien
        // 
        txtThanhTien.Location = new Point(483, 144);
        txtThanhTien.Name = "txtThanhTien";
        txtThanhTien.ReadOnly = true;
        txtThanhTien.Size = new Size(217, 23);
        txtThanhTien.TabIndex = 28;
        // 
        // lbSoDienThoai
        // 
        lbSoDienThoai.AutoSize = true;
        lbSoDienThoai.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lbSoDienThoai.Location = new Point(389, 75);
        lbSoDienThoai.Name = "lbSoDienThoai";
        lbSoDienThoai.Size = new Size(79, 15);
        lbSoDienThoai.TabIndex = 16;
        lbSoDienThoai.Text = "Số điện thoại";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        label2.Location = new Point(401, 145);
        label2.Name = "label2";
        label2.Size = new Size(69, 15);
        label2.TabIndex = 27;
        label2.Text = "Thành Tiền";
        // 
        // txtTenKhachHang
        // 
        txtTenKhachHang.Location = new Point(483, 31);
        txtTenKhachHang.Name = "txtTenKhachHang";
        txtTenKhachHang.Size = new Size(217, 23);
        txtTenKhachHang.TabIndex = 15;
        // 
        // txtDonGia
        // 
        txtDonGia.Location = new Point(483, 109);
        txtDonGia.Name = "txtDonGia";
        txtDonGia.Size = new Size(217, 23);
        txtDonGia.TabIndex = 25;
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        label3.Location = new Point(417, 110);
        label3.Name = "label3";
        label3.Size = new Size(52, 15);
        label3.TabIndex = 26;
        label3.Text = "Đơn Giá";
        // 
        // lblTenKhachHang
        // 
        lblTenKhachHang.AutoSize = true;
        lblTenKhachHang.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblTenKhachHang.Location = new Point(368, 35);
        lblTenKhachHang.Name = "lblTenKhachHang";
        lblTenKhachHang.Size = new Size(99, 15);
        lblTenKhachHang.TabIndex = 9;
        lblTenKhachHang.Text = "Tên Khách Hàng";
        // 
        // dtNgay
        // 
        dtNgay.Location = new Point(117, 71);
        dtNgay.Name = "dtNgay";
        dtNgay.Size = new Size(182, 23);
        dtNgay.TabIndex = 13;
        // 
        // lblDienThoai
        // 
        lblDienThoai.AutoSize = true;
        lblDienThoai.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblDienThoai.Location = new Point(33, 150);
        lblDienThoai.Name = "lblDienThoai";
        lblDienThoai.Size = new Size(0, 15);
        lblDienThoai.TabIndex = 11;
        // 
        // lblNgayLap
        // 
        lblNgayLap.AutoSize = true;
        lblNgayLap.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblNgayLap.Location = new Point(39, 75);
        lblNgayLap.Name = "lblNgayLap";
        lblNgayLap.Size = new Size(55, 15);
        lblNgayLap.TabIndex = 3;
        lblNgayLap.Text = "Ngày lập";
        // 
        // lblHD
        // 
        lblHD.AutoSize = true;
        lblHD.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblHD.Location = new Point(15, 35);
        lblHD.Name = "lblHD";
        lblHD.Size = new Size(77, 15);
        lblHD.TabIndex = 0;
        lblHD.Text = "Mã Hóa Đơn";
        // 
        // txtHoaDon
        // 
        txtHoaDon.Location = new Point(117, 31);
        txtHoaDon.Name = "txtHoaDon";
        txtHoaDon.Size = new Size(182, 23);
        txtHoaDon.TabIndex = 1;
        // 
        // txtTenHang
        // 
        txtTenHang.Location = new Point(117, 106);
        txtTenHang.Name = "txtTenHang";
        txtTenHang.Size = new Size(182, 23);
        txtTenHang.TabIndex = 18;
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        label4.Location = new Point(33, 110);
        label4.Name = "label4";
        label4.Size = new Size(61, 15);
        label4.TabIndex = 18;
        label4.Text = "Tên Hàng";
        // 
        // groupBox2
        // 
        groupBox2.BackColor = Color.PapayaWhip;
        groupBox2.Controls.Add(dataGridView1);
        groupBox2.Location = new Point(3, 260);
        groupBox2.Name = "groupBox2";
        groupBox2.Size = new Size(732, 194);
        groupBox2.TabIndex = 29;
        groupBox2.TabStop = false;
        groupBox2.Text = "Thông tin các mặt hàng";
        // 
        // dataGridView1
        // 
        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridView1.Columns.AddRange(new DataGridViewColumn[] { MaHoaDon, tenhang, SoLuong, DonGia, ThanhTien });
        dataGridView1.Dock = DockStyle.Bottom;
        dataGridView1.Location = new Point(3, 33);
        dataGridView1.Name = "dataGridView1";
        dataGridView1.RowHeadersWidth = 51;
        dataGridView1.RowTemplate.Height = 24;
        dataGridView1.Size = new Size(726, 158);
        dataGridView1.TabIndex = 29;
        // 
        // MaHoaDon
        // 
        MaHoaDon.HeaderText = "Mã Hóa Đơn";
        MaHoaDon.MinimumWidth = 6;
        MaHoaDon.Name = "MaHoaDon";
        // 
        // tenhang
        // 
        tenhang.HeaderText = "Tên Hàng";
        tenhang.MinimumWidth = 6;
        tenhang.Name = "tenhang";
        // 
        // SoLuong
        // 
        SoLuong.HeaderText = "Số lượng";
        SoLuong.MinimumWidth = 6;
        SoLuong.Name = "SoLuong";
        // 
        // DonGia
        // 
        DonGia.HeaderText = "Đơn Giá";
        DonGia.MinimumWidth = 6;
        DonGia.Name = "DonGia";
        // 
        // ThanhTien
        // 
        ThanhTien.HeaderText = "Thành Tiền";
        ThanhTien.MinimumWidth = 6;
        ThanhTien.Name = "ThanhTien";
        // 
        // panel1
        // 
        panel1.BackColor = Color.PapayaWhip;
        panel1.Controls.Add(btnLuu);
        panel1.Controls.Add(btnTao);
        panel1.Controls.Add(btnIn);
        panel1.Location = new Point(6, 457);
        panel1.Name = "panel1";
        panel1.Size = new Size(729, 43);
        panel1.TabIndex = 30;
        // 
        // FormHoaDon
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.PapayaWhip;
        ClientSize = new Size(736, 499);
        Controls.Add(panel1);
        Controls.Add(groupBox2);
        Controls.Add(groupBox1);
        Controls.Add(pictureLogo);
        Controls.Add(lblHoaDon);
        Name = "FormHoaDon";
        Text = "Hóa Đơn";
        Load += FormHoaDon_Load;
        ((System.ComponentModel.ISupportInitialize)pictureLogo).EndInit();
        groupBox1.ResumeLayout(false);
        groupBox1.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numericSL).EndInit();
        groupBox2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
        panel1.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();

    }

    #endregion
    private System.Windows.Forms.Label lblHoaDon;
        private System.Windows.Forms.Button btnTao;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnIn;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
        private System.Windows.Forms.PictureBox pictureLogo;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.TextBox txtThanhTien;
        private System.Windows.Forms.Label lbSoDienThoai;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtTenKhachHang;
        private System.Windows.Forms.TextBox txtDonGia;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblTenKhachHang;
        private System.Windows.Forms.DateTimePicker dtNgay;
        private System.Windows.Forms.Label lblDienThoai;
        private System.Windows.Forms.Label lblNgayLap;
        private System.Windows.Forms.Label lblHD;
        private System.Windows.Forms.TextBox txtHoaDon;
        private System.Windows.Forms.TextBox txtTenHang;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.NumericUpDown numericSL;
        private System.Windows.Forms.Label lbSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaHoaDon;
        private System.Windows.Forms.DataGridViewTextBoxColumn tenhang;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn DonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThanhTien;
    private Panel panel1;
}
