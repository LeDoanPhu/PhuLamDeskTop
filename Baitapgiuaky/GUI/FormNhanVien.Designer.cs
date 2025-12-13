namespace Nhanvien
{
    partial class FormNhanVIen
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
            lbID = new Label();
            lbDiachi = new Label();
            lbNs = new Label();
            lbName = new Label();
            panel1 = new Panel();
            btnAdjust = new Button();
            btnDel = new Button();
            btnAdd = new Button();
            grbSex = new GroupBox();
            radioNam = new RadioButton();
            radioNu = new RadioButton();
            txtAddress = new TextBox();
            Ngs = new DateTimePicker();
            txtName_Nv = new TextBox();
            txtID_Nv = new TextBox();
            dvgQLNV = new DataGridView();
            manv = new DataGridViewTextBoxColumn();
            tennv = new DataGridViewTextBoxColumn();
            BirthofDate = new DataGridViewTextBoxColumn();
            Sex = new DataGridViewTextBoxColumn();
            address = new DataGridViewTextBoxColumn();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            panel1.SuspendLayout();
            grbSex.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dvgQLNV).BeginInit();
            SuspendLayout();
            // 
            // lbID
            // 
            lbID.AutoSize = true;
            lbID.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbID.Location = new Point(12, 9);
            lbID.Name = "lbID";
            lbID.Size = new Size(84, 15);
            lbID.TabIndex = 0;
            lbID.Text = "Mã Nhân Viên";
            lbID.Click += lbID_Click;
            // 
            // lbDiachi
            // 
            lbDiachi.AutoSize = true;
            lbDiachi.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lbDiachi.Location = new Point(270, 66);
            lbDiachi.Name = "lbDiachi";
            lbDiachi.Size = new Size(45, 15);
            lbDiachi.TabIndex = 3;
            lbDiachi.Text = "Địa Chỉ";
            // 
            // lbNs
            // 
            lbNs.AutoSize = true;
            lbNs.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lbNs.Location = new Point(270, 9);
            lbNs.Name = "lbNs";
            lbNs.Size = new Size(62, 15);
            lbNs.TabIndex = 4;
            lbNs.Text = "Ngày Sinh";
            // 
            // lbName
            // 
            lbName.AutoSize = true;
            lbName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbName.Location = new Point(15, 66);
            lbName.Name = "lbName";
            lbName.Size = new Size(87, 15);
            lbName.TabIndex = 5;
            lbName.Text = "Tên Nhân Viên";
            // 
            // panel1
            // 
            panel1.BackColor = Color.PapayaWhip;
            panel1.Controls.Add(btnAdjust);
            panel1.Controls.Add(btnDel);
            panel1.Controls.Add(btnAdd);
            panel1.Controls.Add(grbSex);
            panel1.Controls.Add(txtAddress);
            panel1.Controls.Add(Ngs);
            panel1.Controls.Add(lbDiachi);
            panel1.Controls.Add(txtName_Nv);
            panel1.Controls.Add(txtID_Nv);
            panel1.Controls.Add(lbID);
            panel1.Controls.Add(lbNs);
            panel1.Controls.Add(lbName);
            panel1.Dock = DockStyle.Top;
            panel1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(734, 121);
            panel1.TabIndex = 6;
            // 
            // btnAdjust
            // 
            btnAdjust.BackColor = Color.Snow;
            btnAdjust.FlatStyle = FlatStyle.Popup;
            btnAdjust.Location = new Point(631, 89);
            btnAdjust.Name = "btnAdjust";
            btnAdjust.Size = new Size(69, 22);
            btnAdjust.TabIndex = 15;
            btnAdjust.Text = "Sửa";
            btnAdjust.UseVisualStyleBackColor = false;
            btnAdjust.Click += btnAdjust_Click;
            // 
            // btnDel
            // 
            btnDel.BackColor = Color.Snow;
            btnDel.FlatStyle = FlatStyle.Popup;
            btnDel.Location = new Point(631, 54);
            btnDel.Name = "btnDel";
            btnDel.Size = new Size(69, 22);
            btnDel.TabIndex = 14;
            btnDel.Text = "Xóa";
            btnDel.UseVisualStyleBackColor = false;
            btnDel.Click += btnDel_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Snow;
            btnAdd.FlatStyle = FlatStyle.Popup;
            btnAdd.Location = new Point(631, 14);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(69, 22);
            btnAdd.TabIndex = 13;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // grbSex
            // 
            grbSex.Controls.Add(radioNam);
            grbSex.Controls.Add(radioNu);
            grbSex.Location = new Point(513, 24);
            grbSex.Name = "grbSex";
            grbSex.Size = new Size(91, 79);
            grbSex.TabIndex = 12;
            grbSex.TabStop = false;
            grbSex.Text = "Giới Tính";
            // 
            // radioNam
            // 
            radioNam.AutoSize = true;
            radioNam.Location = new Point(17, 20);
            radioNam.Name = "radioNam";
            radioNam.Size = new Size(51, 19);
            radioNam.TabIndex = 10;
            radioNam.TabStop = true;
            radioNam.Text = "Nam";
            radioNam.UseVisualStyleBackColor = true;
            radioNam.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // radioNu
            // 
            radioNu.AutoSize = true;
            radioNu.Location = new Point(17, 42);
            radioNu.Name = "radioNu";
            radioNu.Size = new Size(42, 19);
            radioNu.TabIndex = 11;
            radioNu.TabStop = true;
            radioNu.Text = "Nữ";
            radioNu.UseVisualStyleBackColor = true;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(268, 88);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(220, 23);
            txtAddress.TabIndex = 9;
            // 
            // Ngs
            // 
            Ngs.Location = new Point(267, 29);
            Ngs.Name = "Ngs";
            Ngs.Size = new Size(220, 23);
            Ngs.TabIndex = 8;
            // 
            // txtName_Nv
            // 
            txtName_Nv.Location = new Point(12, 88);
            txtName_Nv.Name = "txtName_Nv";
            txtName_Nv.Size = new Size(226, 23);
            txtName_Nv.TabIndex = 7;
            // 
            // txtID_Nv
            // 
            txtID_Nv.Location = new Point(12, 30);
            txtID_Nv.Name = "txtID_Nv";
            txtID_Nv.Size = new Size(226, 23);
            txtID_Nv.TabIndex = 6;
            // 
            // dvgQLNV
            // 
            dvgQLNV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dvgQLNV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgQLNV.Columns.AddRange(new DataGridViewColumn[] { manv, tennv, BirthofDate, Sex, address });
            dvgQLNV.Dock = DockStyle.Bottom;
            dvgQLNV.Location = new Point(0, 127);
            dvgQLNV.Name = "dvgQLNV";
            dvgQLNV.ReadOnly = true;
            dvgQLNV.RowHeadersWidth = 51;
            dvgQLNV.RowTemplate.Height = 24;
            dvgQLNV.Size = new Size(734, 304);
            dvgQLNV.TabIndex = 7;
            dvgQLNV.CellClick += dataGridView1_CellContentClick;
            dvgQLNV.CellContentClick += dataGridView1_CellContentClick;
            // 
            // manv
            // 
            manv.HeaderText = "Mã Nhân Viên";
            manv.MinimumWidth = 6;
            manv.Name = "manv";
            manv.ReadOnly = true;
            // 
            // tennv
            // 
            tennv.HeaderText = "Tên Nhân Viên";
            tennv.MinimumWidth = 6;
            tennv.Name = "tennv";
            tennv.ReadOnly = true;
            // 
            // BirthofDate
            // 
            BirthofDate.HeaderText = "Ngày Sinh";
            BirthofDate.MinimumWidth = 6;
            BirthofDate.Name = "BirthofDate";
            BirthofDate.ReadOnly = true;
            // 
            // Sex
            // 
            Sex.HeaderText = "Giới Tính";
            Sex.MinimumWidth = 6;
            Sex.Name = "Sex";
            Sex.ReadOnly = true;
            // 
            // address
            // 
            address.HeaderText = "Địa Chỉ";
            address.MinimumWidth = 6;
            address.Name = "address";
            address.ReadOnly = true;
            // 
            // FormNhanVIen
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(734, 431);
            Controls.Add(dvgQLNV);
            Controls.Add(panel1);
            Name = "FormNhanVIen";
            Text = "Nhân Viên";
            Load += FormNhanVIen_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            grbSex.ResumeLayout(false);
            grbSex.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dvgQLNV).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbID;
        private System.Windows.Forms.Label lbDiachi;
        private System.Windows.Forms.Label lbNs;
        private System.Windows.Forms.Label lbName;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtName_Nv;
        private System.Windows.Forms.TextBox txtID_Nv;
        private System.Windows.Forms.DateTimePicker Ngs;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.GroupBox grbSex;
        private System.Windows.Forms.RadioButton radioNu;
        private System.Windows.Forms.RadioButton radioNam;
        private System.Windows.Forms.Button btnAdjust;
        private System.Windows.Forms.Button btnDel;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DataGridView dvgQLNV;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.DataGridViewTextBoxColumn manv;
        private System.Windows.Forms.DataGridViewTextBoxColumn tennv;
        private System.Windows.Forms.DataGridViewTextBoxColumn BirthofDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Sex;
        private System.Windows.Forms.DataGridViewTextBoxColumn address;
    }
}