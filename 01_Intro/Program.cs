using System.Text;

namespace _01_Intro
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //Console console = new Console();
            //console.Write();

            Console.WriteLine("Hello");
            Console.Write("Hello\n");
            Console.Write("\tHello");
            Console.Write("\"Hello\"\n");
            Console.Write("\'Hello\'\n");
            Console.Write("\\Hello\\");

            ///object obj = new object();
            

            //cw + TAB
            Console.WriteLine("\nEnter number : ");
            //string str = Console.ReadLine();

            //int number = int.Parse(str);
            //float num = float.Parse(str);
            //Console.WriteLine(str);
            //Console.WriteLine(str + "!!!");
            //Console.WriteLine(str + 500);
            //Console.WriteLine("You entered : " + number + "!!!");
            //Console.WriteLine("You entered : " + number + 500);
            //Console.WriteLine("You entered : " + (number + 500));
            //Console.WriteLine($"You entered : {number + 500}");

            DateTime now = DateTime.Now;
            Console.WriteLine(now);
            Console.WriteLine(now.ToShortDateString());
            Console.WriteLine(now.ToLongDateString());
            Console.WriteLine(now.ToShortTimeString());
            Console.WriteLine(now.ToLongTimeString());
            Console.WriteLine(now.ToString("yyyy-MM-dd"));

            bool myBool = true;
            short myShort = 6;
            int myInt = 7;
            float myFloat = 3.14f;
            double b = 5.77d;
            decimal d = 2.5875554m;

            int g = (int)8.5;//explicit
            Console.WriteLine($"{myBool} {myShort} {myInt} {myFloat}");


            //Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Українські символи в консолі....");
            Console.WriteLine("Українські символи в консолі....");
            Console.ResetColor();
            Console.WriteLine("Українські символи в консолі....");
            Console.WriteLine("Українські символи в консолі....");

            int a = 5;//stac
            //Nullable<int>b = null;
            
            //int c = null;
            int ? digit = null;

            //int * ptr = nullptr;
            //Nullable<int> k = null;
            int? k = null;

            int A = 4;
            //Int32 B = 65;
            int B = 65;
            //----------------- 1 ------------
            string res = "";
            if (digit == null)
            {
                res = "Empty";
            }
            else
                res = "Full";
            //------------------- 2--------------
            res =  (digit == null) ? "Empty" : "Full";
            // ------------- 3 ------------- null conditional operator
            res = res??"Empty";




        }
    }
}
