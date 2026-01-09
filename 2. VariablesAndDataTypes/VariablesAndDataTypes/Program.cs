using System.Xml.Linq;

class program2 
{ 

public static void Main(string[] args)
    {
        int myNum = 5;
        double myDoubleNum = 5.99D;
        char myLetter = 'D';             //Sinle Quotes must
        bool myBool = true;
        string name2 = "Hello";          //Double Quotes must
        string name = "Kaliraj is the new learner";

        Console.WriteLine(name);
        Console.WriteLine(name2);
        Console.WriteLine(myBool);
        Console.WriteLine(myLetter);
        Console.WriteLine(myNum);
        Console.WriteLine(myDoubleNum);

        //-----Variable Declaration vs Initialization-----

        int myNum3;        // Declaration only  declare a variable without assigning the value, and assign the value later:
        myNum3 = 15;       // Initialization
        int DeCode = 122;  // Declaration + Initialization
        Console.WriteLine(myNum3);
        Console.WriteLine(DeCode);

        //-----Changing the Variable Values-----

        int myNum4 = 20;  // if you assign a new value to an existing variable, it will overwrite the previous value
        myNum4 = 30;      // myNum4 is now 30 - Overwrite happened
        Console.WriteLine(myNum4);


        //-----Consonants-----

        const int q = 111;  //  which means unchangeable and read-only - 'const' keyword
        const string e = "Consonants"; 
        Console.WriteLine(q);
        Console.WriteLine(e);


        const int z = 222;     //  A const field requires a value to be provided. cannot declare a constant variable without assigning the value
        //  z = 112;           // Error -  We cant overwrite the existing value becoz we used const keyword which means unchangeable and read-only
        Console.WriteLine(z);



        //-----Display Variables-----

        string you = "kaliraj ";
        string me = "Karthik";
        string youme = you + me;
        double CGPA = 7.1;
        int aa = 400;
        int bb = 71;
        int cc = aa + bb;
        Console.WriteLine(you + "Karthik " + "GCE");  // To combine both text and a variable, use the + characte
        Console.WriteLine("My CGPA is " + CGPA);
        Console.WriteLine(5 + CGPA);                  // For numeric values the + character works as a mathematical operator
        Console.WriteLine("5" + CGPA);                // Here string with variable
        Console.WriteLine("5 " + CGPA);
        Console.WriteLine(aa + bb);                   // You can also use the + character to add a variable to another variable:
        Console.WriteLine("aa" + bb);
        Console.WriteLine(cc);
        Console.WriteLine(youme);



        //-----Declare Many Variables-----
       
        int p = 1, s = 2, r = 3;
        Console.WriteLine(p+s+r);

        int g, h, i;
        g = h = i = 50;
        h = 40;
        Console.WriteLine(g + h + i);
        Console.WriteLine(h);



        //-----C# Identifiers-----
        int minutesPerHour = 60;   // should start with a lowercase letter 
        int _minutePerHour = 61;   // must begin with a letter or underscore
        int _minuteis1 = 62;       // can contain letters, digits 
                                   // Names are case -sensitive "minutePer" and "minuteper" are different variables


        int m = 60;               // OK, but not so easy to understand what m actually is





    }

}
    
    
  