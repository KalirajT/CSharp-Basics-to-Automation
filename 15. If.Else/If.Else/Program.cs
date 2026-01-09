class ifElseClass
{
    public static void Main(string[] args)
    {
     /*  Syntax
         
           if (condition)                         The condition must be a boolean (true / false)
             {                                    if should be lower case {} - Should be curly braces
               /Code runs if condition is TRUE
             } 
     */

        if (20 > 18)
        {
            Console.WriteLine("20 is bigger than 18");
        }

        int x = 1;
        int y = 2;

        if (x < y)
        {
            Console.WriteLine(" x is less than y ");
        }

        //-----The else Statement-----
        /*   Syntax
              if (condition)
                 {
                      // block of code to be executed if the condition is True
                 } 
                   else 
                 {
                      // block of code to be executed if the condition is False
                 }
        */

        int age = 16;

        if (age >= 18)
        {
            Console.WriteLine("You are eligible to vote");
        }
        else
        {
            Console.WriteLine("You are NOT eligible to vote");
        }

        int time = 12;
        if (time < 13) 
        {
            Console.WriteLine("Good Morning");
        
        }
        else
        {
            Console.WriteLine("Good Evening");
        }




            Console.ReadKey();
}
}