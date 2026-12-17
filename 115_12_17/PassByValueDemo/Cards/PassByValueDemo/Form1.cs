using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PassByValueDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitializeComponent();
        }

        private void originalValueTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void startButton_Click(object sender, EventArgs e)
        {

        }

        private void changingValueContentLabel_Click(object sender, EventArgs e)
        {

        }

        private void startButton_Click_1(object sender, EventArgs e)
        {
            int inputValue;
            if(int.TryParse(originalValueTextBox.Text, out inputValue))
            {
                int modifiedValue = ModifyValue(inputValue);
                modifiedValueOutputLabel.Text = modifiedValue.ToString();
                changingValueContentLabel.Text = inputValue.ToString();
            }
            else
            {
                MessageBox.Show("請輸入有效的整數值。");
            }
        }

        private int ModifyValue(int value)
        {
            // 在這裡實現修改值的邏輯
            return value + 1; // 範例：將值加1
        }
    }
}
