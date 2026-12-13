using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ex1
{
    class Program
    {
        static void Main(string[] args)
        {
            /*
            int i = 0;
            Interlocked.Add(ref i, 10);*/

            /*int a = 1;
            int r = Interlocked.Increment(ref a);
            r = Interlocked.Decrement(ref a);*/

            //It is like assigning
            /*int a = 2;
            int b = 4;
            Interlocked.Exchange(ref a, b); // now a equals to 4 and b still 4
            Interlocked.Exchange(ref a, 8);*/  // now value of a is become 8

            int a = 10;
            int r = Interlocked.CompareExchange(ref a, 24, 10);
            /*
             CompareExchange This encodes both a conditional and an assignment. 
            // 参数:
            //   location1:
            //     其值将与 comparand 进行比较并且可能被替换的目标。
            //
            //   value:
            //     比较结果相等时替换目标值的值。
            //
            //   comparand:
            //     与位于 location1 处的值进行比较的值。
            //
            // 返回结果:
            //     location1 中的原始值。
             */
        }
    }
}
