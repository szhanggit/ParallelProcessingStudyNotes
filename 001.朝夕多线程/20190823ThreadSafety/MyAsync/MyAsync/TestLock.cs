using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MyAsync
{
    public class TestLock
    {
        private static readonly object TestLock_Lock = new object();
        public static void Show()
        {
            for (int i = 0; i < 5; i++)
            {
                int k = i;
                Task.Run(() =>
                {
                    lock (TestLock_Lock)
                    {
                        Console.WriteLine($"This is {i} {k} TestLockShow  Start...{Thread.CurrentThread.ManagedThreadId}");
                        Thread.Sleep(2000);
                        Console.WriteLine($"This is {i} {k} TestLockShow  End...{Thread.CurrentThread.ManagedThreadId}");
                    }
                });
            }
        }


        private readonly object TestLock_LockTemp = new object();
        public void ShowTemp(int index)
        {
            for (int i = 0; i < 5; i++)
            {
                int k = i;
                Task.Run(() =>
                {
                    lock (TestLock_LockTemp)
                    {
                        Console.WriteLine($"This is {i} {k} TestLockShowTemp{index}  Start...{Thread.CurrentThread.ManagedThreadId}");
                        Thread.Sleep(2000);
                        Console.WriteLine($"This is {i} {k} TestLockShowTemp{index}  End...{Thread.CurrentThread.ManagedThreadId}");
                    }
                });
            }
        }


        private readonly string TestLock_LockString = "静待花开";
        public void ShowString(int index)
        {
            for (int i = 0; i < 5; i++)
            {
                int k = i;
                Task.Run(() =>
                {
                    lock (TestLock_LockString)
                    {
                        Console.WriteLine($"This is {i} {k} TestLockShowString{index}  Start...{Thread.CurrentThread.ManagedThreadId}");
                        Thread.Sleep(2000);
                        Console.WriteLine($"This is {i} {k} TestLockShowString{index}  End...{Thread.CurrentThread.ManagedThreadId}");
                    }
                });
            }
        }

        public void ShowThis(int index)
        {
            for (int i = 0; i < 5; i++)
            {
                int k = i;
                Task.Run(() =>
                {
                    lock (this)//this是当前实例
                    {
                        Console.WriteLine($"This is {i} {k} TestLockShowString{index}  Start...{Thread.CurrentThread.ManagedThreadId}");
                        Thread.Sleep(2000);
                        Console.WriteLine($"This is {i} {k} TestLockShowString{index}  End...{Thread.CurrentThread.ManagedThreadId}");
                    }
                });
            }
        }

        private int _Num = 0;
        public void ShowThisAnother(int index)
        {
            for (int i = 0; i < 5; i++)
            {
                this._Num++;
                int k = i;
                lock (this)//this是当前实例
                {
                    Console.WriteLine($"This is {i} {k} TestLockShowString{index}  Start...{Thread.CurrentThread.ManagedThreadId}");
                    Thread.Sleep(2000);
                    Console.WriteLine($"This is {i} {k} TestLockShowString{index}  End...{Thread.CurrentThread.ManagedThreadId}");
                    if (this._Num < 5)
                    {
                        this.ShowThisAnother(index);
                    }
                    else
                    {
                        break;
                    }
                }
            }
        }
    }

    public class TestLockGeneric<T>
    {
        private static readonly object TestLock_Lock = new object();
        public static void Show(int index)
        {
            for (int i = 0; i < 5; i++)
            {
                int k = i;
                Task.Run(() =>
                {
                    lock (TestLock_Lock)
                    {
                        Console.WriteLine($"This is {i} {k} TestLockGeneric{index}  Start...{Thread.CurrentThread.ManagedThreadId}");
                        Thread.Sleep(2000);
                        Console.WriteLine($"This is {i} {k} TestLockGeneric{index}  End...{Thread.CurrentThread.ManagedThreadId}");
                    }
                });
            }
        }
    }
}
