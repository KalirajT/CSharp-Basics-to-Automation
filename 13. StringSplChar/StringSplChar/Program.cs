class StringSplChar
{
    public static void Main (String[] args)
    {
        //-----escape character.-----
        //string txt = "We are the so-called "Vikings" from the north."; //Error 
        // The solution to avoid this problem, is to use the backslash escape character.

        string txt = "We are the so-called \"Vikings\" from the north.";  //  \"  inserts a double quote in a string
        string txt2 = "We are the so-called \'Vikings\' from the north."; //  \'  inserts a single quote in a string
        string txt3 = "The character \\ is called backslash.";            //  \  inserts a single backslash in a string      
        string txt4 = "Hello\nWorld";                                     //  \n – New Line
        string txt5 = "Name\tAge";                                        //  \t – Tab Space
        string txt6 = "John\t25";                                         //  \t – Tab Space
        string path = "C:\\Users\\Admin\\Documents";
        string path2 = @"C:\Users\Admin\Documents";   // Verbatim String  // Instead of escaping everything, you can use @.
        string path3 = @"Hello  World
ayya";

        Console.WriteLine (txt);
        Console.WriteLine (txt2);
        Console.WriteLine (txt3);
        Console.WriteLine (txt4);
        Console.WriteLine (txt5);
        Console.WriteLine (txt6);
        Console.WriteLine(path);
        Console.WriteLine (path2);
        Console.WriteLine (path3);

        // C# processes special characters ONLY when compiling code, User input spl char are treated as normal text
        Console.WriteLine("EnterYourCharWithSplChar");
        string? text = Console.ReadLine();
        Console.WriteLine(text);   /* if user types inout as A\nB then output is A\nB not A
                                                                                          B */


    }
}