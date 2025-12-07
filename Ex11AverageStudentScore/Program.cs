namespace Ex11AverageStudentScore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, int> studentScores = new Dictionary<string, int>();

            bool addMoreScores = true;

            while (addMoreScores)
            {
                Console.WriteLine("-----------------------------------------------------------");
                Console.WriteLine("Enter a Student-Score pair (Example: Georgi-6): ");
                string input = Console.ReadLine()!;

                if (input != string.Empty)
                {
                    string[] separatedInput = input.Split("-").ToArray();

                    string student = separatedInput[0];
                    int score = int.Parse(separatedInput[1]);

                    studentScores.Add(student, score);

                    Console.Write("Would you like to add another? (Y / N) : ");
                    string repeatAddition = Console.ReadLine()!;

                    if (repeatAddition.ToUpper() == "Y")
                    {
                        addMoreScores = true;
                    }
                    else
                    {
                        addMoreScores = false;
                    }
                }
                else
                {
                    Console.WriteLine("You have entered empty value. Try again.");
                }
            }
            Console.WriteLine("-----------------------------------------------------------");
            Console.WriteLine("The list of the students in this class and their score is the following: ");
            PrintAllValues(studentScores);

            Console.WriteLine("-----------------------------------------------------------");
            Console.WriteLine("The average score of the students is: " + CalculateAverageScore(studentScores)); 

        }

        private static decimal CalculateAverageScore(Dictionary<string, int> studentScores)
        {
            decimal sum = 0m;
            foreach (var item in studentScores)
            {
                sum += item.Value;
            }
            decimal averageScore = sum / studentScores.Count;
            return averageScore;
        }

        public static void PrintAllValues(Dictionary<string, int> dictionary)
        {
            foreach (var kvp in dictionary)
            {
                Console.WriteLine($"{kvp.Key} -> {kvp.Value}");
            }
        }
    }
}
