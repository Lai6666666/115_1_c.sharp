namespace PassByValueDemo
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.originalValueLabel = new System.Windows.Forms.Label();
            this.originalValueTextBox = new System.Windows.Forms.TextBox();
            this.modifiedValueLabel = new System.Windows.Forms.Label();
            this.modifiedValueOutputLabel = new System.Windows.Forms.Label();
            this.changingValueLabel = new System.Windows.Forms.Label();
            this.changingValueContentLabel = new System.Windows.Forms.Label();
            this.startButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // originalValueLabel
            // 
            this.originalValueLabel.AutoSize = true;
            this.originalValueLabel.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14F);
            this.originalValueLabel.Location = new System.Drawing.Point(40, 42);
            this.originalValueLabel.Name = "originalValueLabel";
            this.originalValueLabel.Size = new System.Drawing.Size(155, 36);
            this.originalValueLabel.TabIndex = 0;
            this.originalValueLabel.Text = "原本的值：";
            // 
            // originalValueTextBox
            // 
            this.originalValueTextBox.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14F);
            this.originalValueTextBox.Location = new System.Drawing.Point(210, 36);
            this.originalValueTextBox.Name = "originalValueTextBox";
            this.originalValueTextBox.Size = new System.Drawing.Size(320, 43);
            this.originalValueTextBox.TabIndex = 1;
            this.originalValueTextBox.TextChanged += new System.EventHandler(this.originalValueTextBox_TextChanged);
            // 
            // modifiedValueLabel
            // 
            this.modifiedValueLabel.AutoSize = true;
            this.modifiedValueLabel.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14F);
            this.modifiedValueLabel.Location = new System.Drawing.Point(40, 205);
            this.modifiedValueLabel.Name = "modifiedValueLabel";
            this.modifiedValueLabel.Size = new System.Drawing.Size(211, 36);
            this.modifiedValueLabel.TabIndex = 2;
            this.modifiedValueLabel.Text = "修改過後的值：";
            // 
            // modifiedValueOutputLabel
            // 
            this.modifiedValueOutputLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.modifiedValueOutputLabel.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14F);
            this.modifiedValueOutputLabel.Location = new System.Drawing.Point(248, 205);
            this.modifiedValueOutputLabel.Name = "modifiedValueOutputLabel";
            this.modifiedValueOutputLabel.Size = new System.Drawing.Size(320, 42);
            this.modifiedValueOutputLabel.TabIndex = 3;
            this.modifiedValueOutputLabel.Text = "尚未修改";
            this.modifiedValueOutputLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // changingValueLabel
            // 
            this.changingValueLabel.AutoSize = true;
            this.changingValueLabel.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14F);
            this.changingValueLabel.Location = new System.Drawing.Point(40, 123);
            this.changingValueLabel.Name = "changingValueLabel";
            this.changingValueLabel.Size = new System.Drawing.Size(155, 36);
            this.changingValueLabel.TabIndex = 4;
            this.changingValueLabel.Text = "修改中的值";
            // 
            // changingValueContentLabel
            // 
            this.changingValueContentLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.changingValueContentLabel.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14F);
            this.changingValueContentLabel.Location = new System.Drawing.Point(234, 117);
            this.changingValueContentLabel.Name = "changingValueContentLabel";
            this.changingValueContentLabel.Size = new System.Drawing.Size(320, 42);
            this.changingValueContentLabel.TabIndex = 5;
            this.changingValueContentLabel.Text = "尚未開始";
            this.changingValueContentLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.changingValueContentLabel.Click += new System.EventHandler(this.changingValueContentLabel_Click);
            // 
            // startButton
            // 
            this.startButton.Font = new System.Drawing.Font("Microsoft JhengHei UI", 14F);
            this.startButton.Location = new System.Drawing.Point(210, 275);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(140, 48);
            this.startButton.TabIndex = 6;
            this.startButton.Text = "開始";
            this.startButton.UseVisualStyleBackColor = true;
            this.startButton.Click += new System.EventHandler(this.startButton_Click_1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(580, 365);
            this.Controls.Add(this.startButton);
            this.Controls.Add(this.changingValueContentLabel);
            this.Controls.Add(this.changingValueLabel);
            this.Controls.Add(this.modifiedValueOutputLabel);
            this.Controls.Add(this.modifiedValueLabel);
            this.Controls.Add(this.originalValueTextBox);
            this.Controls.Add(this.originalValueLabel);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "值傳遞示範";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label originalValueLabel;
        private System.Windows.Forms.TextBox originalValueTextBox;
        private System.Windows.Forms.Label modifiedValueLabel;
        private System.Windows.Forms.Label modifiedValueOutputLabel;
        private System.Windows.Forms.Label changingValueLabel;
        private System.Windows.Forms.Label changingValueContentLabel;
        private System.Windows.Forms.Button startButton;
    }
}

