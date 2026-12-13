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

namespace ThreadSecurity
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
            this.Nm2.Text = "姓名显示区";
            this.Password2.Text = "密码显示区";
            this.Message2.Text = "留言显示区";
            this.tips.Text = "线程ID显示区";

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
            tips.Text = String.Format("显示次线程ID为{0}，清除次线程ID为{1}，主线程ID为{2}", ts.GetHashCode(), ts2.GetHashCode(), MainTd.GetHashCode());
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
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
                MessageBox.Show("显示次线程工作即将完成");
                MessageBox.Show("显示次线程工作完成");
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
                MessageBox.Show("显示次线程工作即将完成");
            }
            MessageBox.Show("显示次线程工作完成");
        }

        public class Detail
        {
            string _name;
            string _pwd;
            string _msg;

            internal string Name
            {
                get
                {
                    return _name + "朋友";
                }
                set
                {
                    _name = value;
                }
            }

            internal string Pwd
            {
                get
                {
                    return "您的密码是" + _pwd;
                }
                set
                {
                    _pwd = value;
                }
            }

            internal string Msg
            {
                get
                {
                    return "您的留言是：" + _msg;
                }
                set
                {
                    _msg = value;
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
