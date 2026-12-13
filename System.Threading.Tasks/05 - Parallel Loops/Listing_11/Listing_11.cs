using System;
using System.Threading;
using System.Threading.Tasks;

namespace Listing_11 {
    class Listing_11 {
        static void Main(string[] args) {

            int total = 0;

            Parallel.For(
                0,
                100,
                () => 0,//最后一步的初始化
                (int index, ParallelLoopState loopState, int tlsValue) => {
                    tlsValue += index;
                    return tlsValue;
                },
                value => Interlocked.Add(ref total, value));    //总和每个partition的结果

            Console.WriteLine("Total: {0}", total);

            // wait for input before exiting
            Console.WriteLine("Press enter to finish");
            Console.ReadLine();
        }
    }
}


/*
 the first and second arguments to Parallel.For() are the start and end index values.
The third argument is a delegate that initializes an instance of the thread-local type. In our example, this
is an int with a value of 0.

    When you use a parallel loop, your data is broken down into a series of blocks (known as chunks or
partitions), which are processed concurrently. The detail of how your data is partitioned depends on the
partitioning strategy applied to your loop, and I explain how to select a strategy later in the chapter. The
TLS initialization delegate is called once for each data partition. In our example, it creates an int with a
value of 0. You don’t need to worry about the details of partitioning when using TLS, other than to know
that the delegate may be called several times.

    The fourth argument is the loop body, an Action which has three arguments: the current iteration
index, the ParallelLoopState for the loop, and the current value of the thread-local variable. This Action
is called once per index value and must return a result that is the same type as the thread-local variable.
In the example, we add the current index to the thread-local variable and return the result.

    The final argument is an Action that is passed the TLS value and is called once per data partition.
This action is the complement of the TLS initialization delegate. In the example, we use the Interlocked
class to safely update the overall total.
     */
