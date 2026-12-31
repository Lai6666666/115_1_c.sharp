using System;
using System.Windows.Forms;

namespace PrintShop {
    partial class Form1
    {
        private System.Windows.Forms.Label labelCopies;
        private System.Windows.Forms.TextBox textBoxCopies;
        private System.Windows.Forms.GroupBox groupBoxPrintType;
        private System.Windows.Forms.RadioButton radioButtonBlackWhite;
        private System.Windows.Forms.RadioButton radioButtonColor;
        private System.Windows.Forms.CheckBox checkBoxBinding;
        private System.Windows.Forms.Button buttonCalculate;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.Label labelError;
        private System.Windows.Forms.Label labelUnitPriceTitle;
        private System.Windows.Forms.Label labelUnitPrice;
        private System.Windows.Forms.Label labelBindingFeeTitle;
        private System.Windows.Forms.Label labelBindingFee;
        private System.Windows.Forms.Label labelTotalTitle;
        private System.Windows.Forms.Label labelTotal;

        private void InitializeComponent()
        {
            labelCopies = new Label();
            textBoxCopies = new TextBox();
            groupBoxPrintType = new GroupBox();
            radioButtonColor = new RadioButton();
            radioButtonBlackWhite = new RadioButton();
            checkBoxBinding = new CheckBox();
            buttonCalculate = new Button();
            buttonClear = new Button();
            labelError = new Label();
            labelUnitPriceTitle = new Label();
            labelUnitPrice = new Label();
            labelBindingFeeTitle = new Label();
            labelBindingFee = new Label();
            labelTotalTitle = new Label();
            labelTotal = new Label();
            groupBoxPrintType.SuspendLayout();
            SuspendLayout();
            // 
            // labelCopies
            // 
            labelCopies.AutoSize = true;
            labelCopies.Location = new System.Drawing.Point(55, 46);
            labelCopies.Margin = new Padding(5, 0, 5, 0);
            labelCopies.Name = "labelCopies";
            labelCopies.Size = new System.Drawing.Size(64, 23);
            labelCopies.TabIndex = 0;
            labelCopies.Text = "張數：";
            // 
            // textBoxCopies
            // 
            textBoxCopies.Location = new System.Drawing.Point(165, 41);
            textBoxCopies.Margin = new Padding(5);
            textBoxCopies.Name = "textBoxCopies";
            textBoxCopies.Size = new System.Drawing.Size(233, 30);
            textBoxCopies.TabIndex = 1;
            textBoxCopies.TextChanged += textBoxCopies_TextChanged;
            // 
            // groupBoxPrintType
            // 
            groupBoxPrintType.Controls.Add(radioButtonColor);
            groupBoxPrintType.Controls.Add(radioButtonBlackWhite);
            groupBoxPrintType.Location = new System.Drawing.Point(55, 107);
            groupBoxPrintType.Margin = new Padding(5);
            groupBoxPrintType.Name = "groupBoxPrintType";
            groupBoxPrintType.Padding = new Padding(5);
            groupBoxPrintType.Size = new System.Drawing.Size(346, 138);
            groupBoxPrintType.TabIndex = 2;
            groupBoxPrintType.TabStop = false;
            groupBoxPrintType.Text = "列印類型";
            groupBoxPrintType.Enter += groupBoxPrintType_Enter;
            // 
            // radioButtonColor
            // 
            radioButtonColor.AutoSize = true;
            radioButtonColor.Location = new System.Drawing.Point(31, 84);
            radioButtonColor.Margin = new Padding(5);
            radioButtonColor.Name = "radioButtonColor";
            radioButtonColor.Size = new System.Drawing.Size(71, 27);
            radioButtonColor.TabIndex = 0;
            radioButtonColor.Text = "彩色";
            radioButtonColor.UseVisualStyleBackColor = true;
            // 
            // radioButtonBlackWhite
            // 
            radioButtonBlackWhite.AutoSize = true;
            radioButtonBlackWhite.Checked = true;
            radioButtonBlackWhite.Location = new System.Drawing.Point(31, 38);
            radioButtonBlackWhite.Margin = new Padding(5);
            radioButtonBlackWhite.Name = "radioButtonBlackWhite";
            radioButtonBlackWhite.Size = new System.Drawing.Size(71, 27);
            radioButtonBlackWhite.TabIndex = 1;
            radioButtonBlackWhite.TabStop = true;
            radioButtonBlackWhite.Text = "黑白";
            radioButtonBlackWhite.UseVisualStyleBackColor = true;
            // 
            // checkBoxBinding
            // 
            checkBoxBinding.AutoSize = true;
            checkBoxBinding.Location = new System.Drawing.Point(456, 120);
            checkBoxBinding.Margin = new Padding(5);
            checkBoxBinding.Name = "checkBoxBinding";
            checkBoxBinding.Size = new System.Drawing.Size(72, 27);
            checkBoxBinding.TabIndex = 3;
            checkBoxBinding.Text = "裝訂";
            checkBoxBinding.UseVisualStyleBackColor = true;
            // 
            // buttonCalculate
            // 
            buttonCalculate.Location = new System.Drawing.Point(456, 184);
            buttonCalculate.Margin = new Padding(5);
            buttonCalculate.Name = "buttonCalculate";
            buttonCalculate.Size = new System.Drawing.Size(134, 46);
            buttonCalculate.TabIndex = 4;
            buttonCalculate.Text = "試算";
            buttonCalculate.UseVisualStyleBackColor = true;
            buttonCalculate.Click += buttonCalculate_Click;
            // 
            // buttonClear
            // 
            buttonClear.Location = new System.Drawing.Point(613, 184);
            buttonClear.Margin = new Padding(5);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new System.Drawing.Size(134, 46);
            buttonClear.TabIndex = 5;
            buttonClear.Text = "清除";
            buttonClear.UseVisualStyleBackColor = true;
            buttonClear.Click += buttonClear_Click;
            // 
            // labelError
            // 
            labelError.AutoSize = true;
            labelError.ForeColor = System.Drawing.Color.Red;
            labelError.Location = new System.Drawing.Point(55, 276);
            labelError.Margin = new Padding(5, 0, 5, 0);
            labelError.Name = "labelError";
            labelError.Size = new System.Drawing.Size(0, 23);
            labelError.TabIndex = 6;
            // 
            // labelUnitPriceTitle
            // 
            labelUnitPriceTitle.AutoSize = true;
            labelUnitPriceTitle.Location = new System.Drawing.Point(55, 345);
            labelUnitPriceTitle.Margin = new Padding(5, 0, 5, 0);
            labelUnitPriceTitle.Name = "labelUnitPriceTitle";
            labelUnitPriceTitle.Size = new System.Drawing.Size(100, 23);
            labelUnitPriceTitle.TabIndex = 7;
            labelUnitPriceTitle.Text = "每張單價：";
            labelUnitPriceTitle.Click += labelUnitPriceTitle_Click;
            // 
            // labelUnitPrice
            // 
            labelUnitPrice.Location = new System.Drawing.Point(0, 0);
            labelUnitPrice.Margin = new Padding(5, 0, 5, 0);
            labelUnitPrice.Name = "labelUnitPrice";
            labelUnitPrice.Size = new System.Drawing.Size(157, 35);
            labelUnitPrice.TabIndex = 8;
            // 
            // labelBindingFeeTitle
            // 
            labelBindingFeeTitle.AutoSize = true;
            labelBindingFeeTitle.Location = new System.Drawing.Point(55, 399);
            labelBindingFeeTitle.Margin = new Padding(5, 0, 5, 0);
            labelBindingFeeTitle.Name = "labelBindingFeeTitle";
            labelBindingFeeTitle.Size = new System.Drawing.Size(82, 23);
            labelBindingFeeTitle.TabIndex = 9;
            labelBindingFeeTitle.Text = "裝訂費：";
            // 
            // labelBindingFee
            // 
            labelBindingFee.Location = new System.Drawing.Point(0, 0);
            labelBindingFee.Margin = new Padding(5, 0, 5, 0);
            labelBindingFee.Name = "labelBindingFee";
            labelBindingFee.Size = new System.Drawing.Size(157, 35);
            labelBindingFee.TabIndex = 10;
            // 
            // labelTotalTitle
            // 
            labelTotalTitle.AutoSize = true;
            labelTotalTitle.Location = new System.Drawing.Point(440, 345);
            labelTotalTitle.Margin = new Padding(5, 0, 5, 0);
            labelTotalTitle.Name = "labelTotalTitle";
            labelTotalTitle.Size = new System.Drawing.Size(100, 23);
            labelTotalTitle.TabIndex = 11;
            labelTotalTitle.Text = "應付金額：";
            // 
            // labelTotal
            // 
            labelTotal.Location = new System.Drawing.Point(0, 0);
            labelTotal.Margin = new Padding(5, 0, 5, 0);
            labelTotal.Name = "labelTotal";
            labelTotal.Size = new System.Drawing.Size(157, 35);
            labelTotal.TabIndex = 12;
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(11F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(817, 552);
            Controls.Add(labelCopies);
            Controls.Add(textBoxCopies);
            Controls.Add(groupBoxPrintType);
            Controls.Add(checkBoxBinding);
            Controls.Add(buttonCalculate);
            Controls.Add(buttonClear);
            Controls.Add(labelError);
            Controls.Add(labelUnitPriceTitle);
            Controls.Add(labelUnitPrice);
            Controls.Add(labelBindingFeeTitle);
            Controls.Add(labelBindingFee);
            Controls.Add(labelTotalTitle);
            Controls.Add(labelTotal);
            Margin = new Padding(5);
            Name = "Form1";
            Text = "列印店計費";
            groupBoxPrintType.ResumeLayout(false);
            groupBoxPrintType.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label CreateResultLabel(string name, int x, int y)
        {
            Label resultLabel = new Label();
            resultLabel.AutoSize = true;
            resultLabel.Location = new System.Drawing.Point(x, y);
            resultLabel.Name = name;
            resultLabel.Size = new System.Drawing.Size(22, 15);
            resultLabel.Text = "—";
            return resultLabel;
    }
    }
}
