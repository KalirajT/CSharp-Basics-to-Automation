class MathInCSharp
{
    public static void Main(string[] args)
    {
        //----C# Math----
        Console.WriteLine(Math.Max(3, 5));
        Console.WriteLine(Math.Min(3, 5));
        Console.WriteLine(Math.Sqrt(36));
        Console.WriteLine(Math.Abs(-4.44)); // returns the absolute (positive) value of x
        Console.WriteLine(Math.Round(-3.23));

        // Find Sqrt from user input
        Console.WriteLine("Enter your value: ");
        string? q = Console.ReadLine();
                                                 // Math.Sqrt() and Math.Abs() does NOT accept string, Math.Sqrt() accepts only double
                                                 // Math methods NEVER accept string User input must always be converted to a numeric type first
        Double number = Convert.ToDouble(q);     // step 1: string → double
        Double result = Math.Sqrt(number);       // step 2: sqrt
        Console.WriteLine("Sqrt value is " + result );
        Console.WriteLine("Sqrt value of " + number + " is: " + result);



        //Find min and Max from user input
        Console.WriteLine("Enter first number:");
        string? input1 = Console.ReadLine();

        Console.WriteLine("Enter second number:");
        string? input2 = Console.ReadLine();

        double num1 = Convert.ToDouble(input1);
        double num2 = Convert.ToDouble(input2);

        double minValue = Math.Min(num1, num2);
        double maxValue = Math.Max(num1, num2);

        Console.WriteLine("Minimum value between " + num1 + " and " + num2 + " is: " + minValue);
        Console.WriteLine("Maximum value between " + num1 + " and " + num2 + " is: " + maxValue);

        // Find absolute (positive) value & round off value from user input
        Console.WriteLine("Enter the negative value that you want to change it to + : ");
        String? input3 = Console.ReadLine();   // Input example -12.5 -13.5

        double num3 = Convert.ToDouble(input3);
        double absValueIS = Math.Abs(num3);       // Math.Abs() accepts numeric types (int, double, decimal, etc.)
        double roundOffvalueIs = Math.Round(num3);
        double absAndRoundOffValueIs = Math.Round(Math.Abs(num3));
        
        Console.WriteLine("The absolute positive value of " + num3 + " is: " + absValueIS); // output => 12.5 13.5
        Console.WriteLine("The round off value of " + num3 + " is: " + roundOffvalueIs);    // -12  -14
        Console.WriteLine("The positive and Round off value of " + num3 + " is: " + absAndRoundOffValueIs); // 12  14
        
        // C# rounds to the nearest EVEN number  so (12.5)  → 12 ,  (13.5)  → 14  
        // If we need “Normal” Rounding (Away from Zero) we must explicitly say it.
        double ExplicitabsAndRoundOffValueIs = Math.Round(Math.Abs(num3), MidpointRounding.AwayFromZero);
        Console.WriteLine("The positive and Round off value of " + num3 + " is: " + ExplicitabsAndRoundOffValueIs); // 13 14
        // example => Double x = Math.Round(12.5, MidpointRounding.AwayFromZero); then it becomes 13 not 12 



        int e = 2;
        int j = 3;
        Console.WriteLine(Math.Min(e, j));  //2
        Console.WriteLine(Math.Max(e, j));  //3
    }
}