namespace Task_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter String:");
            string sentance = Console.ReadLine();
            string[] words = sentance.Split(" ");
            Array.Reverse(words);
            string result = String.Join(" ", words);
            Console.WriteLine($"Reversed String: {result}");
        }
    }
}
