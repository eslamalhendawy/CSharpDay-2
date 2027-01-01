namespace Task_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int arrLength;
            Console.Write("Enter the length of the array: ");
            arrLength = int.Parse(Console.ReadLine());
            int[] arr = new int[arrLength];
            for (int i = 0; i < arrLength; i++)
            {
                Console.Write($"Enter element {i + 1}: ");
                arr[i] = int.Parse(Console.ReadLine());
            }
            int distance = 0;
            for (int i = 0; i < arrLength; i++)
            {
                
                for(int j = 0; j < arrLength; j++)
                {
                    if (arr[i] == arr[j])
                    {
                        if(Math.Abs(i - j) > distance)
                        {
                            distance = Math.Abs(i - j);
                        }
                    }
                }
            }
            Console.WriteLine($"Longest Distance is: {distance}");
        }
    }
}
