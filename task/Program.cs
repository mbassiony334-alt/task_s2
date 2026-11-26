using System.ComponentModel;

namespace task;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        object b1= new Books();

        Console.WriteLine(b1.GetType());
        Console.WriteLine(b1.GetHashCode());
        Console.WriteLine(b1.Equals(b1));
        Console.WriteLine(b1.ToString());

        //int pages = "464"; error because you declare varible data type numerical and his value string

        //Write code that divides 10 by 0 inside a try block, catches the exception, prints "Cannot divide by
        //zero", and then prints "Done" in a finally block.
        int x = 10;
        int y = 0;
        try
        {
            Console.WriteLine($"devide{x / y}");
        }
        catch (Exception ex) { 
        Console.WriteLine(ex.ToString());
            Console.WriteLine("Cannot divide by zero");


        }

        //without casting  double> int implicit
        int pageI = 300;
        double pageI2 = pageI;

        //must use casting int<double
        double pageD = 5.6666;
        int pageD2 = (int)pageD;

        Console.WriteLine(pageI2.ToString("F2"));
        Console.WriteLine(pageD2);

        string pagesText = "464";

        Console.WriteLine(int.Parse(pagesText));
        Console.WriteLine(Convert.ToInt32(pagesText));

        //Given string yearText = "2023";, convert it using int.Parse()
        string yearText = "2023";
        Console.WriteLine(int.Parse(yearText));
        int tesNum;
        string testString = "abcd";
        bool converter=int.TryParse(testString, out tesNum);
        string message = converter ? $"converterdone:{tesNum}" : "invalid number";
        Console.WriteLine(message);



        //Given int pages = 464;, convert it into a string using ToString() and print its type using GetType()
        //to prove it's now a string.

        int pages = 464;
        string z = Convert.ToString(pages);
        Console.WriteLine(z.GetType());

        //boxing when convert vlaue type to object
        int box = 10;
        object b2 = box;
        //unboxing object to value type
        object b3 = 50;
        int unbox = (int)b3;
    }
}
