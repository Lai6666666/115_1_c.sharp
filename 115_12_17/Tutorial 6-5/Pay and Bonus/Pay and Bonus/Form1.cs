using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pay_and_Bonus
{
    public partial class Form1 : Form
    {
        // 設定退休金提撥比例。
        private const decimal CONTRIB_RATE = 0.05m;

        public Form1()
        {
            InitializeComponent();
        }

        // InputIsValid 方法會轉換使用者輸入，並將結果存入參考參數。
        // 轉換成功時回傳 true，否則回傳 false。
        

        private void calculateButton_Click(object sender, EventArgs e)
        {
           decimal grossPay; // 儲存總薪資。
            decimal bonus; // 儲存獎金金額。
            // 驗證使用者輸入。
            if (InputIsValid(out grossPay, out bonus))
            {
                // 計算退休金提撥金額。
                decimal contribution = (grossPay + bonus) * CONTRIB_RATE;
                // 顯示結果。
                contributionLabel.Text = contribution.ToString("c");
            }
            else
            {
                // 顯示錯誤訊息。
                MessageBox.Show("請輸入有效的數字。", "輸入錯誤");
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉視窗。
            this.Close();
        }

        private void grossPayTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void contributionLabel_Click(object sender, EventArgs e)
        {

        }

        private void bonusTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
