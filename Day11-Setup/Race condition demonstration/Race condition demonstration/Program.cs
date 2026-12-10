using System;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using System.Diagnostics;
namespace Handson
{
    class Program
    {
        public static async Task Main()
        {
            int counter = 0;
            object gate = new object();

            Stopwatch sw = new Stopwatch();

            sw.Start();
            await Task.WhenAll(Enumerable.Range(0, 1000).Select(_ => Task.Run(() =>
            {
                for (int i = 0; i < 1000; i++)
                    counter++;
            })));
            sw.Stop();
            Console.WriteLine($"{counter} , {sw.ElapsedMilliseconds} ms");

            
            counter = 0;
            sw.Reset();
            sw.Start();
            await Task.WhenAll(Enumerable.Range(0, 1000).Select(_ => Task.Run(() =>
            {
                for (int i = 0; i < 1000; i++)
                    lock (gate) counter++;
            })));
            sw.Stop();
            Console.WriteLine($"{counter} , {sw.ElapsedMilliseconds} ms");

            counter = 0;

            sw.Reset();
            sw.Start();
            await Task.WhenAll(Enumerable.Range(0, 1000).Select(_ => Task.Run(() =>
            {
                for (int i = 0; i < 1000; i++)
                    Interlocked.Increment(ref counter);
            })));
            sw.Stop();
            Console.WriteLine($"{counter} , {sw.ElapsedMilliseconds} ms");


            var safe = new ConcurrentDictionary<string, int>();
            sw.Reset();
            sw.Start();
            await Task.WhenAll(Enumerable.Range(0, 1000).Select(_ => Task.Run(() =>
            {
                for (int i = 0; i < 1000; i++)
                    safe.AddOrUpdate("total", 1, (key, oldValue) => oldValue + 1);
            })));
            sw.Stop();
            Console.WriteLine($"{safe["total"]} , {sw.ElapsedMilliseconds} ms");
        }
    }
}