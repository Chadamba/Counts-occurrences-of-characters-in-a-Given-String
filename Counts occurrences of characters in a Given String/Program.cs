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
        Console.WriteLine("" +
            "\n------------------------------------");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Статистика символов");

        foreach (var pair in count)
        {
            char symbol = pair.Key;
            int number = pair.Value;
            string displaySymbol = symbol switch
            {
                ' ' => "[пробел]",
                '\t' => "[таб]",
                '\n' => "[новая строка]",
                '\r' => "[возврат каретки]",
                _ => symbol.ToString()
            };

            Console.WriteLine($"{displaySymbol}: {number} раз");
        }
            Console.ForegroundColor = ConsoleColor.White;
    }
}