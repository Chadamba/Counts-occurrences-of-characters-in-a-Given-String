
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the word");
        string input = Console.ReadLine();

        Dictionary<char, int> count = new Dictionary<char, int>();

        foreach (char c in input)
        {
            if (count.ContainsKey(c))
            {
                count[c]++;
            }
            else
            {
                count[c] = 1;
            }
        }

        Console.WriteLine("\n------------------------------------");
        Console.ForegroundColor = ConsoleColor.Green;

        List<KeyValuePair<char, int>> sortedList = count.ToList();
        sortedList.Sort((pair1, pair2) => pair1.Value.CompareTo(pair2.Value));

        Console.WriteLine("Символы по возрастанию количества:");

        foreach (KeyValuePair<char, int> pair in sortedList)
        {
            Console.WriteLine($"'{pair.Key}': {pair.Value} раз");
        }

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("------------------------------------");
    }
}