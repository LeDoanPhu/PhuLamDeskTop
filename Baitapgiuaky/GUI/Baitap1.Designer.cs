namespace desktopb1
{
    partial class BaiTap1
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
            btnHienThi = new Button();
            btnThoat = new Button();
            txtNoiDung = new TextBox();
            txtText = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnHienThi
            // 
            btnHienThi.Font = new Font("Cambria", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnHienThi.Location = new Point(57, 164);
            btnHienThi.Name = "btnHienThi";
            btnHienThi.Size = new Size(130, 33);
            btnHienThi.TabIndex = 0;
            btnHienThi.Text = "Hiển thị";
            btnHienThi.UseVisualStyleBackColor = true;
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Cambria", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnThoat.Location = new Point(301, 164);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(130, 33);
            btnThoat.TabIndex = 1;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // txtNoiDung
            // 
            txtNoiDung.Font = new Font("Segoe Script", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            txtNoiDung.Location = new Point(57, 97);
            txtNoiDung.Name = "txtNoiDung";
            txtNoiDung.Size = new Size(374, 44);
            txtNoiDung.TabIndex = 2;
            txtNoiDung.TextAlign = HorizontalAlignment.Center;
            txtNoiDung.TextChanged += txtNoiDung_TextChanged;
            // 
            // txtText
            // 
            txtText.AutoSize = true;
            txtText.Location = new Point(517, 209);
            txtText.MaximumSize = new Size(20, 30);
            txtText.Name = "txtText";
            txtText.Size = new Size(0, 19);
            txtText.TabIndex = 3;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Baitapgiuaky.Resource1.Logo_Đại_học_UEH_cũ_trước_ngày_27_tháng_10_năm_2021;
            pictureBox1.Location = new Point(170, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(163, 73);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // BaiTap1
            // 
            BackColor = Color.MintCream;
            ClientSize = new Size(522, 245);
            Controls.Add(pictureBox1);
            Controls.Add(txtText);
            Controls.Add(txtNoiDung);
            Controls.Add(btnThoat);
            Controls.Add(btnHienThi);
            Font = new Font("Gigi", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "BaiTap1";
            Text = "Bài tập 1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btnHienThi;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.TextBox txtNoiDung;
        private System.Windows.Forms.Label txtText;
        private PictureBox pictureBox1;
    }
}

