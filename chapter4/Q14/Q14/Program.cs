using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q14
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                /*
                 C:\Program Files\Windows Media Player\wmplayer.exe
                 */
                Console.Write("Please enter the path of an APP: ");
                string path = Console.ReadLine();
                Process ps = ProcessStart(path);
                Console.WriteLine("New process has been added successfully. process Id:[{0}] name:[{1}]", ps.Id, ps.ProcessName);
                Console.WriteLine("\n\t===========Following is the list of local process===========");
                ListProcesses();
                Console.Write("Choose a process id which you want to kill: ");
                int id = Convert.ToInt32(Console.ReadLine());
                KillProcess(id);
                Console.Write("Enter the process id you want to check detail:  ");
                id = Convert.ToInt32(Console.ReadLine());
                ProcessThread(id);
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

        static Process ProcessStart(string path)
        {
            Process ps = Process.Start(path);
            return ps;
        }

        static void ListProcesses()
        {
            Process[] list = Process.GetProcesses(".");
            foreach (Process p in list)
            {
                Console.WriteLine("\tID: [{0}], name: [{1}]", p.Id, p.ProcessName);
            }
        }

        static void KillProcess(int id)
        {
            Process ps = Process.GetProcessById(id);
            Console.WriteLine("你所选择的进程是:{0}，启动时间是:{1}", ps.ProcessName, ps.StartTime);
            Console.WriteLine("确认结束该进程吗？");
            Console.ReadLine();
            ps.Kill();
        }

        static void ProcessThread(int id)
        {
            Process ps = Process.GetProcessById(id);
            ProcessThreadCollection ptc = ps.Threads;
            foreach (ProcessThread p in ptc)
            {
                if (p.ThreadState.ToString() == "Wait")
                {
                    Console.WriteLine("线程 ID: {0}---线程状态:{1}---等待原因:{2}", p.Id, p.ThreadState, p.WaitReason);
                }
                else
                {
                    Console.WriteLine("线程 ID: {0}---线程状态:{1}", p.Id, p.ThreadState);
                }
            }
        }
    }
}
