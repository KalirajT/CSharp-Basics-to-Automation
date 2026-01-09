class StringUserPractice
{
    public static void Main(string[] args)
    {
        // =====================================================
        // 1. TAKE USER INPUT STRING
        // =====================================================
        Console.WriteLine("Enter your preferred text:");
        string? text = Console.ReadLine();

        // Safety check (basic)
        if (string.IsNullOrEmpty(text))
        {
            Console.WriteLine("Text cannot be empty.");
            return;
        }

        // =====================================================
        // 2. ACCESS STRING USING INDEX
        // =====================================================
        Console.WriteLine("\nAccessing characters:");
        Console.WriteLine("First character: " + text[0]);
        Console.WriteLine("Last character: " + text[text.Length - 1]);

        // =====================================================
        // 3. TOUPPER & TOLOWER
        // =====================================================
        Console.WriteLine("\nUppercase: " + text.ToUpper());
        Console.WriteLine("Lowercase: " + text.ToLower());

        // =====================================================
        // 4. STRING LENGTH
        // =====================================================
        Console.WriteLine("\nLength of text: " + text.Length);

        // =====================================================
        // 5. CONTAINS()
        // =====================================================
        Console.WriteLine("\nEnter a word to check if it exists:");
        string? checkText = Console.ReadLine();

        Console.WriteLine("Contains result: " + text.Contains(checkText));

        // =====================================================
        // 6. INDEXOF() – FIRST OCCURRENCE
        // =====================================================
        Console.WriteLine("\nEnter a letter to find its first position:");
        string? letter = Console.ReadLine();

        int firstIndex = text.IndexOf(letter);
        Console.WriteLine("First occurrence index: " + firstIndex);

        // =====================================================
        // 7. LASTINDEXOF() – LAST OCCURRENCE
        // =====================================================
        int lastIndex = text.LastIndexOf(letter);
        Console.WriteLine("Last occurrence index: " + lastIndex);

        // =====================================================
        // 8. FIND SECOND OCCURRENCE (IF EXISTS)
        // =====================================================
        if (firstIndex != -1)
        {
            int secondIndex = text.IndexOf(letter, firstIndex + 1);
            Console.WriteLine("Second occurrence index: " + secondIndex);
        }

        // =====================================================
        // 9. SUBSTRING USING INDEX
        // =====================================================
        if (firstIndex != -1)
        {
            string extracted = text.Substring(firstIndex);
            Console.WriteLine("\nSubstring from first occurrence: " + extracted);
        }

        // =====================================================
        // 10. EXTRACT LAST WORD USING LASTINDEXOF + SUBSTRING
        // =====================================================
        int lastSpace = text.LastIndexOf(" ");
        if (lastSpace != -1)
        {
            string lastWord = text.Substring(lastSpace + 1);
            Console.WriteLine("Last word: " + lastWord);
        }

        // =====================================================
        // 11. TRIM()
        // =====================================================
        Console.WriteLine("\nEnter text with extra spaces:");
        string? spacedText = Console.ReadLine();
        Console.WriteLine("After Trim: '" + spacedText.Trim() + "'");

        // =====================================================
        // 12. STRING CONCATENATION – ALL METHODS
        // =====================================================
        Console.WriteLine("\nEnter username:");
        string? user = Console.ReadLine();

        Console.WriteLine("Enter login attempts:");
        int attempts = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Concatenation: " + user + " logged in after " + attempts + " attempts");
        Console.WriteLine("string.Concat: " + string.Concat(user, " logged in after ", attempts, " attempts"));
        Console.WriteLine($"Interpolation: {user} logged in after {attempts} attempts");

        // =====================================================
        // 13. NUMBERS + STRINGS BEHAVIOR
        // =====================================================
        Console.WriteLine("\nNumbers + Strings behavior:");
        Console.WriteLine("Age is " + 25 + 5);
        Console.WriteLine("Age is " + (25 + 5));
    }
}
