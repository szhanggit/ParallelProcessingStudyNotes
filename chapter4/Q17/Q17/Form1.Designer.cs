namespace Q17
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.Nm = new System.Windows.Forms.TextBox();
            this.Password = new System.Windows.Forms.TextBox();
            this.Message = new System.Windows.Forms.TextBox();
            this.Submit = new System.Windows.Forms.Button();
            this.Cancel = new System.Windows.Forms.Button();
            this.tips = new System.Windows.Forms.TextBox();
            this.Message2 = new System.Windows.Forms.TextBox();
            this.Password2 = new System.Windows.Forms.TextBox();
            this.Nm2 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(26, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "姓名";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(26, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 12);
            this.label2.TabIndex = 1;
            this.label2.Text = "密码";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(26, 119);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(29, 12);
            this.label3.TabIndex = 2;
            this.label3.Text = "留言";
            // 
            // Nm
            // 
            this.Nm.Location = new System.Drawing.Point(116, 35);
            this.Nm.Name = "Nm";
            this.Nm.Size = new System.Drawing.Size(256, 21);
            this.Nm.TabIndex = 7;
            // 
            // Password
            // 
            this.Password.Location = new System.Drawing.Point(116, 75);
            this.Password.Name = "Password";
            this.Password.Size = new System.Drawing.Size(256, 21);
            this.Password.TabIndex = 8;
            // 
            // Message
            // 
            this.Message.Location = new System.Drawing.Point(116, 119);
            this.Message.Multiline = true;
            this.Message.Name = "Message";
            this.Message.Size = new System.Drawing.Size(256, 190);
            this.Message.TabIndex = 9;
            // 
            // Submit
            // 
            this.Submit.Location = new System.Drawing.Point(116, 339);
            this.Submit.Name = "Submit";
            this.Submit.Size = new System.Drawing.Size(75, 23);
            this.Submit.TabIndex = 10;
            this.Submit.Text = "提交";
            this.Submit.UseVisualStyleBackColor = true;
            this.Submit.Click += new System.EventHandler(this.Submit_Click);
            // 
            // Cancel
            // 
            this.Cancel.Location = new System.Drawing.Point(116, 385);
            this.Cancel.Name = "Cancel";
            this.Cancel.Size = new System.Drawing.Size(75, 23);
            this.Cancel.TabIndex = 11;
            this.Cancel.Text = "关彼程序";
            this.Cancel.UseVisualStyleBackColor = true;
            this.Cancel.Click += new System.EventHandler(this.Cancel_Click);
            // 
            // tips
            // 
            this.tips.Location = new System.Drawing.Point(435, 321);
            this.tips.Multiline = true;
            this.tips.Name = "tips";
            this.tips.Size = new System.Drawing.Size(299, 87);
            this.tips.TabIndex = 12;
            // 
            // Message2
            // 
            this.Message2.Location = new System.Drawing.Point(435, 119);
            this.Message2.Multiline = true;
            this.Message2.Name = "Message2";
            this.Message2.Size = new System.Drawing.Size(299, 190);
            this.Message2.TabIndex = 13;
            // 
            // Password2
            // 
            this.Password2.Location = new System.Drawing.Point(435, 75);
            this.Password2.Name = "Password2";
            this.Password2.Size = new System.Drawing.Size(299, 21);
            this.Password2.TabIndex = 14;
            // 
            // Nm2
            // 
            this.Nm2.Location = new System.Drawing.Point(435, 35);
            this.Nm2.Name = "Nm2";
            this.Nm2.Size = new System.Drawing.Size(299, 21);
            this.Nm2.TabIndex = 15;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Nm2);
            this.Controls.Add(this.Password2);
            this.Controls.Add(this.Message2);
            this.Controls.Add(this.tips);
            this.Controls.Add(this.Cancel);
            this.Controls.Add(this.Submit);
            this.Controls.Add(this.Message);
            this.Controls.Add(this.Password);
            this.Controls.Add(this.Nm);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox Nm;
        private System.Windows.Forms.TextBox Password;
        private System.Windows.Forms.TextBox Message;
        private System.Windows.Forms.Button Submit;
        private System.Windows.Forms.Button Cancel;
        private System.Windows.Forms.TextBox tips;
        private System.Windows.Forms.TextBox Message2;
        private System.Windows.Forms.TextBox Password2;
        private System.Windows.Forms.TextBox Nm2;
    }
}

