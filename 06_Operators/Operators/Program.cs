using System.Diagnostics;

class Operators
{
    public static void Main(string[] args)
    {
        //-----C# Operators-----
        //-----Arithmetic Operators-----

        
        int sum1 = 60;
        int sum2 = 100 + sum1;
        int sum3 = sum1 + sum2;
        
        Console.WriteLine(sum1);
        Console.WriteLine(sum2);
        Console.WriteLine(sum3);
        Console.WriteLine(sum2 + sum1 - 1);      // Addition
        Console.WriteLine(sum3 - sum2);          // Subtraction
        Console.WriteLine(sum1 * sum2);          // Multiplication
        Console.WriteLine(sum2 / sum1);          // Division
        Console.WriteLine((Double)sum2 / sum1);  // Division
        Console.WriteLine(sum3 % sum2);          // Modulus (Returns the division remainder)

        int x = 9, y = 99;
        x++;                    // x = x + 1     // Increment (Increases the value of a variable by 1)
        Console.WriteLine(x);
        y--;                    // y = y - 1     // Decrement (Decreases the value of a variable by 1)
        Console.WriteLine(y);


        //-----Assignment Operators-----

        int p = 22, q = 33;    //  assignment operator (=)  to assign the value 22 to a variable called p
        int r = 44, s = 55, t = 630, u = 47;
        
        p += 5;                //  +=     p = p + 5  
        u += u + p;            //         u = u + (u+p)
        Console.WriteLine(p);            
        Console.WriteLine(u);

        q -= 5;                //  -=    q = q - 5
        Console.WriteLine(q);   

        r /= 5;                //  /=    r = r / 5
        Console.WriteLine(r);  

        s *= 4;                //  *=    s = s * 4
        Console.WriteLine(s);  

        t %= 12;               //  %=    t = t % 12
        Console.WriteLine(t);


        // &= (Bitwise AND Assignment)
        /* 1 & 1 → 1                     23 = 010111     {16 4 2 1 } {32 2}
           1 & 0 → 0                     34 = 100010 &  - now apply bitwise AND rule
           0 & 1 → 0                     -----------
           0 & 0 → 0                          000010  
                                         now convert the binary result 000010 back to decimal  */ 
        int v = 23;
            v &= 34;              //   &=    v = v & 34      
        Console.WriteLine(v);

        //  |= (Bitwise OR Assignment)
        /* 1 | 1 → 1                     41 = 101001     {32 8 1}   {8 4}
           1 | 0 → 1                     12 =   1100 |  - now apply bitwise OR rule
           0 | 1 → 1                     -----------
           0 | 0 → 0                          101101  
                                         now convert the binary result 101101 back to decimal  */
        int w = 41;
            w |= 12;              //   |=    w = w | 12 
        Console.WriteLine(w);

        // ^= (Bitwise XOR Assignment)
        /* 1 ^ 1 → 0                     44 = 101100      {32 8 4} {8 4 1}
           1 ^ 0 → 1                     13 =   1101 ^  - now apply bitwise XOR rule
           0 ^ 1 → 1                     -----------
           0 ^ 0 → 0                          101100  
                                         now convert the binary result 101100 back to decimal  */
        int k = 44;
            k ^= 13;             //   |=    k = k ^ 13 
        Console.WriteLine(k);

        // >>=(Right Shift Assignment) and <<=(Left Shift Assignment)

        int m = 5;                  // Right shift means divide by 2 (Reduce aagum)
        m >>= 2;                    // m >> 2 = Divide 2 times mean, 5 ÷ 2 = 2 and again 2 ÷ 2 = 1
        Console.WriteLine(m);

        int n = 5;                  // Left shift means Multiply by 2 (Grow aagum)
        n <<= 2;                    // m << 2 = Multiply 2 times mean, 5 x 2 = 10 and again 10 x 2 = 20
        Console.WriteLine(n);


        //-----Comparison Operators-----

        int o = 3;
        int j = 5;                    // Return type of comparison operators are Boolean (True or false)
        int a = 3;

        Console.WriteLine(j > o);     // returns True because 5 is greater than 3
        Console.WriteLine(j < o);     // returns False because 5 is not less than 3
        Console.WriteLine(o >= a);    // Greater than or equal to
        Console.WriteLine(o <= j);    // Less than or equal to
        Console.WriteLine(o == a);    // Equal to
        Console.WriteLine(j == a);    // Equal to
        Console.WriteLine(j != o);    // Not equal  (We cant use != ,operants of string + int same line)


        //-----Logical Operators-----

        int g = 5;                             // Return type of Logical Operators are Boolean (True or false)
        // Logical and
        Console.WriteLine(g > 3 && g < 10);    // returns True because 5 is greater than 3 AND 5 is less than 10
        Console.WriteLine(1 == 1 && 2 != 1);
        
        // Logical or
        Console.WriteLine(g < 3 || g < 10);    // returns True because one of the conditions are True
        Console.WriteLine(true || true);       // true
        Console.WriteLine(true || false);      // true
        Console.WriteLine(false || true);      // true
        Console.WriteLine(false || false);     // false

        // Logical Not   
        Console.WriteLine(!(g < 3 && g < 10)); // returns True because ! (not) is used to reverse the result
        Console.WriteLine(!(g < 3 || g < 10)); // returns False because ! (not) is used to reverse the result
        Console.WriteLine(!(g != 5));
        Console.WriteLine(!(g != 7));
        Console.WriteLine(!true);      // false
        Console.WriteLine(!false);     // true

        Console.ReadKey();

    }

}
