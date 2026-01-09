class elseIfPractice
{
    public static void Main(string[] args)
    {
        Console.Write("Enter your Mark: ");
        int mark = Convert.ToInt32(Console.ReadLine());

        if (mark > 90)
        {
            Console.WriteLine("GRADE A");
        }
        else if (mark > 50)
        {
            Console.WriteLine("GRADE B");
        }
        else 
        { 
        Console.WriteLine("GRADE C");
        }
    Console.ReadKey();
    }
}