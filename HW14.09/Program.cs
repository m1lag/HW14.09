using System;
using System.Threading;
using System.Linq;

class Program
{
    //2
    static ManualResetEvent event1 = new ManualResetEvent(true);
    static ManualResetEvent event2 = new ManualResetEvent(false);
    static ManualResetEvent event3 = new ManualResetEvent(false);

    static void Main(string[] args)
    {
        //1
        List<int> numbers = new List<int> { 2, 1, 3 };
        numbers.Sort();

        foreach (int id in numbers)
        {
            Thread t = new Thread(() =>
                 Console.WriteLine(id)
            );
            t.Start();
            t.Join();
        }

        Console.WriteLine();
        //2
        Thread t1 = new Thread(() =>
        {
            event1.WaitOne();
            Console.WriteLine(1);
            event2.Set();
        });

        Thread t2 = new Thread(() =>
        {
            event2.WaitOne();
            Console.WriteLine(2);
            event3.Set();
        });

        Thread t3 = new Thread(() =>
        {
            event3.WaitOne();
            Console.WriteLine(3);
        });

        t3.Start();
        t2.Start();
        t1.Start();
    }
}