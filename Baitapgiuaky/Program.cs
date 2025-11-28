
using Baitapgiuaky.GUI;
using System;
using System.Windows.Forms;


namespace Baitapgiuaky
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Mở form đăng nhập trước
            FormDangNhap login = new FormDangNhap();

            // Nếu đăng nhập thành công → trả về true
            if (login.ShowDialog() == DialogResult.OK)
            {
                // Mở form trang chủ
                Application.Run(new FormTrangChu());
            }
            else
            {
                // Thoát nếu đăng nhập thất bại hoặc nhấn Cancel
                Application.Exit();
            }


        }
    }
}