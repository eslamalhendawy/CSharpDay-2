using System.Diagnostics.Metrics;

namespace Day_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] grades = new int[10];
            int counter = 0;
            
            do {
                Console.Write($"Enter grade {counter + 1}: ");
                int temp = int.Parse(Console.ReadLine());
                if(temp >= 0 && temp <= 100)
                {
                    grades[counter] = temp;
                    counter++;
                }
                else
                {
                    Console.WriteLine("Invalid grade. Please enter a grade between 0 and 100.");
                }
            }
            while(counter < 10);
            int passed = 0;
            int failed = 0;
            int maxGrade = grades[0];
            int minGrade = grades[0];
            int total = 0;

            for (int i = 0; i < grades.Length; i++)
            {
                int grade = grades[i];
                total += grade;
                if(grade > maxGrade)
                {
                    maxGrade = grade;
                }
                if (grade < minGrade)
                {
                    minGrade = grade;
                }

                string result = grade switch
                {
                    >= 90 => "Excellent",
                    >= 75 => "Very Good",
                    >= 50 => "Pass",
                    _ => "Fail"
                };
                Console.WriteLine($"Grade {i + 1}: {grade} - {result}");
            }


            double average = (double)total / grades.Length;
            Console.WriteLine($"Maximum grade: {maxGrade}");
            Console.WriteLine($"Minimum grade: {minGrade}");
            Console.WriteLine($"Average grade: {average}");
        }
    }
}
