class shorthandIfElse
{
    public static void Main(string[] args)
    {
        //-----Short Hand If...Else (Ternary Operator)-----
        // Syntax -> variable = (condition) ? expressionTrue :  expressionFalse;
        
        int time = 20;
        string result = (time < 18) ? "Good day." : "Good evening.";
        Console.WriteLine(result);

        //-----Short-hand with Numbers-----
        Console.Write("Enter your age:");
        int age = Convert.ToInt32(Console.ReadLine());
        string message = (age >= 18) ? "You are eligible to vote" : "You are NOT eligible to vote";
        Console.WriteLine(message);

        //-----Short-hand with Strings-----
        string status = "Success";
        string resultings = (status == "Success") ? "Test Passed" : "Test Failed";
        Console.WriteLine(resultings);

        //-----Short-hand with Boolean Directly-----
        bool isLoggedIn = true;

        string msg = isLoggedIn ? "Welcome" : "Please login";
        Console.WriteLine(msg);


        /*
                -----------------Rules----------------------
        Rule 1: Condition must be boolean  
                age ? "Yes" : "No";         --> wrong
               (age >= 18) ? "Yes" : "No";  --> right

        Rule 2: Both sides must return SAME TYPE
                var result = (age >= 18) ? "Eligible" : 0;                  --> wrong
                string result = (age >= 18) ? "Eligible" : "Not Eligible";  --> right
                int value = (x > 0) ? 10 : 0;                               --> right    
        */

        Console.WriteLine("Enter your marks:");
        int marks = Convert.ToInt32(Console.ReadLine());

        int result3 = (marks >= 50) ? 1 : 0;

        Console.WriteLine("Result code is: " + result3);




        Console.ReadKey();
    }
}