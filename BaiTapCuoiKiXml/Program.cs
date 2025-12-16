using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using BaiTapCuoiKiXml.Forms;

namespace BaiTapCuoiKiXml
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Hiển thị form đăng nhập trước
            using (var loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    // Nếu đăng nhập thành công, mở form chính
                    Application.Run(new Form1());
                }
                else
                {
                    // Nếu đăng nhập thất bại hoặc đóng form, thoát ứng dụng
                    Application.Exit();
                }
            }
        }
    }
}
