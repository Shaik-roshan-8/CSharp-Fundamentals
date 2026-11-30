using System;
using System.Diagnostics.Metrics;
using System.Linq;
namespace Rewrite
{
    class Program
    {
        public static void Main()
        {
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            int sum = numbers.Sum();
            Console.WriteLine(sum);

            int max = numbers.Max();
            Console.WriteLine(max);

            int evens = numbers.Count((x) => x % 2 == 0);
            Console.WriteLine(evens);

            int target = 8;
            Console.WriteLine(Array.IndexOf(numbers, target));
            Console.Write(numbers.IndexOf(target));

            Console.WriteLine(numbers.FirstOrDefault(x => x > 12));

            Console.WriteLine(numbers.Skip(2));

            Console.WriteLine(string.Join(",", numbers));

            Counter2();
            Day05();
            
        }


        public static void Counter2()
        {
            string paragraph = "The quick brown fox jumps over the lazy dog, and the dog watches the fox with curious eyes. The fox runs fast, the dog runs slow, but both the fox and the dog enjoy the chase. The fox hides behind the tree, the dog looks around the tree, and the fox laughs while the dog barks. The tree is tall, the tree is strong, and the fox climbs the tree while the dog waits below the tree. The fox thinks the dog is silly, the dog thinks the fox is tricky, and together the fox and the dog make a funny pair. The fox repeats the same trick again and again, the dog repeats the same bark again and again, and the tree repeats the same shadow again and again. The fox, the dog, and the tree appear many times, and the fox, the dog, and the tree will continue to appear many times in this story The fox and the dog ran through the forest many times. The fox was clever, the dog was loyal, and the tree was tall. The fox repeated the trick again and again, the dog repeated the bark again and again, and the tree repeated the shadow again and again. The fox and the dog appeared in every story, the fox and the dog appeared in every tale, the fox and the dog appeared in every legend. The fox and the dog never stopped running, the fox and the dog never stopped chasing, the fox and the dog never stopped laughing. The fox and the dog were always together, the fox and the dog were always friends, the fox and the dog were always rivals. The fox and the dog filled the forest, the fox and the dog filled the meadow, the fox and the dog filled the valley. The fox and the dog filled the world, the fox and the dog filled the sky, the fox and the dog filled the earth. The fox and the dog filled the story, the fox and the dog filled the book, the fox and the dog filled the memory.\r\nThe fox and the dog ran through the forest many times. The fox was clever, the dog was loyal, and the tree was tall. The fox repeated the trick again and again, the dog repeated the bark again and again, and the tree repeated the shadow again and again. The fox and the dog appeared in every story, the fox and the dog appeared in every tale, the fox and the dog appeared in every legend. The fox and the dog never stopped running, the fox and the dog never stopped chasing, the fox and the dog never stopped laughing. The fox and the dog were always together, the fox and the dog were always friends, the fox and the dog were always rivals. The fox and the dog filled the forest, the fox and the dog filled the meadow, the fox and the dog filled the valley. The fox and the dog filled the world, the fox and the dog filled the sky, the fox and the dog filled the earth. The fox and the dog filled the story, the fox and the dog filled the book, the fox and the dog filled the memory.\r\nThe fox and the dog ran through the forest many times. The fox was clever, the dog was loyal, and the tree was tall. The fox repeated the trick again and again, the dog repeated the bark again and again, and the tree repeated the shadow again and again. The fox and the dog appeared in every story, the fox and the dog appeared in every tale, the fox and the dog appeared in every legend. The fox and the dog never stopped running, the fox and the dog never stopped chasing, the fox and the dog never stopped laughing. The fox and the dog were always together, the fox and the dog were always friends, the fox and the dog were always rivals. The fox and the dog filled the forest, the fox and the dog filled the meadow, the fox and the dog filled the valley. The fox and the dog filled the world, the fox and the dog filled the sky, the fox and the dog filled the earth. The fox and the dog filled the story, the fox and the dog filled the book, the fox and the dog filled the memory.\r\nThe fox and the dog ran through the forest many times. The fox was clever, the dog was loyal, and the tree was tall. The fox repeated the trick again and again, the dog repeated the bark again and again, and the tree repeated the shadow again and again. The fox and the dog appeared in every story, the fox and the dog appeared in every tale, the fox and the dog appeared in every legend. The fox and the dog never stopped running, the fox and the dog never stopped chasing, the fox and the dog never stopped laughing. The fox and the dog were always together, the fox and the dog were always friends, the fox and the dog were always rivals. The fox and the dog filled the forest, the fox and the dog filled the meadow, the fox and the dog filled the valley. The fox and the dog filled the world, the fox and the dog filled the sky, the fox and the dog filled the earth. The fox and the dog filled the story, the fox and the dog filled the book, the fox and the dog filled the memory.\r\nThe fox and the dog ran through the forest many times. The fox was clever, the dog was loyal, and the tree was tall. The fox repeated the trick again and again, the dog repeated the bark again and again, and the tree repeated the shadow again and again. The fox and the dog appeared in every story, the fox and the dog appeared in every tale, the fox and the dog appeared in every legend. The fox and the dog never stopped running, the fox and the dog never stopped chasing, the fox and the dog never stopped laughing. The fox and the dog were always together, the fox and the dog were always friends, the fox and the dog were always rivals. The fox and the dog filled the forest, the fox and the dog filled the meadow, the fox and the dog filled the valley. The fox and the dog filled the world, the fox and the dog filled the sky, the fox and the dog filled the earth. The fox and the dog filled the story, the fox and the dog filled the book, the fox and the dog filled the memory.\r\nThe fox and the dog ran through the forest many times. The fox was clever, the dog was loyal, and the tree was tall. The fox repeated the trick again and again, the dog repeated the bark again and again, and the tree repeated the shadow again and again. The fox and the dog appeared in every story, the fox and the dog appeared in every tale, the fox and the dog appeared in every legend. The fox and the dog never stopped running, the fox and the dog never stopped chasing, the fox and the dog never stopped laughing. The fox and the dog were always together, the fox and the dog were always friends, the fox and the dog were always rivals. The fox and the dog filled the forest, the fox and the dog filled the meadow, the fox and the dog filled the valley. The fox and the dog filled the world, the fox and the dog filled the sky, the fox and the dog filled the earth. The fox and the dog filled the story, the fox and the dog filled the book, the fox and the dog filled the memory.\r\nThe fox and the dog ran through the forest many times. The fox was clever, the dog was loyal, and the tree was tall. The fox repeated the trick again and again, the dog repeated the bark again and again, and the tree repeated the shadow again and again. The fox and the dog appeared in every story, the fox and the dog appeared in every tale, the fox and the dog appeared in every legend. The fox and the dog never stopped running, the fox and the dog never stopped chasing, the fox and the dog never stopped laughing. The fox and the dog were always together, the fox and the dog were always friends, the fox and the dog were always rivals. The fox and the dog filled the forest, the fox and the dog filled the meadow, the fox and the dog filled the valley. The fox and the dog filled the world, the fox and the dog filled the sky, the fox and the dog filled the earth. The fox and the dog filled the story, the fox and the dog filled the book, the fox and the dog filled the memory.\r\nThe fox and the dog ran through the forest many times. The fox was clever, the dog was loyal, and the tree was tall. The fox repeated the trick again and again, the dog repeated the bark again and again, and the tree repeated the shadow again and again. The fox and the dog appeared in every story, the fox and the dog appeared in every tale, the fox and the dog appeared in every legend. The fox and the dog never stopped running, the fox and the dog never stopped chasing, the fox and the dog never stopped laughing. The fox and the dog were always together, the fox and the dog were always friends, the fox and the dog were always rivals. The fox and the dog filled the forest, the fox and the dog filled the meadow, the fox and the dog filled the valley. The fox and the dog filled the world, the fox and the dog filled the sky, the fox and the dog filled the earth. The fox and the dog filled the story, the fox and the dog filled the book, the fox and the dog filled the memory.\r\nThe fox and the dog ran through the forest many times. The fox was clever, the dog was loyal, and the tree was tall. The fox repeated the trick again and again, the dog repeated the bark again and again, and the tree repeated the shadow again and again. The fox and the dog appeared in every story, the fox and the dog appeared in every tale, the fox and the dog appeared in every legend. The fox and the dog never stopped running, the fox and the dog never stopped chasing, the fox and the dog never stopped laughing. The fox and the dog were always together, the fox and the dog were always friends, the fox and the dog were always rivals. The fox and the dog filled the forest, the fox and the dog filled the meadow, the fox and the dog filled the valley. The fox and the dog filled the world, the fox and the dog filled the sky, the fox and the dog filled the earth. The fox and the dog filled the story, the fox and the dog filled the book, the fox and the dog filled the memory.\r\nThe fox and the dog ran through the forest many times. The fox was clever, the dog was loyal, and the tree was tall. The fox repeated the trick again and again, the dog repeated the bark again and again, and the tree repeated the shadow again and again. The fox and the dog appeared in every story, the fox and the dog appeared in every tale, the fox and the dog appeared in every legend. The fox and the dog never stopped running, the fox and the dog never stopped chasing, the fox and the dog never stopped laughing. The fox and the dog were always together, the fox and the dog were always friends, the fox and the dog were always rivals. The fox and the dog filled the forest, the fox and the dog filled the meadow, the fox and the dog filled the valley. The fox and the dog filled the world, the fox and the dog filled the sky, the fox and the dog filled the earth. The fox and the dog filled the story, the fox and the dog filled the book, the fox and the dog filled the memory.\r\nThe fox and the dog ran through the forest many times. The fox was clever, the dog was loyal, and the tree was tall. The fox repeated the trick again and again, the dog repeated the bark again and again, and the tree repeated the shadow again and again. The fox and the dog appeared in every story, the fox and the dog appeared in every tale, the fox and the dog appeared in every legend. The fox and the dog never stopped running, the fox and the dog never stopped chasing, the fox and the dog never stopped laughing. The fox and the dog were always together, the fox and the dog were always friends, the fox and the dog were always rivals. The fox and the dog filled the forest, the fox and the dog filled the meadow, the fox and the dog filled the valley. The fox and the dog filled the world, the fox and the dog filled the sky, the fox and the dog filled the earth. The fox and the dog filled the story, the fox and the dog filled the book, the fox and the dog filled the memory.\r\nThe fox and the dog ran through the forest many times. The fox was clever, the dog was loyal, and the tree was tall. The fox repeated the trick again and again, the dog repeated the bark again and again, and the tree repeated the shadow again and again. The fox and the dog appeared in every story, the fox and the dog appeared in every tale, the fox and the dog appeared in every legend. The fox and the dog never stopped running, the fox and the dog never stopped chasing, the fox and the dog never stopped laughing. The fox and the dog were always together, the fox and the dog were always friends, the fox and the dog were always rivals. The fox and the dog filled the forest, the fox and the dog filled the meadow, the fox and the dog filled the valley. The fox and the dog filled the world, the fox and the dog filled the sky, the fox and the dog filled the earth. The fox and the dog filled the story, the fox and the dog filled the book, the fox and the dog filled the memory.\r\nThe fox and the dog ran through the forest many times. The fox was clever, the dog was loyal, and the tree was tall. The fox repeated the trick again and again, the dog repeated the bark again and again, and the tree repeated the shadow again and again. The fox and the dog appeared in every story, the fox and the dog appeared in every tale, the fox and the dog appeared in every legend. The fox and the dog never stopped running, the fox and the dog never stopped chasing, the fox and the dog never stopped laughing. The fox and the dog were always together, the fox and the dog were always friends, the fox and the dog were always rivals. The fox and the dog filled the forest, the fox and the dog filled the meadow, the fox and the dog filled the valley. The fox and the dog filled the world, the fox and the dog filled the sky, the fox and the dog filled the earth. The fox and the dog filled the story, the fox and the dog filled the book, the fox and the dog filled the memory.\r\nThe fox and the dog ran through the forest many times. The fox was clever, the dog was loyal, and the tree was tall. The fox repeated the trick again and again, the dog repeated the bark again and again, and the tree repeated the shadow again and again. The fox and the dog appeared in every story, the fox and the dog appeared in every tale, the fox and the dog appeared in every legend. The fox and the dog never stopped running, the fox and the dog never stopped chasing, the fox and the dog never stopped laughing. The fox and the dog were always together, the fox and the dog were always friends, the fox and the dog were always rivals. The fox and the dog filled the forest, the fox and the dog filled the meadow, the fox and the dog filled the valley. The fox and the dog filled the world, the fox and the dog filled the sky, the fox and the dog filled the earth. The fox and the dog filled the story, the fox and the dog filled the book, the fox and the dog filled the memory.\r\nThe fox and the dog ran through the forest many times. The fox was clever, the dog was loyal, and the tree was tall. The fox repeated the trick again and again, the dog repeated the bark again and again, and the tree repeated the shadow again and again. The fox and the dog appeared in every story, the fox and the dog appeared in every tale, the fox and the dog appeared in every legend. The fox and the dog never stopped running, the fox and the dog never stopped chasing, the fox and the dog never stopped laughing. The fox and the dog were always together, the fox and the dog were always friends, the fox and the dog were always rivals. The fox and the dog filled the forest, the fox and the dog filled the meadow, the fox and the dog filled the valley. The fox and the dog filled the world, the fox and the dog filled the sky, the fox and the dog filled the earth. The fox and the dog filled the story, the fox and the dog filled the book, the fox and the dog filled the memory.\r\nThe fox and the dog ran through the forest many times. The fox was clever, the dog was loyal, and the tree was tall. The fox repeated the trick again and again, the dog repeated the bark again and again, and the tree repeated the shadow again and again. The fox and the dog appeared in every story, the fox and the dog appeared in every tale, the fox and the dog appeared in every legend. The fox and the dog never stopped running, the fox and the dog never stopped chasing, the fox and the dog never stopped laughing. The fox and the dog were always together, the fox and the dog were always friends, the fox and the dog were always rivals. The fox and the dog filled the forest, the fox and the dog filled the meadow, the fox and the dog filled the valley. The fox and the dog filled the world, the fox and the dog filled the sky, the fox and the dog filled the earth. The fox and the dog filled the story, the fox and the dog filled the book, the fox and the dog filled the memory.\r\nThe fox and the dog ran through the forest many times. The fox was clever, the dog was loyal, and the tree was tall. The fox repeated the trick again and again, the dog repeated the bark again and again, and the tree repeated the shadow again and again. The fox and the dog appeared in every story, the fox and the dog appeared in every tale, the fox and the dog appeared in every legend. The fox and the dog never stopped running, the fox and the dog never stopped chasing, the fox and the dog never stopped laughing. The fox and the dog were always together, the fox and the dog were always friends, the fox and the dog were always rivals. The fox and the dog filled the forest, the fox and the dog filled the meadow, the fox and the dog filled the valley. The fox and the dog filled the world, the fox and the dog filled the sky, the fox and the dog filled the earth. The fox and the dog filled the story, the fox and the dog filled the book, the fox and the dog filled the memory.\r\nThe fox and the dog ran through the forest many times. The fox was clever, the dog was loyal, and the tree was tall. The fox repeated the trick again and again, the dog repeated the bark again and again, and the tree repeated the shadow again and again. The fox and the dog appeared in every story, the fox and the dog appeared in every tale, the fox and the dog appeared in every legend. The fox and the dog never stopped running, the fox and the dog never stopped chasing, the fox and the dog never stopped laughing. The fox and the dog were always together, the fox and the dog were always friends, the fox and the dog were always rivals. The fox and the dog filled the forest, the fox and the dog filled the meadow, the fox and the dog filled the valley. The fox and the dog filled the world, the fox and the dog filled the sky, the fox and the dog filled the earth. The fox and the dog filled the story, the fox and the dog filled the book, the fox and the dog filled the memory.";
            paragraph = paragraph.ToLower();
            string cleaned = "";

            for (int i = 0; i < paragraph.Length; i++)
            {
                if (char.IsLetter(paragraph[i]))
                    cleaned += paragraph[i];

                else if (char.IsWhiteSpace(paragraph[i]))
                {
                    cleaned += " ";
                }

            }
            string[] words = cleaned.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var result = words
                .GroupBy(w => w)
                .Select(g => new { Word = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count);

            foreach (var item in result)
            {
                Console.WriteLine(item.Word + ": " + item.Count);
            }
            Console.WriteLine(new string('-', 30));



        }
        public static void Day05()
        {
            int[] numbers;
            numbers = new int[10];

            for (int i = 0; i < numbers.Length; i++)
            {
                while (true)
                {
                    Console.WriteLine($"Enter an integer {i + 1} ");
                    string? input = Console.ReadLine();

                    if (int.TryParse(input, out int value))
                    {
                        numbers[i] = value;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input");
                    }

                }
            }
            Console.WriteLine("\n Entered numbers :");
            foreach (int num in numbers)
            {
                Console.WriteLine(num + " ");
            }
            int sum = numbers.Sum();
            double average = numbers.Average();
            int max = numbers.Max();
            int min = numbers.Min();
            int count = numbers.Count(x => x > average);
            int[] reversed =(numbers.Reverse().ToArray());

            int[] sorted = numbers.OrderBy(n => n).ToArray();
            int length = sorted.Length;
            double median = length % 2 == 1 ? sorted[length / 2] : (sorted[length / 2 - 1] + sorted[length / 2]) / 2;

            Console.WriteLine("Statistics lab result");
            Console.WriteLine($"sum = {sum} , average = {average} , max = {max}, min = {min} ,count = {count} ,  , median = {median}");
            Console.WriteLine(string.Join(", ", reversed));


        }

    }
}
        
    
