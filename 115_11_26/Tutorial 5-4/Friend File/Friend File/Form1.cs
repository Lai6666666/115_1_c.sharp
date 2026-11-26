using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Friend_File
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void writeNameButton_Click(object sender, EventArgs e)
        {
            try
            {
                StreamWriter outputFile; // 宣告 StreamWriter 物件。

                

                outputFile = File.CreateText("Friend.txt"); // 建立 Friend.txt 檔案。

                outputFile.WriteLine(nameTextBox.Text); // 將使用者輸入的名字寫入檔案。

                outputFile.Close(); // 關閉檔案。

                MessageBox.Show("名字已寫入 Friend.txt 檔案。"); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單。
            this.Close();
        }
    }
}
