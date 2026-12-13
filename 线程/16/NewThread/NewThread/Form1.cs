using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.Collections;

namespace NewThread
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Control.CheckForIllegalCrossThreadCalls = false;
        }

        private void MainBtn_Click(object sender, EventArgs e)
        {
            this.textBox1.Text = "字符将形成三角形图案";
            LoadChars();
            Thread td = Thread.CurrentThread;
            string txt = String.Format("主线程ID为：{0}", td.ManagedThreadId.ToString());
            MessageBox.Show(txt);
        }

        private void CreatBtn_Click(object sender, EventArgs e)
        {
            this.textBox1.Text = "字符将形成三角形图案";
            ThreadStart ts = new ThreadStart(LoadChars);
            Thread td = new Thread(ts);
            td.Start();
            td = Thread.CurrentThread;
            string txt = String.Format("主线程ID为：{0}", td.ManagedThreadId.ToString());
            MessageBox.Show(txt);
        }

        private void CreatBtn2_Click(object sender, EventArgs e)
        {
            this.textBox1.Text = "字符将形成三角形图案";
            ThreadStart ts = new ThreadStart(LoadChars);
            Thread td = new Thread(ts);
            td.IsBackground = true;
            td.Start();
            td = Thread.CurrentThread;
            string txt = String.Format("主线程ID为：{0}", td.ManagedThreadId.ToString());
            MessageBox.Show(txt);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        void LoadChars()
        {
            int i, j;
            string txt = "";
            List<string> list = new List<string>();
            for (i = 1; i < 20; i++)
            {
                for (j = 0; j < i; j++)
                {
                    txt += "o";
                }
                Thread.Sleep(200);
                list.Add(txt);
                txt = "";
            }
            this.textBox1.Lines = list.ToArray();
            Thread td = Thread.CurrentThread;
            txt = String.Format("字符输出完成，当前线程ID为：{0}", td.ManagedThreadId.ToString());
            MessageBox.Show(txt);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.textBox1.Text = "字符将形成三角形图案";
        }
    }
}
