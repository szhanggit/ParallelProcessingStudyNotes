using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.Diagnostics;
using TdTimer = System.Threading.Timer;

namespace TimerTest
{
    public partial class Form1 : Form
    {
        public delegate void MyDel(object obj);
        TdTimer BtnTm, TimeTm, DateTm;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread MainTd = Thread.CurrentThread;
            MessageBox.Show("" + MainTd.GetHashCode());
            ThreadStart Ts = new ThreadStart(GetTime);
            Thread Td = new Thread(Ts);
            Td.Start();
        }

        private void MyBtn_Click(object sender, EventArgs e)
        {
            TimerCallback BtnTc = new TimerCallback(AlphaChange);
            BtnTm = new TdTimer(BtnTc, null, 0, 100);
        }

        void GetTime()
        {
            Thread GetTd = Thread.CurrentThread;
            MessageBox.Show("GetTime方法所在次线程ID: " + GetTd.GetHashCode());
            TimerCallback TimeTc = new TimerCallback(TimeValue);
            TimeTm = new TdTimer(TimeTc, "现在的时间", 0, 1000);
            TimerCallback DateTc = new TimerCallback(DateValue);
            DateTm = new TdTimer(DateTc, "今天的日期", 0, 360000);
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
                MessageBox.Show("DateValue方法所在次线程ID: " + DateTd.GetHashCode());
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
    }
}
