namespace Ex08and09and10CreateAccessPrintDictionaryItems
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // 8. Create a Dictionary with country names as keys and capitals as values.
            Dictionary<string, string> capitals = new Dictionary<string, string>();

            bool addMoreCapitals = true;

            while (addMoreCapitals)
            {
                Console.WriteLine("-----------------------------------------------------------");
                Console.WriteLine("Enter a Country-Capital pair (Example: Bulgaria-Sofia): ");
                string input = Console.ReadLine()!;

                if (input != string.Empty)
                {
                    string[] separatedInput = input.Split("-").ToArray();

                    string country = separatedInput[0];
                    string capital = separatedInput[1];

                    capitals.Add(country, capital);

                    Console.Write("Would you like to add another? (Y / N) : ");
                    string repeatAddition = Console.ReadLine()!;

                    if (repeatAddition.ToUpper() == "Y")
                    {
                        addMoreCapitals = true;
                    }
                    else
                    {
                        addMoreCapitals = false;
                    }
                }
                else
                {
                    Console.WriteLine("You have entered empty value. Try again.");
                }
            }

            Console.WriteLine("-----------------------------------------------------------");
            Console.WriteLine("Your full list of Countries-Capitals is:");
            PrintAllValues(capitals);


            // 9. Access a value from the Dictionary using a key.

            Console.WriteLine("-----------------------------------------------------------");
            Console.Write("Would you want to select a specific Capital? (Y / N) : ");
            string wantsToSelectCapital = Console.ReadLine()!;
            if (wantsToSelectCapital.ToUpper() == "Y")
            {
                Console.Write("Type the name of the Country from the list: ");
                string selectedCountry = Console.ReadLine()!;
                if (capitals.ContainsKey(selectedCountry))
                {
                    Console.WriteLine($"The capital of {selectedCountry} is -> {capitals[selectedCountry]}");                    
                }
                else
                {
                    Console.WriteLine("No such Country in your list. Bye!");
                }
            }
            else
            {
                Console.WriteLine("Bye! Have a nice day!!!");
            }
        }

        // 10. Iterate over a Dictionary and print each key-value pair.
        public static void PrintAllValues(Dictionary<string, string> dictionary)
        {
            foreach (var kvp in dictionary)
            {
                Console.WriteLine($"{kvp.Key} -> {kvp.Value}");
            }
        }
    }
}