using System;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Collections.Generic;

namespace Handson
{
    class Program
    {
        static int[] durations = { 200, 500, 800, 300, 1200, 1500, 400, 2000, 700, 1000 };
        static async Task Main()
        {
            var sw = new Stopwatch();
            sw.Start();
            await SequentialAsync();
            sw.Stop();
            Console.WriteLine($"Sequential: {sw.ElapsedMilliseconds} ms");

            sw.Restart();
            await ConcurrentAsync();
            sw.Stop();
            Console.WriteLine($"Concurrent: {sw.ElapsedMilliseconds} ms");

            // 2nd question 

            sw.Start();
            await SequentialTenAsync();
            sw.Stop();
            Console.WriteLine($"Sequential (10 calls): {sw.ElapsedMilliseconds} ms");

            sw.Restart();
            await ConcurrentTenAsync();
            sw.Stop();
            Console.WriteLine($"Concurrent (10 calls): {sw.ElapsedMilliseconds} ms");



            // sequential
            static async Task SequentialTenAsync()
            {
                foreach (int ms in durations)
                {
                    string result = await FetchAsync("Call", ms);
                    Console.Write(result);
                }
            }
            

            // concurrent 
            static async Task ConcurrentTenAsync()
            {
                var tasks = new List<Task<string>>();
                foreach (int ms in durations)
                {
                    tasks.Add(FetchAsync("Call", ms));
                }
                string[] results = await Task.WhenAll(tasks);
                Console.WriteLine(string.Join(" ", results));
            }

            //3rd question
            static async Task ConcurrentTenAsyncWithANy()
            {
                var tasks = new List<Task<string>>();
                foreach (int ms in durations)
                {
                    tasks.Add(FetchAsync("Call", ms));
                    
                }
                while (tasks.Count() > 0) // we use while to add a winner to list and we remove winner to get new one so that we can get all the results.
                {
                    Task<string> finished = await Task.WhenAny(tasks);
                    tasks.Remove(finished);

                    string result = await finished;
                    Console.WriteLine(result);

                    //here we just naming finished to the task which is completed , and we just deleting that from list tasks but our name (finished) still points to that task.
                }


            }

        }
        static async Task<string> FetchAsync (string name , int ms)
        {
            await Task.Delay(ms);
            return $"[{name}]";
        }
        static async Task SequentialAsync()
        {
            string a = await FetchAsync("A", 1000);
            string b = await FetchAsync("B", 1000);
            string c = await FetchAsync("C", 1000);
            Console.WriteLine($"{a} {b} {c}");

        }
        static async Task ConcurrentAsync()
        {
            Task<string> ta = FetchAsync("A", 1000);
            Task<string> tb = FetchAsync("B", 1000);
            Task<string> tc = FetchAsync("C", 1000);

            string[] results = await Task.WhenAll(ta, tb, tc);
            Console.WriteLine(string.Join(" ", results));
        }

    }
}