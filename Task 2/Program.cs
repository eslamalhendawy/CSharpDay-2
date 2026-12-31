namespace Task_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] sales = new int[3, 4];
            for (int i = 0; i < 3; i++) { 
                for(int j = 0; j < 4; j++)
                {
                    Console.Write($"Enter Product {i + 1}, Day {j + 1} Sales: ");
                    sales[i, j] = int.Parse(Console.ReadLine());
                }
            }

            int topProductIndex = 0;
            int totalProductSales = 0;

            for(int i = 0; i < sales.GetLength(0); i++)
            {
                int totalSales = 0;
                for (int j = 0; j < sales.GetLength(1); j++)
                {
                    totalSales += sales[i, j];
                }

                if(totalSales > totalProductSales)
                {
                    totalProductSales = totalSales;
                    topProductIndex = i;
                }

                Console.WriteLine($"Total sales for product {i + 1}: {totalSales}");
            }

            Console.WriteLine($"Best selling product: {topProductIndex + 1}");

            int topDayIndex = 0;
            int totalDaySales = 0;
            int grandTotal = 0;
            for (int i = 0; i < sales.GetLength(1); i++)
            {
                int totalSales = 0;
                for (int j = 0; j < sales.GetLength(0); j++)
                {
                    totalSales += sales[j, i];
                }

                grandTotal += totalSales;
                if (totalSales > totalDaySales)
                {
                    totalDaySales = totalSales;
                    topDayIndex = i;
                }
                Console.WriteLine($"Total sales for day {i + 1}: {totalSales}");
            }
            Console.WriteLine($"Best selling day: {topDayIndex + 1}");
            Console.WriteLine($"Grand total sales: {grandTotal}");
        }
    }
}
