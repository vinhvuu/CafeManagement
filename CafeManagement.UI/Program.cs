using System;
using System.Windows.Forms;

namespace CafeManagement.UI
{
    internal static class Program
    {
        /// <summary>
        ///  Điểm khởi chạy ứng dụng
        /// </summary>
        [STAThread]
        static void Main()
        {
            // .NET 6+ (nếu dùng .NET Framework thì bỏ dòng này)
            ApplicationConfiguration.Initialize();

            // Mở form đăng nhập trước
            Application.Run(new FrmLogin());
        }
    }
}
