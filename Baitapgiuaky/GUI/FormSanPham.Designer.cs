namespace Nhanvien
{
    partial class FormSanPham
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
            System.ComponentModel.BackgroundWorker splitpanelSp;
            TreeNode treeNode1 = new TreeNode("Thực Phẩm");
            TreeNode treeNode2 = new TreeNode("Đồ Uống");
            TreeNode treeNode3 = new TreeNode("Gia Vị");
            TreeNode treeNode4 = new TreeNode("Đồ Gia Dụng");
            splitContainer1 = new SplitContainer();
            txtTonKho = new TextBox();
            lbTK = new Label();
            btnSua = new Button();
            txtGia = new TextBox();
            lbGia = new Label();
            txtTenSanPham = new TextBox();
            lbTenSP = new Label();
            txtMaSanPham = new TextBox();
            lbMaSanPham = new Label();
            btnTao = new Button();
            gpbtnSanPham = new GroupBox();
            btnMockExport = new Button();
            btnExport = new Button();
            btnImport = new Button();
            tvSanPham = new TreeView();
            progressLoad = new ProgressBar();
            lvSanPham = new ListView();
            clMa = new ColumnHeader();
            clTenSanPham = new ColumnHeader();
            clGia = new ColumnHeader();
            clTonKho = new ColumnHeader();
            contextMenuStrip1 = new ContextMenuStrip(components);
            xemChiTiếtToolStripMenuItem = new ToolStripMenuItem();
            xóaSảnPhẩmToolStripMenuItem = new ToolStripMenuItem();
            splitpanelSp = new System.ComponentModel.BackgroundWorker();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            gpbtnSanPham.SuspendLayout();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.BackColor = Color.PapayaWhip;
            splitContainer1.Panel1.Controls.Add(txtTonKho);
            splitContainer1.Panel1.Controls.Add(lbTK);
            splitContainer1.Panel1.Controls.Add(btnSua);
            splitContainer1.Panel1.Controls.Add(txtGia);
            splitContainer1.Panel1.Controls.Add(lbGia);
            splitContainer1.Panel1.Controls.Add(txtTenSanPham);
            splitContainer1.Panel1.Controls.Add(lbTenSP);
            splitContainer1.Panel1.Controls.Add(txtMaSanPham);
            splitContainer1.Panel1.Controls.Add(lbMaSanPham);
            splitContainer1.Panel1.Controls.Add(btnTao);
            splitContainer1.Panel1.Controls.Add(gpbtnSanPham);
            splitContainer1.Panel1.Controls.Add(tvSanPham);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.BackColor = SystemColors.ControlLightLight;
            splitContainer1.Panel2.Controls.Add(progressLoad);
            splitContainer1.Panel2.Controls.Add(lvSanPham);
            splitContainer1.Size = new Size(736, 499);
            splitContainer1.SplitterDistance = 244;
            splitContainer1.TabIndex = 0;
            // 
            // txtTonKho
            // 
            txtTonKho.Location = new Point(21, 398);
            txtTonKho.Name = "txtTonKho";
            txtTonKho.Size = new Size(190, 23);
            txtTonKho.TabIndex = 10;
            // 
            // lbTK
            // 
            lbTK.AutoSize = true;
            lbTK.Location = new Point(24, 379);
            lbTK.Name = "lbTK";
            lbTK.Size = new Size(51, 15);
            lbTK.TabIndex = 9;
            lbTK.Text = "Tồn Kho";
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.PapayaWhip;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Location = new Point(137, 444);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(74, 24);
            btnSua.TabIndex = 8;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // txtGia
            // 
            txtGia.Location = new Point(21, 345);
            txtGia.Name = "txtGia";
            txtGia.Size = new Size(190, 23);
            txtGia.TabIndex = 7;
            // 
            // lbGia
            // 
            lbGia.AutoSize = true;
            lbGia.Location = new Point(24, 327);
            lbGia.Name = "lbGia";
            lbGia.Size = new Size(24, 15);
            lbGia.TabIndex = 6;
            lbGia.Text = "Giá";
            // 
            // txtTenSanPham
            // 
            txtTenSanPham.Location = new Point(20, 294);
            txtTenSanPham.Name = "txtTenSanPham";
            txtTenSanPham.Size = new Size(192, 23);
            txtTenSanPham.TabIndex = 5;
            // 
            // lbTenSP
            // 
            lbTenSP.AutoSize = true;
            lbTenSP.Location = new Point(19, 268);
            lbTenSP.Name = "lbTenSP";
            lbTenSP.Size = new Size(81, 15);
            lbTenSP.TabIndex = 4;
            lbTenSP.Text = "Tên Sản Phẩm";
            // 
            // txtMaSanPham
            // 
            txtMaSanPham.Location = new Point(20, 239);
            txtMaSanPham.Name = "txtMaSanPham";
            txtMaSanPham.Size = new Size(192, 23);
            txtMaSanPham.TabIndex = 2;
            // 
            // lbMaSanPham
            // 
            lbMaSanPham.AutoSize = true;
            lbMaSanPham.Location = new Point(18, 219);
            lbMaSanPham.Name = "lbMaSanPham";
            lbMaSanPham.Size = new Size(80, 15);
            lbMaSanPham.TabIndex = 2;
            lbMaSanPham.Text = "Mã Sản Phẩm";
            // 
            // btnTao
            // 
            btnTao.BackColor = Color.PapayaWhip;
            btnTao.FlatStyle = FlatStyle.Flat;
            btnTao.Location = new Point(21, 444);
            btnTao.Name = "btnTao";
            btnTao.Size = new Size(62, 24);
            btnTao.TabIndex = 2;
            btnTao.Text = "Tạo";
            btnTao.UseVisualStyleBackColor = false;
            btnTao.Click += btnTao_Click;
            // 
            // gpbtnSanPham
            // 
            gpbtnSanPham.BackColor = Color.OldLace;
            gpbtnSanPham.Controls.Add(btnMockExport);
            gpbtnSanPham.Controls.Add(btnExport);
            gpbtnSanPham.Controls.Add(btnImport);
            gpbtnSanPham.Dock = DockStyle.Top;
            gpbtnSanPham.Location = new Point(0, 98);
            gpbtnSanPham.Name = "gpbtnSanPham";
            gpbtnSanPham.Size = new Size(244, 113);
            gpbtnSanPham.TabIndex = 1;
            gpbtnSanPham.TabStop = false;
            // 
            // btnMockExport
            // 
            btnMockExport.BackColor = Color.Snow;
            btnMockExport.FlatStyle = FlatStyle.Flat;
            btnMockExport.Location = new Point(11, 67);
            btnMockExport.Name = "btnMockExport";
            btnMockExport.Size = new Size(201, 33);
            btnMockExport.TabIndex = 3;
            btnMockExport.Text = "Mock Export CSV";
            btnMockExport.UseVisualStyleBackColor = false;
            btnMockExport.Click += btnMockExport_Click;
            // 
            // btnExport
            // 
            btnExport.BackColor = Color.White;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Location = new Point(112, 25);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(99, 33);
            btnExport.TabIndex = 2;
            btnExport.Text = "Export CSV";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;
            // 
            // btnImport
            // 
            btnImport.BackColor = Color.White;
            btnImport.FlatStyle = FlatStyle.Flat;
            btnImport.Location = new Point(12, 25);
            btnImport.Name = "btnImport";
            btnImport.Size = new Size(95, 33);
            btnImport.TabIndex = 1;
            btnImport.Text = "Import CSV";
            btnImport.UseVisualStyleBackColor = false;
            btnImport.Click += btnImport_Click;
            // 
            // tvSanPham
            // 
            tvSanPham.BackColor = Color.PapayaWhip;
            tvSanPham.Dock = DockStyle.Top;
            tvSanPham.Location = new Point(0, 0);
            tvSanPham.Name = "tvSanPham";
            treeNode1.Name = "ndThucPham";
            treeNode1.Text = "Thực Phẩm";
            treeNode2.Name = "ndDoUong";
            treeNode2.Text = "Đồ Uống";
            treeNode3.Name = "ndGiaVi";
            treeNode3.Text = "Gia Vị";
            treeNode4.Name = "ndDoGiaDung";
            treeNode4.Text = "Đồ Gia Dụng";
            tvSanPham.Nodes.AddRange(new TreeNode[] { treeNode1, treeNode2, treeNode3, treeNode4 });
            tvSanPham.Size = new Size(244, 98);
            tvSanPham.TabIndex = 1;
            tvSanPham.AfterSelect += tvSanPham_AfterSelect;
            // 
            // progressLoad
            // 
            progressLoad.Dock = DockStyle.Top;
            progressLoad.Location = new Point(0, 0);
            progressLoad.Name = "progressLoad";
            progressLoad.Size = new Size(488, 18);
            progressLoad.TabIndex = 1;
            // 
            // lvSanPham
            // 
            lvSanPham.Columns.AddRange(new ColumnHeader[] { clMa, clTenSanPham, clGia, clTonKho });
            lvSanPham.ContextMenuStrip = contextMenuStrip1;
            lvSanPham.Dock = DockStyle.Bottom;
            lvSanPham.GridLines = true;
            lvSanPham.Location = new Point(0, 24);
            lvSanPham.Name = "lvSanPham";
            lvSanPham.Size = new Size(488, 475);
            lvSanPham.TabIndex = 0;
            lvSanPham.UseCompatibleStateImageBehavior = false;
            lvSanPham.View = View.Details;
            lvSanPham.Click += lvSanPham_Click;
            // 
            // clMa
            // 
            clMa.Text = "Mã Sản Phẩm";
            // 
            // clTenSanPham
            // 
            clTenSanPham.Text = "Tên Sản Phẩm";
            // 
            // clGia
            // 
            clGia.Text = "Giá";
            // 
            // clTonKho
            // 
            clTonKho.Text = "Tồn Kho";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { xemChiTiếtToolStripMenuItem, xóaSảnPhẩmToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(151, 48);
            // 
            // xemChiTiếtToolStripMenuItem
            // 
            xemChiTiếtToolStripMenuItem.Name = "xemChiTiếtToolStripMenuItem";
            xemChiTiếtToolStripMenuItem.Size = new Size(150, 22);
            xemChiTiếtToolStripMenuItem.Text = "Xem Chi Tiết";
            xemChiTiếtToolStripMenuItem.Click += xemChiTiếtToolStripMenuItem_Click;
            // 
            // xóaSảnPhẩmToolStripMenuItem
            // 
            xóaSảnPhẩmToolStripMenuItem.Name = "xóaSảnPhẩmToolStripMenuItem";
            xóaSảnPhẩmToolStripMenuItem.Size = new Size(150, 22);
            xóaSảnPhẩmToolStripMenuItem.Text = "Xóa Sản Phẩm";
            xóaSảnPhẩmToolStripMenuItem.Click += xóaSảnPhẩmToolStripMenuItem_Click;
            // 
            // FormSanPham
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(736, 499);
            Controls.Add(splitContainer1);
            Name = "FormSanPham";
            Text = "Sản Phẩm";
            Load += FormSanPham_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            gpbtnSanPham.ResumeLayout(false);
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox gpbtnSanPham;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.TreeView tvSanPham;
        private System.Windows.Forms.ListView lvSanPham;
        private System.Windows.Forms.Button btnMockExport;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.ColumnHeader clMa;
        private System.Windows.Forms.ColumnHeader clTenSanPham;
        private System.Windows.Forms.ColumnHeader clGia;
        private System.Windows.Forms.ColumnHeader clTonKho;
        private System.Windows.Forms.ProgressBar progressLoad;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem xemChiTiếtToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem xóaSảnPhẩmToolStripMenuItem;
        private System.Windows.Forms.TextBox txtTonKho;
        private System.Windows.Forms.Label lbTK;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.TextBox txtGia;
        private System.Windows.Forms.Label lbGia;
        private System.Windows.Forms.TextBox txtTenSanPham;
        private System.Windows.Forms.Label lbTenSP;
        private System.Windows.Forms.TextBox txtMaSanPham;
        private System.Windows.Forms.Label lbMaSanPham;
        private System.Windows.Forms.Button btnTao;
    }
}