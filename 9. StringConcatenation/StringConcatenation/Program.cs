class StringConcatenation
{
public static void Main (string[] args)
    {
        string firstName = "John "; 
        string lastName = "Doe ";
        string name = firstName + lastName; // + operator can be used between strings to combine is called concatenation
        Console.WriteLine(name);
        Console.WriteLine(lastName);
        Console.WriteLine(firstName + lastName);
        Console.WriteLine(lastName + firstName);

        //----- String Concatenation - string.Concat() method-----

        string fName = "kali ";
        string lName = "raj ";
        string name1 = string.Concat(fName, lName, " T"); // within () we dont use + for merging , just varibles with commas-separated values
        Console.WriteLine(name1);                          
        Console.WriteLine(string.Concat(fName, lName, name1, 4)); // It does convert numbers to strings automatically

        int a = 10;
        int b = 20;
        int sum = a + b;                              
        Console.WriteLine(string.Concat("Sum is ", a, b));     // Sum is 1020   // ❌ This is NOT addition ✔  This is string joining
        Console.WriteLine(string.Concat("Sum is ", sum));      // Sum is 30
        Console.WriteLine(string.Concat("Sum is ", a + b));    // Sum is 30
        Console.WriteLine(string.Concat("Sum is ", a + b, a)); // Sum is 3010



        //-----Adding Numbers and Strings-----
        int x = 10;
        int y = 20;
        int z = x + y;             // z will be 30 (an integer/number)
        Console.WriteLine(z);

        string s = "10";
        string d = "20";
        string c = s + d + "30";  // c will be 102030 (a string)
        Console.WriteLine(c);


        //----- String Interpolation -  method-----   String interpolation was introduced in C# version 6.
        // Syntax - $"text {variable}"   No space between text and $
        string dad = "Gold";                  // which substitutes values of variables into placeholders 
        string mom = "alam";                  // you do not have to worry about spaces, like with concatenation:
        string dadmom = $"My full name is: {dad} {mom}";       // My full name is: Gold alam     - Note the space
        string momdad = $"My full name is: {mom} {dad}{dad}";  // My full name is: alam GoldGold - Note the space carefully
        Console.WriteLine(dadmom);
        Console.WriteLine(momdad);

        string user = "Admin";
        int attempts = 3;
        Console.WriteLine($"User {user} logged in after {attempts} attempts");                       //Interpolation method = No comma inbetween
        Console.WriteLine($"User {user} logged in after {attempts} attempts {a+b}");                 //Interpolation method = No comma inbetween
        Console.WriteLine("User " + user + " logged in after " + attempts + " attempts " );          //Concatenation Method = + included inbetween
        Console.WriteLine(string.Concat("User ", user, " logged in after ", attempts, " attempts")); //string.Concat method = just comma separated
        Console.WriteLine(string.Concat("User ", user, " logged in after ", attempts, " attempts ", (a+b))); //string.Concat method = just comma separated

    }

}