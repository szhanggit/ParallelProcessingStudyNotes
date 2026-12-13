namespace Q16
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
            this.MainBtn = new System.Windows.Forms.Button();
            this.CreatBtn = new System.Windows.Forms.Button();
            this.CreatBtn2 = new System.Windows.Forms.Button();
            this.Cancel = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // MainBtn
            // 
            this.MainBtn.Location = new System.Drawing.Point(63, 319);
            this.MainBtn.Name = "MainBtn";
            this.MainBtn.Size = new System.Drawing.Size(166, 23);
            this.MainBtn.TabIndex = 0;
            this.MainBtn.Text = "主线程中输出字符";
            this.MainBtn.UseVisualStyleBackColor = true;
            this.MainBtn.Click += new System.EventHandler(this.MainBtn_Click);
            // 
            // CreatBtn
            // 
            this.CreatBtn.Location = new System.Drawing.Point(312, 319);
            this.CreatBtn.Name = "CreatBtn";
            this.CreatBtn.Size = new System.Drawing.Size(149, 23);
            this.CreatBtn.TabIndex = 1;
            this.CreatBtn.Text = "创建次线程输出字";
            this.CreatBtn.UseVisualStyleBackColor = true;
            this.CreatBtn.Click += new System.EventHandler(this.CreatBtn_Click);
            // 
            // CreatBtn2
            // 
            this.CreatBtn2.Location = new System.Drawing.Point(567, 319);
            this.CreatBtn2.Name = "CreatBtn2";
            this.CreatBtn2.Size = new System.Drawing.Size(137, 23);
            this.CreatBtn2.TabIndex = 2;
            this.CreatBtn2.Text = "创建后台次线程";
            this.CreatBtn2.UseVisualStyleBackColor = true;
            this.CreatBtn2.Click += new System.EventHandler(this.CreatBtn2_Click);
            // 
            // Cancel
            // 
            this.Cancel.Location = new System.Drawing.Point(312, 391);
            this.Cancel.Name = "Cancel";
            this.Cancel.Size = new System.Drawing.Size(149, 23);
            this.Cancel.TabIndex = 3;
            this.Cancel.Text = "关闭";
            this.Cancel.UseVisualStyleBackColor = true;
            this.Cancel.Click += new System.EventHandler(this.Cancel_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(63, 30);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(641, 260);
            this.textBox1.TabIndex = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.Cancel);
            this.Controls.Add(this.CreatBtn2);
            this.Controls.Add(this.CreatBtn);
            this.Controls.Add(this.MainBtn);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button MainBtn;
        private System.Windows.Forms.Button CreatBtn;
        private System.Windows.Forms.Button CreatBtn2;
        private System.Windows.Forms.Button Cancel;
        private System.Windows.Forms.TextBox textBox1;
    }
}

