using System;
using System.Collections.Generic;
using System.Threading;
using System.Diagnostics;
using System.Text;
namespace Playground
{
    class Program
    {


    }
    class Calculator()
    {

        public static void Main()
        {

            Calculator c = new Calculator();
            c.AddingToDic();
            Console.WriteLine(c.Calculate("+", 10, 5));
            // 2nd one
            int counter = 0;
            Func<string> FakeOperation = () =>
            {
                counter++;
                if (counter < 3)
                {
                    throw new Exception("fail" + counter);
                }
                return "success";
            };
            counter = 0;
            Console.WriteLine(c.Retry(FakeOperation, 3));
            //counter = 0;
            //Console.WriteLine(c.Retry(FakeOperation, 2));

            //3rd one 
            int count = 2000;
            c.Measure(() =>
            {
                string s = "";
                for (int i = 0; i < count; i++)
                {
                    s += "A";
                }
            }, "String +=");

            c.Measure(() =>
            {
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < count; i++)
                {
                    sb.Append("A");
                }
            }, "StringBuilder");

            //4th one

            c.ExampleMethod();
        }


        public Dictionary<string, Func<double, double, double>> dictionary = new Dictionary<string, Func<double, double, double>>();
        public void AddingToDic()
        {

            dictionary.Add("+", (a, b) => a + b);
            dictionary.Add("-", (a, b) => a - b);
            dictionary.Add("*", (a, b) => a * b);
            dictionary.Add("/", (a, b) =>
            {
                if (b == 0)
                {
                    throw new Exception("Can not divide by zero");
                }
                return a / b;
            });

        }
        public void Register(string symbol, Func<double, double, double> Operation)
        {
            dictionary[symbol] = Operation;
        }
        public double Calculate(string symbol, double Number1, double Number2)
        {
            if (!dictionary.ContainsKey(symbol))
            {
                throw new Exception(" Unknown operation " + symbol);
            }
            return dictionary[symbol](Number1, Number2);


        }
        public T Retry<T>(Func<T> operation, int attempts)
        {

            for (int i = 1; i <= attempts; i++)
            {
                try
                {
                    return operation();
                }
                catch (Exception)
                {
                    if (i == attempts)
                    {
                        throw new Exception("Out of attempts");
                      

                    }
                    else
                    {
                        Console.WriteLine($"Attempt {i} failed retrying ");

                    }

                }

            }
            throw new Exception("Retry failed: attempts must be at least 1");

        }
        public void Measure(Action action , string label)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            action();
            sw.Stop();
            Console.WriteLine(label + ":" + sw.ElapsedMilliseconds + " ms");
        }
        List<Action> actionList = new List<Action>();
        public void ExampleMethod()
        {
            for(int i = 0; i < 3; i++)
            {
                int copy = i;
                actionList.Add(()=> Console.WriteLine(copy));
            }
            foreach(Action action in actionList)
            {
                action();
            }
        }

    }
}