class ExtractLetter
{
    public static void Main(string[] args)
    {
        // Step 1: Get text from user
        Console.WriteLine("Enter your preferred text:");
        string? text = Console.ReadLine();

        // Step 2: Get letter from user
        Console.WriteLine("Enter the letter you want to extract:");
        string? letter = Console.ReadLine();

        // Step 3: Validate input (basic safety)
        if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(letter))
        {
            Console.WriteLine("Text or letter cannot be empty.");
            return;
        }

        // Step 4: Find first occurrence
        int index = text.IndexOf(letter);

        if (index == -1)
        {
            Console.WriteLine($"The letter '{letter}' was not found in the text.");
        }
        else
        {
            Console.WriteLine($"The letter '{letter}' was found at positions:");

            // Step 5: Loop to find all occurrences
            while (index != -1)
            {
                Console.WriteLine(index);
                index = text.IndexOf(letter, index + 1);
            }
        }
    }
}
