namespace Chuong2;
    partial class BaiTap1_C2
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
        components = new System.ComponentModel.Container();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BaiTap1_C2));
        textBox1 = new TextBox();
        cbt1 = new ComboBox();
        numericUpDown1 = new NumericUpDown();
        btnLuu = new Button();
        dataGridView1 = new DataGridView();
        dvgTenSanPham = new DataGridViewTextBoxColumn();
        dvgSegment = new DataGridViewTextBoxColumn();
        dvgNb = new DataGridViewTextBoxColumn();
        dvgstate = new DataGridViewTextBoxColumn();
        btnXoa = new Button();
        btnLammoi = new Button();
        label1 = new Label();
        label2 = new Label();
        label3 = new Label();
        panel1 = new Panel();
        panel4 = new Panel();
        groupBox1 = new GroupBox();
        radioButton2 = new RadioButton();
        radioButton1 = new RadioButton();
        panel3 = new Panel();
        pictureBox1 = new PictureBox();
        panel2 = new Panel();
        statusStrip1 = new StatusStrip();
        lblTotalProduct = new ToolStripStatusLabel();
        toolTip1 = new ToolTip(components);
        errorProvider1 = new ErrorProvider(components);
        ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
        panel1.SuspendLayout();
        panel4.SuspendLayout();
        groupBox1.SuspendLayout();
        panel3.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
        panel2.SuspendLayout();
        statusStrip1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
        SuspendLayout();
        // 
        // textBox1
        // 
        textBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        textBox1.Location = new Point(14, 113);
        textBox1.Name = "textBox1";
        textBox1.Size = new Size(244, 23);
        textBox1.TabIndex = 0;
        // 
        // cbt1
        // 
        cbt1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        cbt1.FormattingEnabled = true;
        cbt1.Items.AddRange(new object[] { "Cà phê", "Trà ", "Nước ngọt" });
        cbt1.Location = new Point(14, 171);
        cbt1.Name = "cbt1";
        cbt1.Size = new Size(244, 23);
        cbt1.TabIndex = 1;
        // 
        // numericUpDown1
        // 
        numericUpDown1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        numericUpDown1.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        numericUpDown1.Location = new Point(98, 206);
        numericUpDown1.Name = "numericUpDown1";
        numericUpDown1.Size = new Size(128, 21);
        numericUpDown1.TabIndex = 2;
        // 
        // btnLuu
        // 
        btnLuu.BackColor = SystemColors.HighlightText;
        btnLuu.FlatStyle = FlatStyle.Flat;
        btnLuu.Font = new Font("Courier New", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnLuu.Location = new Point(9, 10);
        btnLuu.Name = "btnLuu";
        btnLuu.Size = new Size(59, 29);
        btnLuu.TabIndex = 3;
        btnLuu.Text = "Lưu";
        btnLuu.UseVisualStyleBackColor = false;
        btnLuu.Click += btnLuu_Click;
        // 
        // dataGridView1
        // 
        dataGridView1.AllowUserToOrderColumns = true;
        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllHeaders;
        dataGridView1.BackgroundColor = SystemColors.ButtonFace;
        dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridView1.Columns.AddRange(new DataGridViewColumn[] { dvgTenSanPham, dvgSegment, dvgNb, dvgstate });
        dataGridView1.Dock = DockStyle.Fill;
        dataGridView1.Location = new Point(0, 0);
        dataGridView1.Name = "dataGridView1";
        dataGridView1.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
        dataGridView1.RowTemplate.Height = 24;
        dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridView1.Size = new Size(405, 399);
        dataGridView1.TabIndex = 4;
        // 
        // dvgTenSanPham
        // 
        dvgTenSanPham.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        dvgTenSanPham.FillWeight = 150F;
        dvgTenSanPham.HeaderText = "Tên Sản Phẩm";
        dvgTenSanPham.MinimumWidth = 6;
        dvgTenSanPham.Name = "dvgTenSanPham";
        dvgTenSanPham.Width = 106;
        // 
        // dvgSegment
        // 
        dvgSegment.HeaderText = "Loại sản phẩm";
        dvgSegment.MinimumWidth = 6;
        dvgSegment.Name = "dvgSegment";
        // 
        // dvgNb
        // 
        dvgNb.HeaderText = "Số lượng";
        dvgNb.MinimumWidth = 6;
        dvgNb.Name = "dvgNb";
        // 
        // dvgstate
        // 
        dvgstate.HeaderText = "Tình trạng";
        dvgstate.MinimumWidth = 6;
        dvgstate.Name = "dvgstate";
        // 
        // btnXoa
        // 
        btnXoa.BackColor = SystemColors.HighlightText;
        btnXoa.FlatStyle = FlatStyle.Flat;
        btnXoa.Font = new Font("Courier New", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 163);
        btnXoa.Location = new Point(87, 10);
        btnXoa.Name = "btnXoa";
        btnXoa.Size = new Size(70, 29);
        btnXoa.TabIndex = 5;
        btnXoa.Text = "Xóa";
        btnXoa.UseVisualStyleBackColor = false;
        btnXoa.Click += btnXoa_Click;
        // 
        // btnLammoi
        // 
        btnLammoi.BackColor = Color.White;
        btnLammoi.FlatStyle = FlatStyle.Flat;
        btnLammoi.Font = new Font("Courier New", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 163);
        btnLammoi.Location = new Point(174, 10);
        btnLammoi.Margin = new Padding(1);
        btnLammoi.Name = "btnLammoi";
        btnLammoi.Size = new Size(98, 29);
        btnLammoi.TabIndex = 6;
        btnLammoi.Text = "Làm Mới";
        btnLammoi.UseVisualStyleBackColor = false;
        btnLammoi.Click += btnLammoi_Click;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Font = new Font("Cambria", 11.25F, FontStyle.Bold);
        label1.Location = new Point(11, 85);
        label1.Name = "label1";
        label1.Size = new Size(104, 17);
        label1.TabIndex = 7;
        label1.Text = "Tên Sản Phẩm";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Font = new Font("Cambria", 11.25F, FontStyle.Bold);
        label2.Location = new Point(11, 208);
        label2.Name = "label2";
        label2.Size = new Size(71, 17);
        label2.TabIndex = 8;
        label2.Text = "Số lượng";
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Font = new Font("Cambria", 11.25F, FontStyle.Bold);
        label3.Location = new Point(12, 146);
        label3.Name = "label3";
        label3.Size = new Size(107, 17);
        label3.TabIndex = 9;
        label3.Text = "Loại sản phẩm";
        // 
        // panel1
        // 
        panel1.BackColor = Color.PapayaWhip;
        panel1.Controls.Add(panel4);
        panel1.Controls.Add(panel3);
        panel1.Controls.Add(pictureBox1);
        panel1.Dock = DockStyle.Left;
        panel1.Location = new Point(0, 0);
        panel1.Name = "panel1";
        panel1.Size = new Size(279, 399);
        panel1.TabIndex = 10;
        // 
        // panel4
        // 
        panel4.BackColor = Color.PapayaWhip;
        panel4.Controls.Add(textBox1);
        panel4.Controls.Add(label1);
        panel4.Controls.Add(label3);
        panel4.Controls.Add(groupBox1);
        panel4.Controls.Add(cbt1);
        panel4.Controls.Add(numericUpDown1);
        panel4.Controls.Add(label2);
        panel4.Dock = DockStyle.Bottom;
        panel4.Location = new Point(0, 118);
        panel4.Name = "panel4";
        panel4.Size = new Size(279, 238);
        panel4.TabIndex = 13;
        // 
        // groupBox1
        // 
        groupBox1.BackColor = Color.PapayaWhip;
        groupBox1.Controls.Add(radioButton2);
        groupBox1.Controls.Add(radioButton1);
        groupBox1.Location = new Point(11, 21);
        groupBox1.Name = "groupBox1";
        groupBox1.Size = new Size(247, 45);
        groupBox1.TabIndex = 11;
        groupBox1.TabStop = false;
        groupBox1.Text = "Tình trạng";
        // 
        // radioButton2
        // 
        radioButton2.AutoSize = true;
        radioButton2.Location = new Point(147, 20);
        radioButton2.Name = "radioButton2";
        radioButton2.Size = new Size(76, 19);
        radioButton2.TabIndex = 12;
        radioButton2.TabStop = true;
        radioButton2.Text = "Hết Hàng";
        radioButton2.UseVisualStyleBackColor = true;
        // 
        // radioButton1
        // 
        radioButton1.AutoSize = true;
        radioButton1.Location = new Point(16, 20);
        radioButton1.Name = "radioButton1";
        radioButton1.Size = new Size(77, 19);
        radioButton1.TabIndex = 11;
        radioButton1.TabStop = true;
        radioButton1.Text = "Còn hàng";
        radioButton1.UseVisualStyleBackColor = true;
        // 
        // panel3
        // 
        panel3.Controls.Add(btnXoa);
        panel3.Controls.Add(btnLuu);
        panel3.Controls.Add(btnLammoi);
        panel3.Dock = DockStyle.Bottom;
        panel3.Location = new Point(0, 356);
        panel3.Name = "panel3";
        panel3.Size = new Size(279, 43);
        panel3.TabIndex = 12;
        // 
        // pictureBox1
        // 
        pictureBox1.Dock = DockStyle.Top;
        errorProvider1.SetIconAlignment(pictureBox1, ErrorIconAlignment.MiddleLeft);
        pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
        pictureBox1.Location = new Point(0, 0);
        pictureBox1.Name = "pictureBox1";
        pictureBox1.Size = new Size(279, 81);
        pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBox1.TabIndex = 5;
        pictureBox1.TabStop = false;
        // 
        // panel2
        // 
        panel2.BackColor = SystemColors.Window;
        panel2.Controls.Add(statusStrip1);
        panel2.Controls.Add(dataGridView1);
        panel2.Dock = DockStyle.Fill;
        panel2.Location = new Point(279, 0);
        panel2.Name = "panel2";
        panel2.Size = new Size(405, 399);
        panel2.TabIndex = 11;
        // 
        // statusStrip1
        // 
        statusStrip1.ImageScalingSize = new Size(20, 20);
        statusStrip1.Items.AddRange(new ToolStripItem[] { lblTotalProduct });
        statusStrip1.Location = new Point(0, 377);
        statusStrip1.Name = "statusStrip1";
        statusStrip1.Padding = new Padding(1, 0, 12, 0);
        statusStrip1.Size = new Size(405, 22);
        statusStrip1.TabIndex = 5;
        statusStrip1.Text = "statusStrip1";
        // 
        // lblTotalProduct
        // 
        lblTotalProduct.Name = "lblTotalProduct";
        lblTotalProduct.Size = new Size(83, 17);
        lblTotalProduct.Text = "Tổng số lượng";
        // 
        // errorProvider1
        // 
        errorProvider1.ContainerControl = this;
        // 
        // BaiTap1_C2
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = SystemColors.InactiveCaption;
        ClientSize = new Size(684, 399);
        Controls.Add(panel2);
        Controls.Add(panel1);
        Name = "BaiTap1_C2";
        Text = "Form1";
        ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
        panel1.ResumeLayout(false);
        panel4.ResumeLayout(false);
        panel4.PerformLayout();
        groupBox1.ResumeLayout(false);
        groupBox1.PerformLayout();
        panel3.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
        panel2.ResumeLayout(false);
        panel2.PerformLayout();
        statusStrip1.ResumeLayout(false);
        statusStrip1.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
        ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ComboBox cbt1;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLammoi;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvgTenSanPham;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvgSegment;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvgNb;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dvgstate;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblTotalProduct;
    private Panel panel3;
    private Panel panel4;
}


