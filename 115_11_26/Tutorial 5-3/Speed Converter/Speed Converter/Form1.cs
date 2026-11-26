using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Speed_Converter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            // 建立表單並載入元件設定。
            InitializeComponent();
        }

        private void displayButton_Click(object sender, EventArgs e)
        {
            // 設定速度範圍、間隔與換算比例。
            const int START_SPEED = 60;
            const int END_SPEED = 130;
            const int INTERVAL = 10;
            const double CONVERSION_FACTOR = 0.6214;

            int kmh;
            double mph;

            // 清空ListBox。
            outputListBox.Items.Clear();
            // 迴圈計算並顯示速度換算結果。
            for (kmh= START_SPEED; kmh <= END_SPEED; kmh += INTERVAL)
            {
                mph = kmh * CONVERSION_FACTOR;
                // 將換算結果加入ListBox。
                outputListBox.Items.Add($"{kmh} 公里/小時 = {mph:F2} 英里/小時"); // Kmh + " 公里/小時 = " + mph.ToString("F2") + " 英里/小時"
            }

        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉應用程式視窗。
            this.Close();
        }
    }
}