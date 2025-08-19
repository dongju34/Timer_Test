using System;
using System.Diagnostics;
using System.Threading;
using System.Timers;

namespace timer_test2
{
    class Program
    {
        private static System.Threading.Timer thread1000;
        private static System.Threading.Timer thread0;


        static void Main(string[] args)
        {
            int a = 0;
            thread1000 = new System.Threading.Timer(timeeventback, "Timer1000", 1000, 1000);
            thread0 = new System.Threading.Timer(timeeventback, "Timer0", 0, 1000);

            Stopwatch stopwatch = new Stopwatch();

            stopwatch.Start();

            Console.WriteLine(string.Format("start : {0}", TimeSpan.FromMilliseconds(DateTime.Now.Millisecond)  ));
            while(a<5)
            {
                a++;
                Console.WriteLine(string.Format("a : {0} : {1}", a, TimeSpan.FromMilliseconds(DateTime.Now.Millisecond)));
            }
            Console.WriteLine(string.Format("end : {0}", TimeSpan.FromMilliseconds(DateTime.Now.Millisecond)));
            //Console.ReadLine();
        }

       
        private static void timeeventback(Object state)
        {
            string name = state as string;
            Console.WriteLine("Timer Name = {0}, {1}", name ,DateTime.Now.ToString("HH-mm-ss"));
        }
        
    }
}
