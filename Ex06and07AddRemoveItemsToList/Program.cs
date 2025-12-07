namespace Ex06and07AddRemoveItemsToList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Input 5 names to the list below while ignoring the empty strings
            Console.WriteLine("=====================================================");
            Console.WriteLine("Hello! Add 5 names to the list below:");

            List<string> namesList = new List<string>();

            while (namesList.Count < 5)
            {
                string name = Console.ReadLine()!;
                if (name != string.Empty)                            
                {
                    namesList.Add(name);
                }
            }

            Console.WriteLine("=====================================================");
            Console.WriteLine("This is the full list of added names: ");
            PrintAllListNames(namesList);


            // Removal from the list
            Console.WriteLine("=====================================================");
            Console.Write("Remove a Name from the list: ");

            string nameToBeRemoved = Console.ReadLine()!;

            if (namesList.Contains(nameToBeRemoved))
            {
                namesList.Remove(nameToBeRemoved);
                Console.WriteLine("=====================================================");
                Console.WriteLine("Updated list after Removal: ");
                PrintAllListNames(namesList);
            }
            else
            {
                Console.WriteLine($"Person with such name: {nameToBeRemoved} does NOT exist.");
                Console.WriteLine("Your list remains unchanged: ");
                PrintAllListNames(namesList);
            }
        }

        private static void PrintAllListNames(List<string> namesList)
        {
            foreach (string name in namesList)
            {
                Console.WriteLine(name);         
            }            
        }
    }
}
