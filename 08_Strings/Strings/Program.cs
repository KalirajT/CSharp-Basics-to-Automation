class Strings
{
    public static void Main(string[] args)
    {
        string firstName = "Karthi";
        string lastName = "Raj T!";

        string fullName = firstName + " " + lastName;
        Console.WriteLine(fullName);

        Console.WriteLine("Age is " + 25 + 5);    // ❌ output is Age is 255 Because "Age is " makes everything string.
        Console.WriteLine("Age is " + (25 + 5));  // ✔️ Output is Age is 30

        //-----String Length-----
        string random = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";     // length of a string can be found with the "Length" property
        Console.WriteLine(random.Length);
        Console.WriteLine("The length of the txt string is: " + random.Length);

        //-----Other String Methods----- 
        string text = "Hello World";         // returns a copy of the string converted to uppercase or lowercase:
        // Syntax - variablename.ToUpper()
        Console.WriteLine(text.ToUpper());   // ToUpper() - Outputs "HELLO WORLD"
        Console.WriteLine(text.ToLower());   // ToLower() - Outputs "hello world"

        Console.WriteLine("Enter your random words");
        string? a = Console.ReadLine();
        Console.WriteLine(a.ToLower());      // If a is null: a.ToLower()  runtime error
        Console.WriteLine(a.ToUpper());

        string u = "qAqAqA";
        string v = u.ToLower();  // They return a new string
        Console.WriteLine(v);

  
    }

}