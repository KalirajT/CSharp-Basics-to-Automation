using System.Data;
using System.Linq.Expressions;

class switchClass
{
    public static void Main(string[] args)
    {
        /* -----C# Switch Statements----- 
        SYNTAX                          switch finds where to start, break decides where to stop
        switch (expression)
        {
            case value1:
                // code
                break;                // Without break, execution continues to next case

            case value2:
                // code
                break;

            default:                  // Runs when no case matches
                // code
                break;
        }

                 Rule 1: switch checks only one variable 
                 Rule 2: case values must be constant
                 The value of the expression is compared with the values of each case
                 If there is a match, the associated block of code is executed
                 Compare ONE value against many fixed options
                 double – NOT allowed in traditional switch -->Switch works with discrete values, not floating point.
         */


        Console.Write("Enter a number in between 1 and 5 : ");
        int number = Convert.ToInt32(Console.ReadLine());
        
        //----------------If Else If Method----------------------
        if (number == 1)
        {
            Console.WriteLine("Your Selected sunject is TAMIL");
        }
        else if (number == 2) 
        { 
        Console.WriteLine("Your Selected sunject is English");
        }
        else if (number == 3)
        {
            Console.WriteLine("Your Selected sunject is MAths");
        }
        else if (number == 4)
        {
            Console.WriteLine("Your Selected sunject is science");
        }
        else if (number == 5)
        {
            Console.WriteLine("Your Selected sunject is Social");
        }
        else 
        {
            Console.WriteLine("You ENtered Invalid FOrmat ");
        }
        
        //----------------Switch Method----------------------
        switch (number)
        {
            case 1:
                Console.WriteLine("Your Selected sunject is TAMIL - Switch");
                break;
            case 2:
                Console.WriteLine("Your Selected sunject is English - switch");
                break;
            case 3:
                Console.WriteLine("Your Selected sunject is maths - switch");
                break;
            case 4:
                Console.WriteLine("Your Selected sunject is science - switch");
                break;
            case 5:
                Console.WriteLine("Your Selected sunject is socialscien - switch");
                break;
            default:
                Console.WriteLine("You ENterde invalid switch case number");
                break;
        }
        
        //----------------Switch Method----------------------
        Console.Write("Enter your name in lower case: ");
        string? memberName = Console.ReadLine();

        switch (memberName)
        {
            case "kaliraj":
                Console.WriteLine("You are the elder son");
                break;
            case "ramar":
                Console.WriteLine("You are the 2nd son");
                break;
            case "vijay":
                Console.WriteLine("You are the youngest son");
                break;
            case "thangam":
                Console.WriteLine("You are father");
                break;
            case "mala":
                Console.WriteLine("You are Mother");
                break;
            default:
                Console.WriteLine("Sorry! you are not a member of this family");
                break;
        }

        /* -----------Notable Issues --remember this points----------
           Rule 1----
           case 2:
           case 3:
             Console.WriteLine("B");          This is valid in c#  --> output B
             break; 

         int number = 5;

           Rule 2----
            switch (number)
            {                                        /switch compares values ONLY UNTIL IT FINDS A MATCH 
             case 5:                                  After a match, it DOES NOT compare again
             Console.WriteLine("Five");  // runs     It just EXECUTES code line by line until a break /
             case 6:                 
             Console.WriteLine("Six");   // runs (because no break stopped it)  
             case 7:                 
             Console.WriteLine("Seven"); // runs (because no break stopped it)        
               break;                 // stops switch                               
            }
                                                     So, the result will be Five
                                                                            Six , even though 6 is not equal to 5 
                                                                            Seven even though 6 is not equal to 7
        
        Rule 3-----
        switch (x)
                    {
                     case 2:                         // Multiple case labels share one block
                     case 3:                         // If x is 2 OR 3 OR 4 → do the SAME thing
                     case 4:
                           Console.WriteLine("Medium");
                            break;
                     }



        */



        Console.ReadKey();
}
}