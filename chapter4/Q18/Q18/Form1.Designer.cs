namespace Q18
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
            this.input = new System.Windows.Forms.TextBox();
            this.output = new System.Windows.Forms.TextBox();
            this.Display = new System.Windows.Forms.Button();
            this.MainTd = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(68, 68);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "输入";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(68, 128);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 12);
            this.label2.TabIndex = 1;
            this.label2.Text = "输出";
            // 
            // input
            // 
            this.input.Location = new System.Drawing.Point(181, 68);
            this.input.Name = "input";
            this.input.Size = new System.Drawing.Size(389, 21);
            this.input.TabIndex = 2;
            // 
            // output
            // 
            this.output.Location = new System.Drawing.Point(181, 128);
            this.output.Name = "output";
            this.output.Size = new System.Drawing.Size(389, 21);
            this.output.TabIndex = 3;
            // 
            // Display
            // 
            this.Display.Location = new System.Drawing.Point(181, 209);
            this.Display.Name = "Display";
            this.Display.Size = new System.Drawing.Size(389, 23);
            this.Display.TabIndex = 4;
            this.Display.Text = "次线程显示";
            this.Display.UseVisualStyleBackColor = true;
            this.Display.Click += new System.EventHandler(this.Display_Click);
            // 
            // MainTd
            // 
            this.MainTd.Location = new System.Drawing.Point(181, 284);
            this.MainTd.Name = "MainTd";
            this.MainTd.Size = new System.Drawing.Size(389, 23);
            this.MainTd.TabIndex = 5;
            this.MainTd.Text = "主线程显示";
            this.MainTd.UseVisualStyleBackColor = true;
            this.MainTd.Click += new System.EventHandler(this.MainTd_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.MainTd);
            this.Controls.Add(this.Display);
            this.Controls.Add(this.output);
            this.Controls.Add(this.input);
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
        private System.Windows.Forms.TextBox input;
        private System.Windows.Forms.TextBox output;
        private System.Windows.Forms.Button Display;
        private System.Windows.Forms.Button MainTd;
    }
}

