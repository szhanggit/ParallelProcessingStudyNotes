using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

/*
 必须在主线程上才能交互UI components。
     */
namespace Q18
{
    public partial class Form1 : Form
    {
        public delegate void MyDel(string t);
        public Form1()
        {
            InitializeComponent();
            //System.Windows.Forms.Control.CheckForIllegalCrossThreadCalls = false;
            int TdId = Thread.CurrentThread.GetHashCode();
            MessageBox.Show("UI thread id is: " + TdId);
        }

        private void Display_Click(object sender, EventArgs e)
        {
            ThreadStart Ts = new ThreadStart(Method);
            Thread Td = new Thread(Ts);
            Td.Start();
        }

        private void MainTd_Click(object sender, EventArgs e)
        {
            int TdId = Thread.CurrentThread.GetHashCode();
            MessageBox.Show("The executing method is on main thread. Its thread id is: " + TdId);
            Thread.Sleep(4000);
            string t = this.input.Text;
            Thread.Sleep(4000);
            GetTxt(t);
        }

        void GetTxt(string t)
        {
            if (!this.output.InvokeRequired)
            {
                int TdId = Thread.CurrentThread.GetHashCode();
                MessageBox.Show("GetTxt is being executed. Its thread id is: " + TdId);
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
            MessageBox.Show("Method is being executed. Its thread id is: " + TdId);
            Thread.Sleep(4000);
            string t = this.input.Text;
            GetTxt(t);
        }
    }
}
