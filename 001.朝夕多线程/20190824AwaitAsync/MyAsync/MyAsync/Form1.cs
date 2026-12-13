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

namespace MyAsync
{
    /// <summary>
    /// 1 进程、线程、同步、异步的概念
    /// 2 回顾委托，开始异步
    /// 3 异步多线程的三大特点
    /// 
    /// 从20号到24号 5次课 上午10点到11:30多线程专题
    /// Thread----await/async全程解析
    /// 
    /// 多线程，很多人工作多年，几乎没有主动用过多线程，或者用过，但是面试说不清楚，而且内心里，特别没底；网上资源虽多，看了觉得有道理，但是好像实践不起来？有的刷个1！
    /// 
    /// 从根源开始，从运行模型开始，
    /// 
    /// 计算机概念：
    /// 进程：程序在服务器上运行时，占据的计算资源合集，称之为进程
    ///       进程之间不会相互干扰---进程间的通信比较困难(分布式)
    /// 线程：程序执行的最小单位，响应操作的最小执行流，
    ///       线程也包含自己的计算资源，
    ///       线程是属于进程的，一个进程可以有多个线程
    /// 多线程：一个进程里面，有多个线程并发执行
    /// 
    /// C#：
    /// 多线程Thread:类，就是一个封装，是.NetFramework对线程对象的抽象封装
    ///              通过Thread去完成的操作，最终是通过向操作系统请求得到的执行流
    ///      CurrentThread：当前线程---任何操作执行都是线程完成的，运行当前这句话的线程
    ///      ManagedThreadId：是.Net平台给Thread起的名字，就是个int值，尽量不重复
    ///      
    /// 异步多线程区别与联系---->就留到群里去答疑---->右上角的二维码
    /// 
    /// 1 异步的回调和状态参数
    /// 2 异步等待三种方式
    /// 3 获取异步的返回值
    /// 
    /// 1 .NetFramework多版本多线程对比
    /// 2 多线程最近实践Task应对多线程几大应用场景
    /// 3 多线程进阶思考
    /// 
    /// 1 局部变量和线程安全问题解读
    /// 2 Lock关键字使用全解析
    /// 3 线程安全解决方案总结
    /// </summary>
    public partial class frmAsync : Form
    {
        public frmAsync()
        {
            Console.WriteLine("欢迎来到.net高级班公开课之核心语法特训，今天是Eleven老师为大家带来的异步多线程");
            InitializeComponent();
        }

        #region btnSync_Click
        /// <summary>
        /// 同步方法
        /// 同步单线程方法：按顺序执行，每次调用完成后才能进入下一行，是同一个线程运行
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSync_Click(object sender, EventArgs e)
        {
            Console.WriteLine();
            Console.WriteLine("******************btnSync_Click 同步方法 start {0}********************", Thread.CurrentThread.ManagedThreadId);
            //int j = 0;
            //int k = 1;
            //int m = j + k;
            Action<string> action = this.DoSomethingLong;
            for (int i = 0; i < 5; i++)
            {
                string name = string.Format("{0}_{1}", "btnSync_Click", i);
                //this.DoSomethingLong(name);
                action.Invoke(name);//同步的
            }

            Console.WriteLine("******************btnSync_Click 同步方法 end   {0}********************", Thread.CurrentThread.ManagedThreadId);
            Console.WriteLine();
        }
        #endregion

        #region btnAsync_Click
        /// <summary>
        /// 任何的异步多线程都离不开委托delegate--lambda--action/func
        /// 委托的异步调用
        /// 异步多线程：发起调用，不等待结束就直接进入下一行(主线程)；
        ///             动作会由一个新线程来执行(子线程)；  并发了
        ///             
        /// 多线程写法不难，但是用好很难；即使多年老司机，也经常掉坑里；
        /// 今天不追求那么炫酷的写法，今天就看原理，看本质！
        /// 
        /// 1 同步单线程方法卡界面------主(UI)线程忙于计算,所以不能响应
        ///   异步多线程方法不卡界面----计算任务交给子线程，主(UI)线程已经闲置，可以响应别的操作
        ///   cs：按钮后能不卡死--上传文件不卡死
        ///   bs：用户注册发邮件/发短信/写日志
        ///   
        /// 2 同步单线程方法慢---因为只有一个线程计算
        ///   异步多线程方法快---因为多个线程并发计算
        ///   多线程就是用资源换性能，但并不是线性增长
        ///   1个线程13000  5个线程4269  性能只有3倍提升
        ///   a 多线程的协调管理额外成本----项目经理
        ///   b 资源也有上限的---5辆车只有3条道
        ///   线程并不是越多越好，
        ///     
        /// 3 无序性--不可预测性
        ///   启动无序：几乎同一时间像操作系统请求线程，也是个需要CPU处理的请求
        ///             因为线程是操作系统资源，CLR只能去申请，具体是什么顺序，无法掌控
        ///   执行时间不确定：同一个线程同一个任务耗时也可能不同
        ///      其实跟操作系统的调度策略有关，
        ///      CPU分片(计算能力太强，1s分拆1000份儿，宏观上就变成了并发的)
        ///      那任务执行过程就得看运气了----线程的优先级可以影响操作系统的调度
        ///   结束无序：以上加起来
        ///   
        ///   正式因为多线程具备不可预测性，很多时候你的想法并不一定能够贯彻实施，也许大多数情况是ok的，但是总有一定的概率出问题(墨菲：任何小概率的坏事情，随着时间的推移，一定会发生)
        ///   电商下订单：增加订单表-日志-发邮件-生成支付-物流通知
        ///   多线程，有顺序要求，等待500ms执行下一个动作，顺序测试100次都没问题
        ///   上线都没问题。。。但是，偶尔，一个月总有那么几次，顺序错了。。而且无法重现
        ///   随着用户增加，数据量累计，数据库压力变大，服务器硬件资源不够，都会影响到执行效率，各种情况都有，所以就错了，而且很难跟进
        ///   
        ///   使用多线程时，不用通过延时等方式去掌控顺序，不要试图“风骚的多模式”掌控顺序，
        ///   至于说真的有顺序要求，明天上午帮你揭晓。
        ///   
        /// 今天的课程觉得收获满满，大开眼界，给老师刷个666，点个赞
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAsync_Click(object sender, EventArgs e)
        {
            Console.WriteLine();
            Console.WriteLine("******************btnAsync_Click 异步方法 start {0}********************", Thread.CurrentThread.ManagedThreadId);

            Action<string> action = this.DoSomethingLong;
            //action.Invoke("btnAsync_Click_1");
            //action("btnAsync_Click_2");
            //action.BeginInvoke("btnAsync_Click_3", null, null);
            for (int i = 0; i < 5; i++)
            {
                string name = $"btnAsync_Click_{i}";
                action.BeginInvoke(name, null, null);
            }

            Console.WriteLine("******************btnAsync_Click 异步方法 end   {0}********************", Thread.CurrentThread.ManagedThreadId);
            Console.WriteLine();
        }
        #endregion

        #region PrivateMethod
        /// <summary>
        /// 一个耗时耗资源的测试方法
        /// </summary>
        /// <param name="name"></param>
        private void DoSomethingLong(string name)
        {
            Console.WriteLine("******************DoSomethingLong start {0} {1} {2}********************",
                name, Thread.CurrentThread.ManagedThreadId.ToString("00"), DateTime.Now.ToString("HHmmss:fff"));

            long lResult = 0;
            for (int i = 0; i < 1000000000; i++)
            {
                lResult += i;
            }

            Console.WriteLine("******************DoSomethingLong   end {0} {1} {2} {3}********************",
                name, Thread.CurrentThread.ManagedThreadId.ToString("00"), DateTime.Now.ToString("HHmmss:fff"), lResult);
        }
        #endregion

        #region 0821
        /// <summary>
        /// 1 异步的回调和状态参数
        /// 2 异步等待三种方式
        /// 3 获取异步的返回值
        /// 昨天的课程没来的小伙伴儿，强烈建议找助教老师获取下视频代码
        /// 
        /// 多线程具有不可预测性，在很多时候对业务场景有影响，
        /// 今天的目标就是解决多线程的不可预测性
        /// 我们能简单控制线程顺序，把某个动作安排在某个动作之后
        /// 但是，我们还没有做到把多个线程之间任意安排等待(不是做不到，明天再揭晓)
        /// 
        /// 如果大有收获的，大开眼界的，Eleven讲的挺棒的，给老师666走一个，点个赞！
        /// 需要获取今天视频代码的，赶紧联系课堂的助教老师！
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAsyncAdvanced_Click(object sender, EventArgs e)
        {
            Console.WriteLine();
            Console.WriteLine("******************btnAsyncAdvanced_Click 异步方法 start {0}********************", Thread.CurrentThread.ManagedThreadId);
            //1 用户点击按钮，希望业务操作要做，但是不要卡界面，所以可以用异步多线程

            Action<string> action = this.UpdateDB;

            #region 异步回调
            //项目经理，不允许没有监控的项目上线-----需要在业务操作后记录下日志
            ////action.Invoke("btnAsyncAdvanced_Click_1");
            //AsyncCallback callback = ar =>
            //{
            //    Console.WriteLine(ar.AsyncState);
            //    Console.WriteLine($"btnAsyncAdvanced_Click操作已经完成了。。。{Thread.CurrentThread.ManagedThreadId}");
            //};
            //action.BeginInvoke("btnAsyncAdvanced_Click", callback, "sunday");

            ////Console.WriteLine($"btnAsyncAdvanced_Click操作已经完成了。。。{Thread.CurrentThread.ManagedThreadId}");
            #endregion

            #region IsCompleted 等待
            ////用户必须确定操作完成，才能返回---上传文件，只有成功之后才能预览---需要等到任务计算真的完成后才能给用户返回
            ////action.BeginInvoke("文件上传", null, null);
            ////action.Invoke("文件上传");//同步能保证顺序，但是界面卡死，没有任何提示
            ////希望一方面文件上传，完成后才预览；另一方面，还希望有个进度提示--只有主线程才能操作界面；
            //IAsyncResult asyncResult = action.BeginInvoke("文件上传", null, null);//启动子线程完成计算
            //int i = 0;
            //while (!asyncResult.IsCompleted)//IsCompleted是一个属性，用来描述异步动作是否完成；其实一开始就是个false，异步动作完成后回去修改这个属性为true
            //{
            //    //真实开发中，一开始可以读倒文件的size，然后就直接获取已经上传好的size，做个比例就是进度
            //    Thread.Sleep(200);
            //    if (i < 9)
            //    {
            //        this.ShowConsoleAndView($"当前文件上传进度为{++i * 10}%...");
            //    }
            //    else
            //    {
            //        this.ShowConsoleAndView($"当前文件上传进度为99.999%...");
            //    }
            //    //Thread.Sleep(200);
            //    //为啥界面没有实时更新？ 因为线程在忙，忙完之后才能更新-----怎么样才能实时更新呢？当然是让主线程闲下来，其他操作都由子线程完成就行    愿意动手试试的可以加一下助教老师，获取代码自己尝试
            //}
            ////这里最多会有200ms的误差
            //Console.WriteLine("完成文件上传，执行预览，绑定到界面");
            #endregion

            #region 信号量
            //var asyncResult = action.BeginInvoke("调用接口", null, null);

            //Console.WriteLine("Do Something Else...........");
            //Console.WriteLine("Do Something Else...........");
            //Console.WriteLine("Do Something Else...........");
            //Console.WriteLine("Do Something Else...........");
            //Console.WriteLine("Do Something Else...........");

            //asyncResult.AsyncWaitHandle.WaitOne();//阻塞当前线程，直到收到信号量，从asyncResult发出，无延迟
            ////asyncResult.AsyncWaitHandle.WaitOne(-1);//一直等待

            ////asyncResult.AsyncWaitHandle.WaitOne(1500);//阻塞当前线程，等待且最多只等待1000ms，超过就过时了    这个就是用来做超时控制，微服务架构，一个操作需要调用5个接口，如果某个接口很慢，会影响整个流程，可以做超时控制，超时就换接口或者放弃或者给个结果
            //Console.WriteLine("接口调用成功，必须是真实的成功。。");
            #endregion

            #region EndInvoke
            //调用接口，需要返回值的

            int iResult1 = this.RemoteService();
            Func<int> func = this.RemoteService;
            int iResult2 = func.Invoke();
            IAsyncResult asyncResult = func.BeginInvoke(ar =>
            {
                int iResult4 = func.EndInvoke(ar);
            }, null);//异步调用结果，描述异步操作的
            //int iResult3 = func.EndInvoke(asyncResult);
            //如果想获取异步调用的真实返回值，只能EndInvoke
            {
                Func<string> func2 = () => DateTime.Now.ToString();
                string sResult = func2.EndInvoke(func2.BeginInvoke(null, null));
            }
            {
                Func<string, string> func2 = s => $"1+{s}";
                string sResult = func2.EndInvoke(func2.BeginInvoke("Jason", null, null));
            }
            #endregion

            Console.WriteLine("******************btnAsyncAdvanced_Click 异步方法 end   {0}********************", Thread.CurrentThread.ManagedThreadId);
            Console.WriteLine();
        }

        private void ShowConsoleAndView(string text)
        {
            Console.WriteLine(text);
            //this.lblProcessing.Text = text;
        }

        #region PrivateMethod
        /// <summary>
        /// 模拟的远程接口
        /// </summary>
        /// <returns></returns>
        private int RemoteService()
        {
            long lResult = 0;
            for (int i = 0; i < 1000000000; i++)
            {
                lResult += i;
            }
            return DateTime.Now.Day;
        }

        /// <summary>
        /// 业务操作
        /// </summary>
        /// <param name="name"></param>
        private void UpdateDB(string name)
        {
            Console.WriteLine("******************UpdateDB start {0} {1} {2}********************",
                name, Thread.CurrentThread.ManagedThreadId.ToString("00"), DateTime.Now.ToString("HHmmss:fff"));

            long lResult = 0;
            for (int i = 0; i < 1000000000; i++)
            {
                lResult += i;
            }

            Console.WriteLine("******************UpdateDB   end {0} {1} {2} {3}********************",
                name, Thread.CurrentThread.ManagedThreadId.ToString("00"), DateTime.Now.ToString("HHmmss:fff"), lResult);

            //Console.WriteLine($"btnAsyncAdvanced_Click操作已经完成了。。。{Thread.CurrentThread.ManagedThreadId}");
        }
        #endregion

        #endregion

        #region 0822
        /// <summary>
        /// .NetFramework有N多个版本，就有M多个多线程的使用方式
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnMutiple_Click(object sender, EventArgs e)
        {
            Console.WriteLine();
            Console.WriteLine("******************btnMutiple_Click 异步方法 start {0}********************", Thread.CurrentThread.ManagedThreadId);
            {
                ////.NetFramework  1.0  1.1  
                //ThreadStart threadStart = () =>
                //  {
                //      Console.WriteLine($"This is Thread Start {Thread.CurrentThread.ManagedThreadId}");
                //      Thread.Sleep(2000);
                //      Console.WriteLine($"This is Thread  End {Thread.CurrentThread.ManagedThreadId}");
                //  };
                //Thread thread = new Thread(threadStart);
                //thread.Start();
                ////thread.Suspend();
                ////thread.Resume();
                ////thread.Join();
                ////thread.IsBackground
                ////thread.Abort();
                ////Thread.ResetAbort();
                ////Thread的API特别丰富,可以玩的很花哨，但是其实玩不好---因为线程资源是操作系统管理的，响应并不灵敏，所以没那么好控制
                ////Thread启动线程是没有控制的，可能导致死机
                ////Thread就很像给一个四岁的小孩一把热武器，威力很大，但是可能造成更大的破坏
            }

            {
                ////.NetFramework  2.0(新的CLR) ThreadPool:池化资源管理设计思想，线程是一种资源，之前每次要用线程，就去申请一个线程，使用完之后，释放掉；池化就是做一个容器，容器提前申请5个线程，程序需要使用线程，直接找容器获取，用完后再放回容器(控制状态)，避免频繁的申请和销毁；容器自己还会根据限制的数量去申请和释放；
                ////1 线程复用  2 可以限制最大线程数量
                //WaitCallback callback = o =>
                //    {
                //        Console.WriteLine($"This is ThreadPool Start {Thread.CurrentThread.ManagedThreadId}");
                //        Thread.Sleep(2000);
                //        Console.WriteLine($"This is ThreadPool  End {Thread.CurrentThread.ManagedThreadId}");
                //    };
                //ThreadPool.QueueUserWorkItem(callback);
                ////ThreadPool.set
                ////API又太少了，线程等待顺序控制特别弱，MRE，影响了实战
            }

            {
                ////.NetFramework  3.0  Task被称之为多线程的最佳实践！1 Task线程全部是线程池线程 2 提供了丰富的API，非常适合开发实践
                //Action action = () =>
                //  {
                //      Console.WriteLine($"This is Task Start {Thread.CurrentThread.ManagedThreadId}");
                //      Thread.Sleep(2000);
                //      Console.WriteLine($"This is Task  End {Thread.CurrentThread.ManagedThreadId}");
                //  };
                //Task task = new Task(action);
                //task.Start();
            }

            {
                ////Parallel可以启动多线程，主线程也参与计算，节约一个线程；
                ////可以通过ParallelOptions轻松控制最大并发数量
                ////Parallel.f
                //Parallel.Invoke(
                //    () =>
                //  {
                //      Console.WriteLine($"This is Parallel Start1 {Thread.CurrentThread.ManagedThreadId}");
                //      Thread.Sleep(2000);
                //      Console.WriteLine($"This is Parallel  End1 {Thread.CurrentThread.ManagedThreadId}");
                //  },
                //    () =>
                //    {
                //        Console.WriteLine($"This is Parallel Start2{Thread.CurrentThread.ManagedThreadId}");
                //        Thread.Sleep(2000);
                //        Console.WriteLine($"This is Parallel  End2{Thread.CurrentThread.ManagedThreadId}");
                //    },
                //    () =>
                //    {
                //        Console.WriteLine($"This is Parallel Start3{Thread.CurrentThread.ManagedThreadId}");
                //        Thread.Sleep(2000);
                //        Console.WriteLine($"This is Parallel  End3{Thread.CurrentThread.ManagedThreadId}");
                //    },
                //    () =>
                //    {
                //        Console.WriteLine($"This is Parallel Start4{Thread.CurrentThread.ManagedThreadId}");
                //        Thread.Sleep(2000);
                //        Console.WriteLine($"This is Parallel  End4{Thread.CurrentThread.ManagedThreadId}");
                //    }
                //    );
            }

            {
                //await/async  后面周六上午，专门讲这个
                //await Task.Run(() => { });
            }
            Console.WriteLine("******************btnMutiple_Click 异步方法 end   {0}********************", Thread.CurrentThread.ManagedThreadId);
            Console.WriteLine();
        }

        /// <summary>
        /// Task专题解析
        /// 多线程API不难，难的是恰如其分的去应用
        /// 往下，我快速的来个应用场景，灵活使用多线程的各种要求
        /// 
        /// 
        /// 在座诸位，做过私活儿的刷个1 
        /// 还没有的，而且蛮感兴趣的，刷个2
        /// 
        /// 90分钟的课程下来，觉得干货满满，全程无尿点，觉得Eleven老师讲的特别棒的，来个666，认真的点个赞
        /// 需要WC的赶紧去。。带会儿回来有惊喜
        /// 今天课程的视频代码可以找课堂的助教老师获取，
        /// 前面几次课的需要的话，可以找小助教好好聊聊
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnTask_Click(object sender, EventArgs e)
        {
            Console.WriteLine();
            Console.WriteLine("******************btnMutiple_Click 异步方法 start {0}********************", Thread.CurrentThread.ManagedThreadId);
            Console.WriteLine("Eleven又接到一个私活儿...");
            Console.WriteLine("沟通大概需求和标准，谈妥价格...");
            Console.WriteLine("签合同，收取50%的费用");//一定要收，很多都闹眼子  又被坑过的刷个1
            Console.WriteLine("需求分析-框架搭建-模块切分。。");
            Console.WriteLine("数据库初步设计。。");
            Console.WriteLine("高级班挑选学员，组建开发团队");//团队大家分钱
            Console.WriteLine("开始干活！");
            //除了明白场景，还要知道线程问题， 有严格时间限制的，先后顺序的，只能单线程
            //下面用多线程是为了提升效率，因为这些任务是可以独立并发执行的
            //一个数据库查询10条数据需要10s，能不能多线程优化？  不行，这是个不可分割的任务
            //一个操作要查询数据库 要调用接口  要读硬盘文件？  可以，因为任务彼此不干扰

            List<Task> taskList = new List<Task>();
            taskList.Add(Task.Run(() => this.Coding("阿莫西林", "Portal")));
            taskList.Add(Task.Run(() => this.Coding("扬帆起航", "Client")));
            taskList.Add(Task.Run(() => this.Coding("一路向前", "WeChat")));
            taskList.Add(Task.Run(() => this.Coding("情深不寿", "Service")));
            taskList.Add(Task.Run(() => this.Coding("亡五亡五", "SqlServer")));
            taskList.Add(Task.Run(() => this.Coding("香格里拉", "WebApi")));

            TaskFactory taskFactory = new TaskFactory();
            //等着任一任务完成后，启动一个新的task来完成后续动作
            taskFactory.ContinueWhenAny(taskList.ToArray(), t =>
             {
                 Console.WriteLine($"XX第一个完成，获取红包奖励  {Thread.CurrentThread.ManagedThreadId}");
             });
            //等着全部任务完成后，启动一个新的task来完成后续动作
            taskList.Add(taskFactory.ContinueWhenAll(taskList.ToArray(), tArray =>
            {
                Console.WriteLine($"来个庆功宴，部署联调测试 {Thread.CurrentThread.ManagedThreadId}");
            }));
            //continue的后续线程，可能是新线程，可能是刚完成任务的线程，还可能是同一个线程，不可能是主线程

            //Task.Run(() =>//意味着方法体里面的东西，由一个新的线程去执行
            //{ //不是推荐做法， 1 尽量不要线程套线程，其实有现成更优秀的方法   2 这里全部是子线程完成的，不能直接操作界面的

            Task.WaitAny(taskList.ToArray());
            //阻塞当前线程，直到任一任务结束----主线程被阻塞，所以卡界面
            Console.WriteLine("项目里程碑达成，收取20%的费用");

            //既需要多线程来提升性能，又需要在多线程全部完成后才能执行的操作
            Task.WaitAll(taskList.ToArray());
            //阻塞当前线程，直到全部任务结束----主线程被阻塞，所以卡界面
            Console.WriteLine("项目验收交付后，支付剩余的全部费用");

            Console.WriteLine("******************btnMutiple_Click 异步方法 end   {0}********************", Thread.CurrentThread.ManagedThreadId);
            Console.WriteLine();

            //});
            //线程是不可预测，所以几个动作先后都有可能。。
            //现有的4个方法，其实都已经能控制90%多线程业务场景，只不过需要灵活应用

        }
        #region PrivateMethod
        /// <summary>
        /// coding模拟
        /// </summary>
        /// <param name="name"></param>
        private void Coding(string name, string project)
        {
            Console.WriteLine("******************Coding start {0} {1} {2} {3}********************",
                name, project, Thread.CurrentThread.ManagedThreadId.ToString("00"), DateTime.Now.ToString("HHmmss:fff"));

            long lResult = 0;
            for (int i = 0; i < 1000000000; i++)
            {
                lResult += i;
            }

            Console.WriteLine("******************Coding   end {0} {1} {2} {3} {4}********************",
                name, project, Thread.CurrentThread.ManagedThreadId.ToString("00"), DateTime.Now.ToString("HHmmss:fff"), lResult);
        }
        #endregion

        #endregion

        #region 0823
        /// <summary>
        /// 1 局部变量和线程安全问题解读
        /// 2 Lock关键字使用全解析
        /// 3 线程安全解决方案总结
        /// 
        /// 多线程安全--最后都会怀疑人生，简直觉得任何东西都不安全
        /// 前面几次课听了的，或者对多线程的用法比较熟悉 刷个1   否则刷个2
        /// 仅有的几个刷个2，请记得加课堂的助教老师获取前面几次课的视频代码
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnThreadSafety_Click(object sender, EventArgs e)
        {
            Console.WriteLine();
            Console.WriteLine("******************btnThreadSafety_Click  start {0}********************", Thread.CurrentThread.ManagedThreadId);
            #region 
            ////i全部是5--声明i==0，然后循环第1次---这时候动作没有启动---然后i++---然后循环第2次---这时候动作没有启动---然后i++---然后循环第3次---这时候动作没有启动---然后i++---然后循环第4次---这时候动作没有启动---然后i++---然后循环第5次---这时候动作没有启动---这时候i==5--这个时候线程才真的启动---所以i都是5了
            ////其实有5个k，分别是0 1 2 3 4，所以k是不会错的     但是只有i变量
            ////outofrange
            //for (int i = 0; i < 5; i++)
            //{
            //    int k = i;
            //    Thread.Sleep(5);
            //    Task.Run(() =>
            //    {
            //        Console.WriteLine($"This is {i} {k} Start...{Thread.CurrentThread.ManagedThreadId}");
            //        Thread.Sleep(2000);
            //        Console.WriteLine($"This is {i} {k}  End...{Thread.CurrentThread.ManagedThreadId}");
            //    });
            //}
            #endregion

            #region 什么是线程安全问题 
            ////多线程去访问同一个集合，有问题吗？一般是没问题的  线程安全问题都是出在修改一个对象的
            //List<int> intList = new List<int>();
            //for (int i = 0; i < 10000; i++)
            //{
            //    Task.Run(() =>//多线程之后，结果就变成小于10000--就是有的数据丢失了---
            //    {
            //        intList.Add(i);
            //    });
            //}
            ////多线程安全问题：一段代码，单线程执行和多线程执行结果不一致，就表明有线程安全问题
            ////List是个数组结构，在内存上是连续摆放的，假如同一时刻，去增加一个数据，都是操作同一个内存位置，2个cpu同时发了命令，内存先执行一个再执行一个，就出现覆盖

            //Thread.Sleep(5000);
            //Console.WriteLine(intList.Count);
            #endregion

            #region 解决线程安全问题
            //List<int> intList = new List<int>();
            //for (int i = 0; i < 10000; i++)
            //{
            //    Task.Run(() =>
            //    {
            //        //Monitor.Enter(LOCK);
            //        //try
            //        //{
            //        lock (LOCK)
            //        {
            //            intList.Add(i);
            //        }
            //        //}
            //        //catch (Exception ex)
            //        //{
            //        //    throw;
            //        //}
            //        //Monitor.Exit(LOCK);
            //    });
            //}
            ////加lock 就能解决线程安全问题---就是单线程化---Lock就是保证方法块儿任意时刻只有一个线程能进去，其他线程就排队----单线程化
            ////Lock原理---语法糖--等价于Monitor---锁定一个内存引用地址---所以不能是值类型---也不能是null---因为Lock就是占据引用，需要一个引用

            //Thread.Sleep(5000);
            //Console.WriteLine(intList.Count);
            #endregion

            #region LOCK相关测试
            {
                //TestLock.Show();
                //for (int i = 0; i < 5; i++)
                //{
                //    int k = i;
                //    Task.Run(() =>
                //    {
                //        //lock (TestLock.TestLock_Lock)//省点事儿，共用一下
                //        lock(LOCK)
                //        {
                //            Console.WriteLine($"This is {i} {k} MainShow  Start...{Thread.CurrentThread.ManagedThreadId}");
                //            Thread.Sleep(2000);
                //            Console.WriteLine($"This is {i} {k} MainShow  End...{Thread.CurrentThread.ManagedThreadId}");
                //        }
                //    });
                //}
                ////假如我是希望主程序和方法是并发的，如果共用一个锁变量，就会出现相互阻塞
                ////锁不同的变量，才能并发的；  所以要private
            }
            {
                //TestLock testLock1 = new TestLock();
                //testLock1.ShowTemp(1);

                //TestLock testLock2 = new TestLock();
                //testLock2.ShowTemp(2);
                ////单次调用内部肯定是加锁顺序执行---两个之间，能并发吗  Y/N
                ////Y---不同的实例里面 都是不同的字段   所以要static
            }
            {
                //TestLock testLock1 = new TestLock();
                //testLock1.ShowString(1);

                //for (int i = 0; i < 5; i++)
                //{
                //    int k = i;
                //    Task.Run(() =>
                //    {
                //        lock (LOCK_String)
                //        {
                //            Console.WriteLine($"This is {i} {k} MainShow  Start...{Thread.CurrentThread.ManagedThreadId}");
                //            Thread.Sleep(2000);
                //            Console.WriteLine($"This is {i} {k} MainShow  End...{Thread.CurrentThread.ManagedThreadId}");
                //        }
                //    });
                //}
                ////单次调用内部肯定是加锁顺序执行---两个之间，能并发吗  Y/N
                ////N不能并发，锁定的是内存引用---字符串是享元的，堆里面只有一个“静待花开”
            }
            {
                //TestLockGeneric<int>.Show(1);
                //TestLockGeneric<int>.Show(2);
                //TestLockGeneric<TestLock>.Show(3);
                ////单次调用内部肯定是加锁顺序执行--- 1和2直接能并发吗   1和3之间能并发吗   YY NN YN NY
                ////1和2不能并发  因为是相同的变量---泛型类，在类型参数相同时，是同一个类   
                ////1和3可以并发  因为是不同的变量---泛型类，在类型参数不同时，是不同的类
                ////泛型不熟悉的小伙伴儿，自行联系助教老师，跟小助教申请下
            }
            {
                //TestLock testLock1 = new TestLock();
                //testLock1.ShowThis(1);

                ////TestLock testLock2 = new TestLock();
                ////testLock2.ShowThis(2);

                ////单次调用内部肯定是加锁顺序执行---两个之间，能并发吗  Y/N
                ////Y---不同的实例里面 this是不同的

                //for (int i = 0; i < 5; i++)
                //{
                //    int k = i;
                //    Task.Run(() =>
                //    {
                //        lock (testLock1)
                //        {
                //            Console.WriteLine($"This is {i} {k} MainShow  Start...{Thread.CurrentThread.ManagedThreadId}");
                //            Thread.Sleep(2000);
                //            Console.WriteLine($"This is {i} {k} MainShow  End...{Thread.CurrentThread.ManagedThreadId}");
                //        }
                //    });
                //}
                ////单次调用内部肯定是加锁顺序执行---两个之间，能并发吗  Y/N
                ////N当然不能并发
            }
            {
                //new TestLock().ShowThisAnother(1);
                //会不会死锁？  Y/N 没有死锁---都会就不解释
            }
            //90分钟过后，有没有觉得收获满满，大开眼界，给老师刷个666，充充电
            //今天的视频代码大家可以找课堂的助教老师去获取一下，也能验证下你自己的想法，如果有啥疑难问题，可以进老师的交流群，最后一天
            #endregion

            Console.WriteLine("******************btnThreadSafety_Click  end   {0}********************", Thread.CurrentThread.ManagedThreadId);
            Console.WriteLine();
        }
        #endregion

        private static readonly object LOCK = new object();
        private static readonly string LOCK_String = "静待花开";
    }
}