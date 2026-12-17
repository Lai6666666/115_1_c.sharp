using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cups_To_Ounces
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            // 建立表單上的所有控制項。
            InitializeComponent();
        }

        private void convertButton_Click(object sender, EventArgs e)
        {
            double cups;// 此處執行杯數轉換為液量盎司的功能。
            if (double.TryParse(cupsTextBox.Text, out cups))
            {
                double ounces = cups to ounces(cups);
                ouncesLabel.Text = ounces.ToString("F2");
            }
            else
            {
                MessageBox.Show("請輸入有效的數字。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private double cups to ounces(double cups)
        {
            // 1 杯 = 8 液量盎司
            return cups * 8;
        }
        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉目前的表單。
            this.Close();
        }
    }
}
