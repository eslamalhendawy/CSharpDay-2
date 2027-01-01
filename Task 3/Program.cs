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
                int highestScore = 0;
                int counter = 0;
                Console.WriteLine($"Team {i + 1} Stats:");

                for (int j = 0; j < teams[i].Length; j++)
                {
                    totalScore += teams[i][j];
                    if(teams[i][j] > highestScore)
                    {
                        highestScore = teams[i][j];
                    }
                    if(teams[i][j] >= 50)
                    {
                        counter++;
                    }
                }
                Console.WriteLine($"Total Score: {totalScore}");
                double averageScore = (double)totalScore / teams[i].Length;
                Console.WriteLine($"Average Score: {averageScore}");
                string message = averageScore switch
                {
                    >= 80 => "Strong",
                    >= 60 => "Good",
                    _ => "Needs Improvement"
                };
                Console.WriteLine($"Team {i + 1} Performance: {message}");
                Console.WriteLine($"Team {i + 1} Highest Score: {highestScore}");
                Console.WriteLine($"Number of players with score >= 50: {counter}");
            }
        }
    }
}
