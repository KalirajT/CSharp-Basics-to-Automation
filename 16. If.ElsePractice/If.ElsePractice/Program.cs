class voteCheckUsingIf
{
    public static void Main(string[] args)
    {
        Console.Write("Enter your age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        if (age > 18)
        {
            Console.WriteLine("You are eligible to Vote");
        }

        Console.Write("Enter your CGPA: ");
        double cgpa = Convert.ToDouble(Console.ReadLine());

        if (cgpa > 8)
        {
            Console.WriteLine("You are elible to attend the interview");
        }
        else
        {
            Console.WriteLine("Sorry! You are not eligible to attend the interview");
        }
        

        Console.Write("Enter your user name: ");

        string? username = Console.ReadLine();

        if (username == "kaliraj")
        {
            Console.WriteLine("Access Granted");
        }
        else
        {
            Console.WriteLine("Access Denied");

        }
        Console.ReadKey();
    }
}