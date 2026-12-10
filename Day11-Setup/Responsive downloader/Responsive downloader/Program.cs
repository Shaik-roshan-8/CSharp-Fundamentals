using System;
using System.Diagnostics;
namespace Handson
{
    class Program
    {
        public static async Task Main()
        {
            string[] urls = new string[]
            {
                "https://www.microsoft.com",
                "https://www.wikipedia.org",
                "https://www.github.com",
                "https://www.example.com",
                "https://this-host-does-not-exist-12345.invalid"
            };

            using var cts = new CancellationTokenSource();
            cts.CancelAfter(TimeSpan.FromSeconds(10));

            using var client = new HttpClient();
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Lab11.4-Downloader/1.0"); // withpout header some sites will be forbidden .


            Console.WriteLine($"Starting {urls.Length} downloads (timeout 10 s)...\n");

            List<Task<string>> tasks = new List<Task<string>>();
            tasks = urls.Select(url => FetchAsync(client , url , cts.Token)).ToList();

            while (tasks.Count > 0)
            {
                Task<string> finished = await Task.WhenAny(tasks);
                tasks.Remove(finished);
                Console.WriteLine(await finished);

            }
            Console.WriteLine("\nAll downloads finished.");
        }
        static async Task<string> FetchAsync (HttpClient client , string url , CancellationToken token)
        {
            Stopwatch sw = Stopwatch.StartNew();

            try
            {
                using HttpResponseMessage response = await client.GetAsync(url, token);
                byte[] body = await response.Content.ReadAsByteArrayAsync(token);
                sw.Stop();

                return $"{url}\n   status: {(int)response.StatusCode} {response.StatusCode}" +
                       $" | size: {body.Length:N0} bytes | time: {sw.ElapsedMilliseconds} ms";
            }
            catch (OperationCanceledException)
            {
                return $"{url}\n   CANCELLED (overall timeout) after {sw.ElapsedMilliseconds} ms";
            }
            catch (HttpRequestException ex)
            {
                return $"{url}\n   FAILED: {ex.Message} (after {sw.ElapsedMilliseconds} ms)";
            }
        }
    }
}

// i used one http client because with one http client we make tcp connections pool and the same connections from pools will be reused and many requests can be sent at once 
// with many clients many connections need to be formed i mean one new connection every time means new pool every time for new connection and also for closing connection wait time is also there itll slow down the process.