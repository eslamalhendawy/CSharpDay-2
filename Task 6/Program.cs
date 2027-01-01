using System.Diagnostics;

namespace Task_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int count = 0;
            Stopwatch s = new Stopwatch();
            s.Start();
            for (int i = 1; i < 100_000_000; i++)
            {
                string number = i.ToString();

                foreach(char digit in number)
                {
                    if(digit == '1')
                    {
                        count++;
                    }
                }
            }
            s.Stop();
            Console.WriteLine($"Count of 1s: {count}");
            Console.WriteLine($"Time taken by method 1: {s.ElapsedMilliseconds} ms");
            count = 0;
            s.Reset();
            s.Start();
            for(int i = 1; i < 100_000_000; i++)
            {
                int number = i;
                while(number > 0)
                {
                    if(number % 10 == 1)
                    {
                        count++;
                    }
                    number /= 10;
                }
            }
            s.Stop();
            Console.WriteLine($"Count of 1s: {count}");
            Console.WriteLine($"Time taken by method 2: {s.ElapsedMilliseconds} ms");
        }
    }
}
