namespace BaiTap3_4
{
    partial class FormMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            menuStrip1 = new MenuStrip();
            hethongtlstrip = new ToolStripMenuItem();
            DNtoolstrip = new ToolStripMenuItem();
            DXtoolstrip = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            ThoatToolStrip = new ToolStripMenuItem();
            QLtoolstrip = new ToolStripMenuItem();
            Nvtoolstrip = new ToolStripMenuItem();
            Sptoolstrip = new ToolStripMenuItem();
            HDtoolstrip = new ToolStripMenuItem();
            Trogiuptlstrip = new ToolStripMenuItem();
            giớiThiệuToolStripMenuItem = new ToolStripMenuItem();
            liênHệToolStripMenuItem = new ToolStripMenuItem();
            tựHọcLMSToolStripMenuItem = new ToolStripMenuItem();
            bàiTậpTrongLMSToolStripMenuItem = new ToolStripMenuItem();
            contextMenuStrip1 = new ContextMenuStrip(components);
            toolStrip1 = new ToolStrip();
            btnDangNhap = new ToolStripButton();
            btnDangXuat = new ToolStripButton();
            btnThoat = new ToolStripButton();
            btnNhanVien = new ToolStripButton();
            btnSanPham = new ToolStripButton();
            btnHoaDon = new ToolStripButton();
            btnTrogiup = new ToolStripButton();
            btnLienHe = new ToolStripButton();
            statusStripForm = new StatusStrip();
            lbUser = new ToolStripStatusLabel();
            lbForm = new ToolStripStatusLabel();
            lbThoigian = new ToolStripStatusLabel();
            timer1 = new System.Windows.Forms.Timer(components);
            notifyIcon1 = new NotifyIcon(components);
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            statusStripForm.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = SystemColors.ActiveCaption;
            menuStrip1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { hethongtlstrip, QLtoolstrip, Trogiuptlstrip, tựHọcLMSToolStripMenuItem, bàiTậpTrongLMSToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(5, 2, 0, 2);
            menuStrip1.Size = new Size(736, 27);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // hethongtlstrip
            // 
            hethongtlstrip.DropDownItems.AddRange(new ToolStripItem[] { DNtoolstrip, DXtoolstrip, toolStripMenuItem1, ThoatToolStrip });
            hethongtlstrip.Font = new Font("Segoe UI Light", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            hethongtlstrip.Margin = new Padding(0, 0, 30, 0);
            hethongtlstrip.Name = "hethongtlstrip";
            hethongtlstrip.Size = new Size(78, 23);
            hethongtlstrip.Text = "Hệ Thống";
            // 
            // DNtoolstrip
            // 
            DNtoolstrip.Name = "DNtoolstrip";
            DNtoolstrip.ShortcutKeys = Keys.Alt | Keys.F1;
            DNtoolstrip.Size = new Size(188, 24);
            DNtoolstrip.Text = "Đăng nhập";
            DNtoolstrip.Click += DNtoolstrip_Click;
            // 
            // DXtoolstrip
            // 
            DXtoolstrip.Name = "DXtoolstrip";
            DXtoolstrip.ShortcutKeys = Keys.Alt | Keys.F2;
            DXtoolstrip.Size = new Size(188, 24);
            DXtoolstrip.Text = "Đăng xuất";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(185, 6);
            // 
            // ThoatToolStrip
            // 
            ThoatToolStrip.Name = "ThoatToolStrip";
            ThoatToolStrip.ShortcutKeys = Keys.Alt | Keys.F3;
            ThoatToolStrip.Size = new Size(188, 24);
            ThoatToolStrip.Text = "Thoát";
            // 
            // QLtoolstrip
            // 
            QLtoolstrip.DropDownItems.AddRange(new ToolStripItem[] { Nvtoolstrip, Sptoolstrip, HDtoolstrip });
            QLtoolstrip.Enabled = false;
            QLtoolstrip.Font = new Font("Segoe UI Light", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            QLtoolstrip.Margin = new Padding(0, 0, 30, 0);
            QLtoolstrip.Name = "QLtoolstrip";
            QLtoolstrip.Size = new Size(66, 23);
            QLtoolstrip.Text = "Quản lý";
            // 
            // Nvtoolstrip
            // 
            Nvtoolstrip.Name = "Nvtoolstrip";
            Nvtoolstrip.ShortcutKeys = Keys.Control | Keys.F10;
            Nvtoolstrip.Size = new Size(196, 24);
            Nvtoolstrip.Text = "Nhân Viên";
            Nvtoolstrip.Click += Nvtoolstrip_Click;
            // 
            // Sptoolstrip
            // 
            Sptoolstrip.Name = "Sptoolstrip";
            Sptoolstrip.ShortcutKeys = Keys.Control | Keys.F11;
            Sptoolstrip.Size = new Size(196, 24);
            Sptoolstrip.Text = "Sản Phẩm";
            Sptoolstrip.Click += Sptoolstrip_Click;
            // 
            // HDtoolstrip
            // 
            HDtoolstrip.Name = "HDtoolstrip";
            HDtoolstrip.ShortcutKeys = Keys.Control | Keys.F12;
            HDtoolstrip.Size = new Size(196, 24);
            HDtoolstrip.Text = "Hóa Đơn";
            HDtoolstrip.Click += HDtoolstrip_Click;
            // 
            // Trogiuptlstrip
            // 
            Trogiuptlstrip.DropDownItems.AddRange(new ToolStripItem[] { giớiThiệuToolStripMenuItem, liênHệToolStripMenuItem });
            Trogiuptlstrip.Enabled = false;
            Trogiuptlstrip.Font = new Font("Segoe UI Light", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Trogiuptlstrip.Name = "Trogiuptlstrip";
            Trogiuptlstrip.Size = new Size(69, 23);
            Trogiuptlstrip.Text = "Trợ giúp";
            // 
            // giớiThiệuToolStripMenuItem
            // 
            giớiThiệuToolStripMenuItem.AccessibleRole = AccessibleRole.OutlineButton;
            giớiThiệuToolStripMenuItem.Name = "giớiThiệuToolStripMenuItem";
            giớiThiệuToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.F14;
            giớiThiệuToolStripMenuItem.Size = new Size(191, 24);
            giớiThiệuToolStripMenuItem.Text = "Giới thiệu";
            // 
            // liênHệToolStripMenuItem
            // 
            liênHệToolStripMenuItem.Name = "liênHệToolStripMenuItem";
            liênHệToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.F15;
            liênHệToolStripMenuItem.Size = new Size(191, 24);
            liênHệToolStripMenuItem.Text = "Liên hệ";
            // 
            // tựHọcLMSToolStripMenuItem
            // 
            tựHọcLMSToolStripMenuItem.Enabled = false;
            tựHọcLMSToolStripMenuItem.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 163);
            tựHọcLMSToolStripMenuItem.Margin = new Padding(4, 0, 4, 0);
            tựHọcLMSToolStripMenuItem.Name = "tựHọcLMSToolStripMenuItem";
            tựHọcLMSToolStripMenuItem.Size = new Size(89, 23);
            tựHọcLMSToolStripMenuItem.Text = "Tự học LMS";
            // 
            // bàiTậpTrongLMSToolStripMenuItem
            // 
            bàiTậpTrongLMSToolStripMenuItem.Enabled = false;
            bàiTậpTrongLMSToolStripMenuItem.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 163);
            bàiTậpTrongLMSToolStripMenuItem.Margin = new Padding(4, 0, 4, 0);
            bàiTậpTrongLMSToolStripMenuItem.Name = "bàiTậpTrongLMSToolStripMenuItem";
            bàiTậpTrongLMSToolStripMenuItem.Size = new Size(125, 23);
            bàiTậpTrongLMSToolStripMenuItem.Text = "Bài tập trong LMS";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnDangNhap, btnDangXuat, btnThoat, btnNhanVien, btnSanPham, btnHoaDon, btnTrogiup, btnLienHe });
            toolStrip1.Location = new Point(0, 27);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(736, 27);
            toolStrip1.TabIndex = 3;
            toolStrip1.Text = "toolStrip1";
            // 
            // btnDangNhap
            // 
            btnDangNhap.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnDangNhap.Image = (Image)resources.GetObject("btnDangNhap.Image");
            btnDangNhap.ImageTransparentColor = Color.Magenta;
            btnDangNhap.Margin = new Padding(0, 1, 10, 2);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(24, 24);
            btnDangNhap.Text = "toolStripButton1";
            // 
            // btnDangXuat
            // 
            btnDangXuat.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnDangXuat.Image = (Image)resources.GetObject("btnDangXuat.Image");
            btnDangXuat.ImageTransparentColor = Color.Magenta;
            btnDangXuat.Margin = new Padding(0, 1, 10, 2);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(24, 24);
            btnDangXuat.Text = "toolStripButton2";
            // 
            // btnThoat
            // 
            btnThoat.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnThoat.Image = (Image)resources.GetObject("btnThoat.Image");
            btnThoat.ImageTransparentColor = Color.Magenta;
            btnThoat.Margin = new Padding(0, 1, 10, 2);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(24, 24);
            btnThoat.Text = "toolStripButton3";
            // 
            // btnNhanVien
            // 
            btnNhanVien.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnNhanVien.Image = (Image)resources.GetObject("btnNhanVien.Image");
            btnNhanVien.ImageTransparentColor = Color.Magenta;
            btnNhanVien.Margin = new Padding(0, 1, 10, 2);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Size = new Size(24, 24);
            btnNhanVien.Text = "toolStripButton4";
            // 
            // btnSanPham
            // 
            btnSanPham.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnSanPham.Image = (Image)resources.GetObject("btnSanPham.Image");
            btnSanPham.ImageTransparentColor = Color.Magenta;
            btnSanPham.Margin = new Padding(0, 1, 10, 2);
            btnSanPham.Name = "btnSanPham";
            btnSanPham.Size = new Size(24, 24);
            btnSanPham.Text = "toolStripButton5";
            // 
            // btnHoaDon
            // 
            btnHoaDon.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnHoaDon.Image = (Image)resources.GetObject("btnHoaDon.Image");
            btnHoaDon.ImageTransparentColor = Color.Magenta;
            btnHoaDon.Margin = new Padding(0, 1, 10, 2);
            btnHoaDon.Name = "btnHoaDon";
            btnHoaDon.Size = new Size(24, 24);
            btnHoaDon.Text = "toolStripButton6";
            // 
            // btnTrogiup
            // 
            btnTrogiup.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnTrogiup.Image = (Image)resources.GetObject("btnTrogiup.Image");
            btnTrogiup.ImageTransparentColor = Color.Magenta;
            btnTrogiup.Margin = new Padding(0, 1, 10, 2);
            btnTrogiup.Name = "btnTrogiup";
            btnTrogiup.Size = new Size(24, 24);
            btnTrogiup.Text = "toolStripButton7";
            // 
            // btnLienHe
            // 
            btnLienHe.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnLienHe.Image = (Image)resources.GetObject("btnLienHe.Image");
            btnLienHe.ImageTransparentColor = Color.Magenta;
            btnLienHe.Name = "btnLienHe";
            btnLienHe.Size = new Size(24, 24);
            btnLienHe.Text = "toolStripButton8";
            // 
            // statusStripForm
            // 
            statusStripForm.ImageScalingSize = new Size(20, 20);
            statusStripForm.Items.AddRange(new ToolStripItem[] { lbUser, lbForm, lbThoigian });
            statusStripForm.Location = new Point(0, 477);
            statusStripForm.Name = "statusStripForm";
            statusStripForm.Padding = new Padding(1, 0, 12, 0);
            statusStripForm.Size = new Size(736, 22);
            statusStripForm.TabIndex = 4;
            statusStripForm.Text = "statusStrip1";
            // 
            // lbUser
            // 
            lbUser.Margin = new Padding(0, 4, 20, 2);
            lbUser.Name = "lbUser";
            lbUser.Size = new Size(90, 16);
            lbUser.Text = "Tên người dùng";
            // 
            // lbForm
            // 
            lbForm.Margin = new Padding(0, 4, 20, 2);
            lbForm.Name = "lbForm";
            lbForm.Size = new Size(35, 16);
            lbForm.Text = "Form";
            // 
            // lbThoigian
            // 
            lbThoigian.Name = "lbThoigian";
            lbThoigian.Size = new Size(107, 17);
            lbThoigian.Text = "Thời gian hệ thống";
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // notifyIcon1
            // 
            notifyIcon1.Icon = (Icon)resources.GetObject("notifyIcon1.Icon");
            notifyIcon1.Text = "notifyIcon1";
            notifyIcon1.Visible = true;
            notifyIcon1.MouseDoubleClick += notifyIcon1_MouseDoubleClick;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(736, 499);
            Controls.Add(statusStripForm);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "FormMain";
            Text = "Form Main";
            Load += FormMain_Load;
            Resize += FormMain_Resize_1;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            statusStripForm.ResumeLayout(false);
            statusStripForm.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem hethongtlstrip;
        private System.Windows.Forms.ToolStripMenuItem DNtoolstrip;
        private System.Windows.Forms.ToolStripMenuItem DXtoolstrip;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem ThoatToolStrip;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem QLtoolstrip;
        private System.Windows.Forms.ToolStripMenuItem Nvtoolstrip;
        private System.Windows.Forms.ToolStripMenuItem Sptoolstrip;
        private System.Windows.Forms.ToolStripMenuItem HDtoolstrip;
        private System.Windows.Forms.ToolStripMenuItem Trogiuptlstrip;
        private System.Windows.Forms.ToolStripMenuItem giớiThiệuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem liênHệToolStripMenuItem;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btnDangNhap;
        private System.Windows.Forms.ToolStripButton btnDangXuat;
        private System.Windows.Forms.ToolStripButton btnThoat;
        private System.Windows.Forms.ToolStripButton btnNhanVien;
        private System.Windows.Forms.ToolStripButton btnSanPham;
        private System.Windows.Forms.ToolStripButton btnHoaDon;
        private System.Windows.Forms.ToolStripButton btnTrogiup;
        private System.Windows.Forms.ToolStripButton btnLienHe;
        private System.Windows.Forms.StatusStrip statusStripForm;
        private System.Windows.Forms.ToolStripStatusLabel lbUser;
        private System.Windows.Forms.ToolStripStatusLabel lbForm;
        private System.Windows.Forms.ToolStripStatusLabel lbThoigian;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private ToolStripMenuItem tựHọcLMSToolStripMenuItem;
        private ToolStripMenuItem bàiTậpTrongLMSToolStripMenuItem;
    }
}

