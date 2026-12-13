using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ex0
{
    /*
     https://www.c-sharpcorner.com/UploadFile/1d42da/volatile-keyword-in-C-Sharp-threading/
     The volatile keyword is a convenience keyword for those 
     who need to access member variables of a class or structure in multi-threaded conditions.
     the compiler will make optimizations assuming that the variable will only be accessed by one thread at a time.

        Note that the volatile keyword can only be used against the following types of data:

    Reference types
    Pointer types (in an unsafe context). Note that although the pointer itself can be volatile, the object that it points to cannot. In other words, you cannot declare a "pointer to volatile."
    Types such as sbyte, byte, short, ushort, int, uint, char, float, and bool
    An enum type with one of the following base types: byte, sbyte, short, ushort, int, or uint
    Generic type parameters known to be reference types
    IntPtr and UIntPtr

Variables that are objects or structures will need to use other locking mechanisms. Only variables that are members of classes or structures can be declared as volatile.
         */
    class Program
    {
        static string result;
        static volatile bool done;
        static void SetVolatile()
        {
            result = "Csharpcorner.com";
            done = true;
        }

        static void Main(string[] args)
        {
            new Thread(new ThreadStart(SetVolatile)).Start();
            Thread.Sleep(200);
            if (done)
            {
                Console.WriteLine(result);
            }
            Console.Read();
        }
    }
}
