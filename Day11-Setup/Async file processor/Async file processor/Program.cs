using System;
using System.IO;
using System.Threading;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Text;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Handson
{
    class Program

    //sync = 234 ms,  async (WhenAll) = 285 ms.
    // my understanding is await just frees the thread but it can not do work faster , the performance depends on cpu 
    // // await pauses the method without blocking the thread, so the thread is free.
    // In the sync version, file 1 must be completely read before file 2 starts.
    // In the async version, each file is passed to an async method that starts the read
    // and returns a task right away. We save the 20 tasks and wait for all of them once
    // at the end with Task.WhenAll, so the reads overlap. This saved only a little time,
    // because each read takes just a millisecond or two.
    {
        const int FileCount = 20;
        const int LinesPerFile = 4000;
        const int WordsPerLine = 10;


         static async Task Main()
        {
            string folder = "TextFiles";

            if (!Directory.Exists(folder))
            {
                GenerateFiles(folder);
            }
            string[] files = Directory.GetFiles(folder);
            Array.Sort(files);

            long expected = (long)FileCount * LinesPerFile * WordsPerLine;
            Console.WriteLine($"Files found: {files.Length}, expected total words: {expected}");
            Console.WriteLine();

            var sw = new Stopwatch();
            sw.Restart();
            long syncTotal = CountWordSync(files);
            sw.Stop();
            long syncMs = sw.ElapsedMilliseconds;
            Console.WriteLine($"Sync:{syncTotal} words, {syncMs} ms");

            //async version with when all

            sw.Restart();
            long asyncTotal = await CountWordsAsync(files);
            sw.Stop();
            long asyncMs = sw.ElapsedMilliseconds;
            Console.WriteLine($"Async (WhenAll) : {asyncTotal} words, {asyncMs} ms");
            Console.WriteLine();

            Console.WriteLine("Async with progress:");
            sw.Restart();
            long progressTotal = await CountWordsWithProgressAsync(files, 0, CancellationToken.None);
            sw.Stop();
            Console.WriteLine($"Progress     : {progressTotal} words, {sw.ElapsedMilliseconds} ms");
            Console.WriteLine();

            Console.WriteLine("Async with progress and cancel (press any key to cancel):");
            var cts = new CancellationTokenSource();
            _ = Task.Run(() =>
            {
                Console.ReadKey(true);
                cts.Cancel();
            });

            sw.Restart();
            long cancelTotal = await CountWordsWithProgressAsync(files, 150, cts.Token);
            sw.Stop();
            Console.WriteLine($"Run ended after {sw.ElapsedMilliseconds} ms, words counted: {cancelTotal}");



        }

        static void GenerateFiles(string folder)
        {
            Directory.CreateDirectory(folder);

            string[] words = new string[10] { "apple", "river", "stone", "cloud", "tiger",
                               "music", "green", "table", "light", "ocean" };

            var random = new Random(42);

            for (int f = 1; f <= FileCount; f++)
            {
                StringBuilder sb = new StringBuilder();

                for (int l = 0; l < LinesPerFile; l++)
                {
                    for (int w = 0; w < WordsPerLine; w++)
                    {
                        sb.Append(words[random.Next(words.Length)]);

                        if (w < WordsPerLine -1)
                        {
                            sb.Append(' ');
                        }

                    }
                    sb.AppendLine();
                }
                string path = Path.Combine(folder, $"file{f:00}.txt");
                File.WriteAllText(path, sb.ToString());
            }

            Console.WriteLine($"Created {FileCount} files in {Path.GetFullPath(folder)}");
        }
        static long CountWordSync(string[] files)
        {
            long total = 0;
            foreach (string path in files)
            {
                string text = File.ReadAllText(path);
                total += text.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
            }

            return total;
        }
        static async Task<int> CountOneFileAsync(string path, int delayMs = 0, CancellationToken token = default)
        {
            Task<string> task =  File.ReadAllTextAsync(path, token);
            string text = await task;

            if(delayMs > 0)
            {
                await Task.Delay(delayMs , token);
            }

            token.ThrowIfCancellationRequested();

            return text.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries ).Length;
        }
        static async Task<long> CountWordsAsync(string[] files)
        {
            var tasks = new List<Task<int>>();

            foreach(string path in files)
            {
                tasks.Add(CountOneFileAsync(path));
            }
            int[] counts = await Task.WhenAll(tasks);

            long total = 0;
            foreach(var c in counts)
            {
                total += c;
            }
            return total;
        }
        static async Task<(string Name , int Words )> CountNamedAsync(string path, int delayMs, CancellationToken token)
        {
            int words = await CountOneFileAsync(path , delayMs , token);
            return (Path.GetFileName(path), words);
        }
        static async Task<long> CountWordsWithProgressAsync(string[] files , int delayMs, CancellationToken token)
        {
            var tasks = new List<Task<(string Name , int Words )>>();
            
            for(int i = 0; i < files.Length; i++)
            {
                tasks.Add(CountNamedAsync(files[i], (i + 1) * delayMs , token));
            }
            int totalFiles = tasks.Count;
            int done = 0;
            long total = 0;

            try
            {
                while(tasks.Count > 0 )
                {
                    Task<(string Name , int Words )> Finished = await Task.WhenAny(tasks);
                    tasks.Remove(Finished);

                    var result = await Finished;
                    done++;
                    total += result.Words;

                    Console.WriteLine($"{result.Name}: {result.Words} words ({done} of {totalFiles} done)");
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine($"Cancelled after {done} of {totalFiles} files. Partial total: {total} words");
            }
            return total;
        }

    }
}