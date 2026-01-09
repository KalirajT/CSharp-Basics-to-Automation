class DatatypesClass2
{
    public static void Main(String[] args)
    {
        string myNAmeIs = "Kaliraj";       // sequence of characters                - 2 bytes per character                
        char myInitialIs = 'T';            // Single character                      - 2 bytes
        int myAgeIs = 27;                  // Integer (whole number)                - 4 bytes
        long myMobileNum = 9988774455L;    // Long (Large whole number) end with L  - 8 bytes
        float myCgpaIs = 7.71111F;         // Floating point number     end with F  - 4 bytes
        double myNewCGpaIs = 7.711111D;    // Floating point number     end with D  - 8 bytes
        bool isAmGenius = true;            // Boolean                               - 1 byte
        
        Console.WriteLine("My name is " + myNAmeIs);
        Console.WriteLine("My Initial Is " + myInitialIs);
        Console.WriteLine("My Age is " + myAgeIs);
        Console.WriteLine("My Mob Num is " + myMobileNum);
        Console.WriteLine("My CGPA is " + myCgpaIs);
        Console.WriteLine("My New CGPA is " + myNewCGpaIs);
        Console.WriteLine(isAmGenius);

        Console.WriteLine(isAmGenius.GetType());  // System.Boolean
        Console.WriteLine(myNewCGpaIs.GetType()); // System.Double
        Console.WriteLine(myInitialIs.GetType()); // System.Char
        Console.WriteLine(myAgeIs.GetType());     // System.Int32

        Console.ReadKey();
    }

}