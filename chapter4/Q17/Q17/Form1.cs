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
 ParameterizedThreadStart ts = new ParameterizedThreadStart(SubmitData);
 lock (this)
     */
namespace Q17
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            System.Windows.Forms.Control.CheckForIllegalCrossThreadCalls = false;
        }

        private void Submit_Click(object sender, EventArgs e)
        {
            this.Nm.Text = "Naming Area";
            this.Password.Text = "Password Area";
            this.Message.Text = "Leave Message Area";
            this.tips.Text = "Thread Id";

            Detail dt = new Detail();
            dt.Name = this.Nm.Text;
            dt.Pwd = this.Password.Text;
            dt.Msg = this.Message.Text;

            ParameterizedThreadStart ts = new ParameterizedThreadStart(SubmitData);
            Thread NewTd = new Thread(ts);
            ThreadStart ts2 = new ThreadStart(ClearData);
            Thread NewTd2 = new Thread(ts2);
            NewTd.IsBackground = true;
            NewTd.Start(dt);
            NewTd2.IsBackground = true;
            NewTd2.Start();
            Thread MainTd = Thread.CurrentThread;
            tips.Text = String.Format("The secondary thread id: {0}, clearing thread id: {1}, main thread id: {2}", ts.GetHashCode(), ts2.GetHashCode(), MainTd.GetHashCode());
        }

        void SubmitData(object obj)
        {
            Detail dt = (Detail)obj;
            lock (this)
            {
                Thread.Sleep(4000);
                this.Nm2.Text = dt.Name;
                Thread.Sleep(4000);
                this.Password2.Text = dt.Pwd;
                Thread.Sleep(4000);
                this.Message2.Text = dt.Msg;
                Thread.Sleep(2000);
                MessageBox.Show("The secondary thread is going to be finished.");
                MessageBox.Show("The secondary thread has been finished.");
            }
        }

        void ClearData()
        {
            lock (this)
            {
                Thread.Sleep(4000);
                this.Nm2.Text = "";
                Thread.Sleep(4000);
                this.Password2.Text = "";
                Thread.Sleep(4000);
                this.Message2.Text = "";
                Thread.Sleep(2000);
                MessageBox.Show("Clearing the secondary thread is going to be finished.");
            }

            MessageBox.Show("Clearing the secondary thread has been finished.");
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
