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

namespace Q16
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
            this.textBox1.Text = "@ will form a triangle.";
            LoadChars();
            Thread td = Thread.CurrentThread;
            string txt = String.Format("Main thread id: {0}", td.ManagedThreadId.ToString());
            MessageBox.Show(txt);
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
                    txt += "@";
                }
                Thread.Sleep(200);
                list.Add(txt);
                txt = "";
            }
            this.textBox1.Lines = list.ToArray();
            Thread td = Thread.CurrentThread;
            txt = String.Format("The completion of output character. The current thread id is {0}.", td.ManagedThreadId.ToString());
            MessageBox.Show(txt);
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.textBox1.Text = "@ will form a triangle.";
        }

        private void CreatBtn_Click(object sender, EventArgs e)
        {
            this.textBox1.Text = "@ will form a triangle.";
            ThreadStart ts = new ThreadStart(LoadChars);
            Thread td = new Thread(ts);
            td.Start();
            td = Thread.CurrentThread;
            string txt = String.Format("Main thread id: {0}", td.ManagedThreadId.ToString());
            MessageBox.Show(txt);
        }

        private void CreatBtn2_Click(object sender, EventArgs e)
        {
            this.textBox1.Text = "@ will form a triangle.";
            ThreadStart ts = new ThreadStart(LoadChars);
            Thread td = new Thread(ts);
            td.IsBackground = true;
            td.Start();
            td = Thread.CurrentThread;
            string txt = String.Format("Main thread id: {0}", td.ManagedThreadId.ToString());
            MessageBox.Show(txt);
        }
    }
}
