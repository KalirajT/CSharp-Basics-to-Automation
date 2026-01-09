class UserInputAndNumbers
{
    public static void Main(string[] args)
    {
        Console.Write("Enter your User Name:");    // Write and WriteLine

        string username = Console.ReadLine(); // The green line appears because Console.ReadLine() can return null,
                                              // string? username = Console.ReadLine();  user saying that - “I accept that this value might be null.”
                                              // Enter without typing → empty string ""
                                              // No input at all → null

        Console.WriteLine("Username is: " + username);


        Console.Write("Enter your age: ");
        // int age = Console.ReadLine();               // The Console.ReadLine() method returns a string. so Cannot implicitly convert type 'string' to 'int'
        int age = Convert.ToInt32(Console.ReadLine()); // for that we can convert any type explicitly, by using one of the Convert.To methods:
        Console.WriteLine("Your age is: " + age);      // system.Format xception might you encounter if the user inputs text when an integer is expected 


        Console.Write("Enter the num 1 : ");
        double a = Convert.ToDouble(Console.ReadLine());
        Console.Write("Enter the num 2 : ");
        double b = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Sum is: " + (a + b));
        Console.ReadKey();

    }

}