namespace Task_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the number of teams: ");
            int numberOfTeams = int.Parse(Console.ReadLine());
            int[][] teams = new int[numberOfTeams][];
            for(int i = 0; i < teams.Length; i++)
            {
                Console.Write($"Enter the number of players in team {i + 1}: ");
                int numberOfPlayers = int.Parse(Console.ReadLine());
                teams[i] = new int[numberOfPlayers];
            }

            for(int i = 0; i< teams.Length; i++)
            {
                Console.WriteLine($"Enter the scores for team {i + 1}:");
                for (int j = 0; j < teams[i].Length; j++)
                {
                    Console.Write($"Player {j + 1} score: ");
                    teams[i][j] = int.Parse(Console.ReadLine());
                }
            }

            for (int i = 0; i < teams.Length; i++)
            {
                int totalScore = 0;
                Console.WriteLine($"Team {i + 1} Stats:");

                for (int j = 0; j < teams[i].Length; j++)
                {
                    totalScore += teams[i][j];
                }
                Console.WriteLine($"Total Score: {totalScore}");
                double averageScore = (double)totalScore / teams[i].Length;
                Console.WriteLine($"Average Score: {averageScore}");
            }
        }
    }
}
