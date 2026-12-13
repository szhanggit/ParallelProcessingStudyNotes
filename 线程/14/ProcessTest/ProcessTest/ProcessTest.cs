using System;
using System.Diagnostics;

namespace ProcessTest
{
    public class ProcessTest
    {
        public static void Main(string[] args)
        {
            int id = 0;
            try
            {
                //C:\Program Files\Notepad++\notepad++.exe
                //Console.Write("请输入需要启动进程的程序路径：");
                //string path = Console.ReadLine();
                //Process ps = ProcessStart(path);
                //Console.WriteLine("新进程已添加成功，进程ID为[{0}]名称为：[{1}]", ps.Id, ps.ProcessName);
                Console.WriteLine("\n\t===============以下为本机的进程列表=====================");
                ListProcesses();
                //Console.Write("请选择需要结束进程的ID:");
                //id = Convert.ToInt32(Console.ReadLine());
                //KillProcess(id);
                Console.Write("请选择需要查询线程信息的进程ID: ");
                id = Convert.ToInt32(Console.ReadLine());
                ProcessThread(id);
                Console.ReadLine();
            }
            catch (FormatException e)
            {
                Console.WriteLine("异常信息：{0}", e.Message);
            }
            catch (ArgumentException e)
            {
                Console.WriteLine("异常信息：{0}", e.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine("异常信息：{0}", e.Message);
            }
        }

        public static Process ProcessStart(string path)
        {
            Process ps = Process.Start(path);
            return ps;
        }

        public static void ListProcesses()
        {
            Process[] list = Process.GetProcesses(".");
            foreach (Process p in list)
            {
                Console.WriteLine("\tID：[{0}]， 名称：[{1}]", p.Id, p.ProcessName);
            }
        }

        public static void KillProcess(int id)
        {
            Process ps = Process.GetProcessById(id);
            Console.WriteLine("你所选择的进程是：{0}，启动时间为：{1} ", ps.ProcessName, ps.StartTime);
            Console.WriteLine("确认结束该进程吗？");
            Console.ReadLine();
            ps.Kill();
        }

        public static void ProcessThread(int id)
        {
            Process ps = Process.GetProcessById(id);
            ProcessThreadCollection ptc = ps.Threads;
            foreach (ProcessThread p in ptc)
            {
                if (p.ThreadState.ToString() == "Wait")
                {
                    Console.WriteLine("线程ID: {0}---线程状态：{1}---等待原因：{2}", p.Id, p.ThreadState, p.WaitReason);
                }
                else
                {
                    Console.WriteLine("线程ID: {0}---线程状态：{1}", p.Id, p.ThreadState);
                }
            }
        }
    }
}
