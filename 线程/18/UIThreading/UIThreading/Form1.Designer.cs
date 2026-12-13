namespace UIThreading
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.MainTd = new System.Windows.Forms.Button();
            this.Display = new System.Windows.Forms.Button();
            this.output = new System.Windows.Forms.TextBox();
            this.input = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.MainTd);
            this.groupBox1.Controls.Add(this.Display);
            this.groupBox1.Controls.Add(this.output);
            this.groupBox1.Controls.Add(this.input);
            this.groupBox1.Location = new System.Drawing.Point(26, 21);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(278, 229);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "显示输入值";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 64);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(31, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "输出";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(31, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "输入";
            // 
            // MainTd
            // 
            this.MainTd.Location = new System.Drawing.Point(71, 135);
            this.MainTd.Name = "MainTd";
            this.MainTd.Size = new System.Drawing.Size(145, 23);
            this.MainTd.TabIndex = 3;
            this.MainTd.Text = "主线程显示";
            this.MainTd.UseVisualStyleBackColor = true;
            this.MainTd.Click += new System.EventHandler(this.MainTd_Click);
            // 
            // Display
            // 
            this.Display.Location = new System.Drawing.Point(71, 96);
            this.Display.Name = "Display";
            this.Display.Size = new System.Drawing.Size(145, 23);
            this.Display.TabIndex = 2;
            this.Display.Text = "次线程显示";
            this.Display.UseVisualStyleBackColor = true;
            this.Display.Click += new System.EventHandler(this.Display_Click);
            // 
            // output
            // 
            this.output.Location = new System.Drawing.Point(71, 57);
            this.output.Name = "output";
            this.output.Size = new System.Drawing.Size(181, 20);
            this.output.TabIndex = 1;
            // 
            // input
            // 
            this.input.Location = new System.Drawing.Point(71, 19);
            this.input.Name = "input";
            this.input.Size = new System.Drawing.Size(181, 20);
            this.input.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(330, 262);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "跨线程调用窗体控件";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button MainTd;
        private System.Windows.Forms.Button Display;
        private System.Windows.Forms.TextBox output;
        private System.Windows.Forms.TextBox input;
    }
}

