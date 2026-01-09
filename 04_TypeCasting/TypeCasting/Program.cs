using System.ComponentModel;
using static System.Formats.Asn1.AsnWriter;

class TypeCasting
{
    public static void Main(String[] args)
    {
        //-----C# Type Casting-----

        /* Implicit Casting(automatically) -converting a smaller type to a larger type size
           char -> int -> long -> float -> double */

        char charVar = '2';      
        int intVar = charVar;         // The ASCII decimal code for the digit '2' is 50
        long longVar = intVar;
        float floatVar = longVar;
        double doubleVar = floatVar;
        
        Console.WriteLine(charVar); 
        Console.WriteLine(charVar.GetType());

        int myInt = 12;
        Double myDouble = myInt;      // Automatic casting: int to double

        Console.WriteLine(myInt);     // Outputs 12
        Console.WriteLine(myDouble);  // Outputs 12


        /* Explicit Casting (manually) - converting a larger type to a smaller size type
           double -> float -> long -> int -> char */

        float floatVar2 = (float) doubleVar;
        long longVar2 = (long) floatVar2;
        int intVar2 = (int) longVar2;
        char charVar2 = (char) intVar2;

        Console.WriteLine(intVar2);
        Console.WriteLine(intVar2.GetType());    // The Digit for the ASCII decimal code '50' is  2


        double myDouble2 = 5.658;
        int a = (int) myDouble2;       // Manual casting: double to int
        float b = (float) myDouble2;   // Manual casting: double to float

        Console.WriteLine(myDouble2);  // Outputs 5.658
        Console.WriteLine(a);          // Outputs 5
        Console.WriteLine(b);          // Outputs 5.658

        /*-----Type Conversion Methods-----
         It is also possible to convert data types explicitly by using built-in methods, 
         such as Convert.ToBoolean, Convert.ToDouble, Convert.ToString, Convert.ToInt32 (int) and Convert.ToInt64 (long): */


        int enterNumber = 12;
        long enterLong = 1245;
        Double enterDouble = 45;
        bool isGood = false;
        String name = "true";

        Console.WriteLine(Convert.ToDouble(enterNumber));  // double
        Console.WriteLine(Convert.ToInt32(enterDouble));   // int
        Console.WriteLine(Convert.ToInt64(enterNumber));   // long
        Console.WriteLine(Convert.ToDouble(enterLong));    // long
        Console.WriteLine(Convert.ToString(isGood));       // string
        Console.WriteLine(Convert.ToString(enterNumber));  // string
        Console.WriteLine(Convert.ToBoolean(name));        // bool
        Console.WriteLine("Converted int to double value is: " + Convert.ToDouble(enterNumber)); // double
        Console.WriteLine(Convert.ToDouble(enterNumber) / 2);

                                                             // Convert.ToFloat() does not exist in c#


        int x = 5;
        int y = 2;

        Console.WriteLine(x / y);           //Output 2 - If both numbers are int, C# performs integer division.
                                            //so it removes the decimal part, also DOESNOT round up(like 2.6 to 3) ,so 2.5 -> 2
        
        Console.WriteLine((double)x / y);  //Output 2.5 - If any one operand is double, the entire operation becomes double division
        Console.WriteLine((double)y / x);  // So, 5.0/2 will be 2.5 , Decimal is preserved

        /*  Integer ÷ Integer → Integer result
            Double ÷ Integer → Double result
            Integer ÷ Double → Double result  
        “At least one value must be double to get decimal output.” */



        //Case 1️: Storing the converted value - With using new variable
        int rollNumber = 12;
        double myRollNumber = rollNumber + 1;

        Console.WriteLine(rollNumber);
        Console.WriteLine(myRollNumber);           // here myRollNumber permanently stores the coverted value , You can reuse myDouble many times

        //Case 2️: Casting directly inside WriteLine - without using new variable
        int rollOrder = 12;
        Console.WriteLine((double)rollOrder + 1);  // here rollOrder is temporarily treated as double , No new variable is created, Coversion only happens on that line 
                                                   // Both print: 13, But internally, they are different in scope and reuse.



        //-----Data Types You CAN Directly Cast-----
        // Numeric → Numeric (Most common) 
        int c = 10;
        double d = (double)c;   // ✅

        double e = 9.7;
        int f = (int)e;         // ✅ (decimal lost)


        /* Allowed combinations:
               int ↔ double
               int ↔ long
             float ↔ double
              char ↔ int */

        // char ↔ int (ASCII / Unicode)
        char g = 'X';
        int h = (int)g;
        Console.WriteLine(h);  // ✅ 88    Characters have numeric codes

        int i = 88;
        char j = (char)i;
        Console.WriteLine(j);  // ✅ X


        //-----Data Types You CANNOT Directly Cast-----
        // 🚫 string → int / double / bool
        string k = "123";
        //int l = (int)k;                // ❌ Compile-time error
        int l = Convert.ToInt32(k);      // ✅
        Console.WriteLine(l);

        // 🚫 string → bool (directly)
        string m = "true";
        //bool n = (bool)m;              // ❌
        bool n = Convert.ToBoolean(m);   // ✅
        Console.WriteLine(n);

        //🚫 bool ↔ int (direct)
        bool isValid = true;
        //int o = (int)isValid;          // ❌
        Console.WriteLine(Convert.ToString(isValid));

        Console.ReadKey();





    }
}