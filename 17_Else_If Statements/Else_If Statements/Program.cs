using System.Collections.Generic;
using System.Runtime.Intrinsics.X86;

class elseIfStatement
{
    public static void Main (string[] args)
    {
        /* -----The else if Statement----- 
        Use the else if statement to specify a new condition if the first condition is False.
        else if is used when there are MORE THAN TWO conditions */

        /* Syntax
        if (condition1)
           {
               // block of code to be executed if condition1 is True
           }
        else if (condition2)
           {
               // block of code to be executed if the condition1 is false and condition2 is True
           }
        else
           {
               // block of code to be executed if the condition1 is false and condition2 is False
           }         */

        int a = 24;
        if (a < 10)
        {
            Console.WriteLine("Good Morning");

        }
        else if (a < 20)
        {
            Console.WriteLine("Good Evening");
        }
        else
        {
            Console.WriteLine("Good night");
        }



         Console.ReadKey();
    }
}