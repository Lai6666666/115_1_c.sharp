using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Cups_To_Ounces
{
    static class Program
    {
        /// <summary>
        /// 應用程式的進入點。
        /// </summary>
        [STAThread]
        static void Main()
        {
            // 啟用 Windows Forms 的視覺樣式。
            Application.EnableVisualStyles();
            // 使用預設的文字呈現方式。
            Application.SetCompatibleTextRenderingDefault(false);
            // 啟動主表單。
            Application.Run(new Form1());
        }
    }
}
