using System.Windows.Forms;
using System;

namespace PrintShop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            // 建立表單上的所有控制項與初始畫面。
            InitializeComponent();
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            // 讀取張數文字，並確認是否能轉換成整數。
            int copies;
            bool isValid = int.TryParse(textBoxCopies.Text, out copies);

            // 張數必須是 1 到 100 之間的整數。
            if (!isValid || copies < 1 || copies > 100)
            {
                // 輸入錯誤時顯示提示，並清除上一次的計算結果。
                labelError.Text = "請輸入 1 到 100 之間的整數。";
                labelUnitPrice.Text = "—";
                labelBindingFee.Text = "—";
                labelTotal.Text = "—";
                return;
            }

            // 根據列印類型與張數決定每張單價。
            int unitPrice;
            if (radioButtonBlackWhite.Checked)
            {
                // 黑白列印在 30 張以上時適用優惠單價。
                if (copies >= 30)
                {
                    unitPrice = 1;
                }
                else
                {
                    unitPrice = 2;
                }
            }
            else
            {
                unitPrice = 5;
            }

            // 根據是否勾選裝訂決定裝訂費。
            int bindingFee;
            if (checkBoxBinding.Checked)
            {
                bindingFee = 10;
            }
            else
            {
                bindingFee = 0;
            }

            // 應付金額等於張數乘以每張單價，再加上裝訂費。
            int total = copies * unitPrice + bindingFee;

            // 計算成功時清除錯誤提示，並顯示三項結果。
            labelError.Text = "";
            labelUnitPrice.Text = unitPrice.ToString() + " 元";
            labelBindingFee.Text = bindingFee.ToString() + " 元";
            labelTotal.Text = total.ToString() + " 元";
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            // 清空張數與錯誤提示。
            textBoxCopies.Text = "";
            labelError.Text = "";

            // 還原列印類型與裝訂的初始狀態。
            radioButtonBlackWhite.Checked = true;
            radioButtonColor.Checked = false;
            checkBoxBinding.Checked = false;

            // 將計算結果恢復為尚未試算的狀態。
            labelUnitPrice.Text = "—";
            labelBindingFee.Text = "—";
            labelTotal.Text = "—";
        }

        private void groupBoxPrintType_Enter(object sender, EventArgs e)
        {

        }

        private void textBoxCopies_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelUnitPriceTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
