using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Threading.Channels;

class acesssString
{
    public static void Main(string[] args)
    {
        //-----Access Strings-----
        // access the characters in a string by referring to its index number inside square brackets [].
        string myString = "Karthik";
        Console.WriteLine(myString[0]); // Outputs "K" [0] is the first character. 
        Console.WriteLine(myString[1]); // Outputs "a" [1] is the second character

        //find the index position of a specific character in a string
        string name = "kaliraj";
        Console.WriteLine(name[0]);     // Outputs "k"
        Console.WriteLine(name.IndexOf("l")); //  Outputs "2"  else it would return -1 if not available

        string minestring = "HELLOWORLD";
        int a = minestring.IndexOf("W");
        Console.WriteLine(a);          //  Outputs "5"

        //-----Substring()Method-----Approach 1
        // Full name
        string name11 = "John Doe";

        // Location of the letter D
        int charPos = name11.IndexOf("D");           // IndexOf() tells where
                                                     // Substring() takes from there to end
        // Get last name
        string lastName = name11.Substring(charPos);
        string lastname11 = name11.Substring(charPos + 1);

        // Print the result
        Console.WriteLine(lastName);      //Doe      //Works even if name changes
        Console.WriteLine(lastname11);    //oe       //Works even if name changes

        //-----Substring()Method-----Approach 2

        // Full name
        string customer = "ADAM Smith";
        string lastname22 = customer.Substring(5);

        // Print the result                          // ❌ Only works if you know the index
        Console.WriteLine(lastname22);               // ❌ Breaks when input changes



        //-----Check if string contains text-----
        string msg = "Login successful";

        Console.WriteLine(msg.Contains("Login")); // true
        Console.WriteLine(msg.Contains("Error")); // false

        //-----Trim spaces (frequently used)-----
        string input = "  Admin  ";
        Console.WriteLine(input.Trim());          // Admin




        //--------What if a string contains more than one same character---------
                        /*   m y   k a l i r a j    k  a  r  t  h  i  k     k  T
                         *   0 1 2 3 4 5 6 7 8 9 10 11 12 13 14 15 16 17 18 19 20 */


        string username = "my kaliraj karthik kT";
        int first_k = username.IndexOf("a");         // Type 1 - IndexOf() always returns the first match
        Console.WriteLine(first_k);    // 4

        int Last_k = username.LastIndexOf("k");      // Type 2 - LastIndexOf() always returns the last occurance
        Console.WriteLine(Last_k);    // 19

        //     Use              IndexOf(value, startIndex) to find the next occurrence   // Type 3 - IndexOf(value, startIndex) → next match
        int second_k = username.IndexOf("k", first_k + 1);  // C# allows this because IndexOf() has a version that accepts (string, int)
        int third_k = username.IndexOf("k", second_k + 1);

        Console.WriteLine(second_k);   // 11
        Console.WriteLine(third_k);    // 17

        //Extract LAST name using last space
        int lastSpace = username.LastIndexOf(" ");
        string lastNameAfterSpace = username.Substring(lastSpace + 1);
        Console.WriteLine(lastNameAfterSpace);   // kT



        /*                           | Scenario |    Method |
                    | ------------------------- | ------------------------- |
                    | Find first match          | `IndexOf()`               | -> IndexOf() always returns an index,
                    | Find last match           | `LastIndexOf()`           |   Index = number → int
                    | Find second / third match | `IndexOf(value,startIndex)|
                    | Extract last word         | `LastIndexOf + Substring` |
                    | Split by delimiter        | `Split()`                 |
        */

    }
}