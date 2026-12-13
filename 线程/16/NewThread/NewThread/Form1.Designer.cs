namespace NewThread
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.MainBtn = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.CreatBtn2 = new System.Windows.Forms.Button();
            this.CreatBtn = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(12, 12);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(485, 310);
            this.textBox1.TabIndex = 0;
            // 
            // MainBtn
            // 
            this.MainBtn.Location = new System.Drawing.Point(3, 3);
            this.MainBtn.Name = "MainBtn";
            this.MainBtn.Size = new System.Drawing.Size(129, 23);
            this.MainBtn.TabIndex = 1;
            this.MainBtn.Text = "主线程中输出字符";
            this.MainBtn.UseVisualStyleBackColor = true;
            this.MainBtn.Click += new System.EventHandler(this.MainBtn_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.CreatBtn2);
            this.panel1.Controls.Add(this.CreatBtn);
            this.panel1.Controls.Add(this.MainBtn);
            this.panel1.Location = new System.Drawing.Point(12, 328);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(485, 45);
            this.panel1.TabIndex = 2;
            // 
            // CreatBtn2
            // 
            this.CreatBtn2.Location = new System.Drawing.Point(363, 3);
            this.CreatBtn2.Name = "CreatBtn2";
            this.CreatBtn2.Size = new System.Drawing.Size(122, 23);
            this.CreatBtn2.TabIndex = 3;
            this.CreatBtn2.Text = "创建后台次线程";
            this.CreatBtn2.UseVisualStyleBackColor = true;
            this.CreatBtn2.Click += new System.EventHandler(this.CreatBtn2_Click);
            // 
            // CreatBtn
            // 
            this.CreatBtn.Location = new System.Drawing.Point(175, 3);
            this.CreatBtn.Name = "CreatBtn";
            this.CreatBtn.Size = new System.Drawing.Size(140, 23);
            this.CreatBtn.TabIndex = 2;
            this.CreatBtn.Text = "创建次线程输出字符";
            this.CreatBtn.UseVisualStyleBackColor = true;
            this.CreatBtn.Click += new System.EventHandler(this.CreatBtn_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(218, 379);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(75, 23);
            this.button4.TabIndex = 4;
            this.button4.Text = "关闭";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(509, 426);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.textBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button MainBtn;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button CreatBtn2;
        private System.Windows.Forms.Button CreatBtn;
        private System.Windows.Forms.Button button4;
    }
}

