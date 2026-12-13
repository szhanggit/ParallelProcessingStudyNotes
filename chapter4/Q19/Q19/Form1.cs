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
        TimerCallback TimeTc = new TimerCallback(TimeValue);
        TimeTm = new TdTimer(TimeTc, "The current time: ", 0, 1000);
     */

namespace Q19
{
    using TdTimer = System.Threading.Timer;
    public partial class Form1 : Form
    {
        public delegate void MyDel(object obj);
        TdTimer BtnTm, TimeTm, DateTm;
        public Form1()
        {
            InitializeComponent();
        }

        private void MyBtn_Click(object sender, EventArgs e)
        {
            TimerCallback BtnTc = new TimerCallback(AlphaChange);
            BtnTm = new TdTimer(BtnTc, null, 0, 100);
        }

        void GetTime()
        {
            Thread GetTd = Thread.CurrentThread;
            MessageBox.Show("In GetTime, the secondary thread id: " + GetTd.GetHashCode());
            TimerCallback TimeTc = new TimerCallback(TimeValue);
            TimeTm = new TdTimer(TimeTc, "The current time: ", 0, 1000);//0 means ms. 1000 means every 1 second.
            TimerCallback DateTc = new TimerCallback(DateValue);
            DateTm = new TdTimer(DateTc, "The current date: ", 0, 360000);
        }

        void DateValue(object obj)
        {
            if (!this.DateLabel.InvokeRequired)
            {
                this.DateLabel.Text = (string)obj + DateTime.Now.ToLongDateString();
            }
            else
            {
                Thread DateTd = Thread.CurrentThread;
                MessageBox.Show("In DateValue, the secondary thread id: " + DateTd.GetHashCode());
                this.DateLabel.Invoke(new MyDel(DateValue), obj);
            }
        }

        void TimeValue(object obj)
        {
            if (!this.TimeLabel.InvokeRequired)
            {
                this.TimeLabel.Text = (string)obj + DateTime.Now.ToLongTimeString();
            }
            else
            {
                this.TimeLabel.Invoke(new MyDel(TimeValue), obj);
            }
        }

        void AlphaChange(object obj)
        {
            if (!this.MyBtn.InvokeRequired)
            {
                if (this.Opacity > 0.1)
                {
                    this.Opacity -= 0.1;
                }
                else
                {
                    Application.Exit();
                }
            }
            else
            {
                this.MyBtn.Invoke(new MyDel(AlphaChange), obj);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread MainTd = Thread.CurrentThread;
            MessageBox.Show("Main thread id: " + MainTd.GetHashCode());
            ThreadStart Ts = new ThreadStart(GetTime);
            Thread Td = new Thread(Ts);
            Td.Start();
        }
    }
}
