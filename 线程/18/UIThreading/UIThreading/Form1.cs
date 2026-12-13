using System;
using System.Threading;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace UIThreading
{
    public partial class Form1 : Form
    {
        public delegate void MyDel(string t);
        public Form1()
        {
            InitializeComponent();
            int TdId = Thread.CurrentThread.GetHashCode();
            MessageBox.Show("UI线程ID为：" + TdId);
        }

        private void MainTd_Click(object sender, EventArgs e)
        {
            int TdId = Thread.CurrentThread.GetHashCode();
            MessageBox.Show("执行方法在主线程上，其线程ID为：" + TdId);
            Thread.Sleep(4000);
            string t = this.input.Text;
            Thread.Sleep(4000);
            GetTxt(t);
        }

        private void Display_Click(object sender, EventArgs e)
        {
            ThreadStart Ts = new ThreadStart(Method);
            Thread Td = new Thread(Ts);
            Td.Start();
        }

        void GetTxt(string t)
        {
            if (!this.output.InvokeRequired)
            {
                int TdId = Thread.CurrentThread.GetHashCode();
                MessageBox.Show("GetTxt方法正在执行，该方法所在线程ID为：" + TdId);
                this.output.Text = t;
            }
            else
            {
                this.output.Invoke(new MyDel(GetTxt), t);
            }
        }

        void Method()
        {
            int TdId = Thread.CurrentThread.GetHashCode();
            MessageBox.Show("" + TdId);
            Thread.Sleep(4000);
            string t = this.input.Text;
            GetTxt(t);
        }
    }
}
