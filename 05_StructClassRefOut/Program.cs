using _3D_object;

namespace _3D_object
{
    class Point
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }
    }
    struct Time
    {
        public int Hour { get; set; }
        public int Minute { get; set; }
        public int Second { get; set; }
    }
}
namespace _05_StructClassRefOut
{
    partial struct MyStruct
    {
        public int MyProperty { get; set; }
    }
    partial struct MyStruct
    {
        public int MyProperty1 { get; set; }
    }

    //struct Point
    //{
    //    public int X { get; set; }
    //    public int Y { get; set; }
    //}
    class MyClass
    {
        public static void MethodWithPArams(string name, int[] marks)
        {

        }
    }
    class Program
    {
        static void MethodWithPArams(string name, int count, params int[]marks)
        {
            Console.WriteLine($"Name : {name}");
            Console.WriteLine($"Count marks : {count}");
            Console.Write($"Marks : " );
            foreach (int mark in marks)
            {
                Console.Write(mark + " ");
            }
            Console.WriteLine();
        }

        static void Modify(ref int num,ref string str,ref Point p)
        {
            //num += 1;
            str += "!!!";
            p.X++;
            p.Y++;
        }
         static void GetCurrentTime(out int hour,out int minute,out int second)
        {
            hour = DateTime.Now.Hour;
            minute = DateTime.Now.Minute;
            second = DateTime.Now.Second;
  
        }
        static void Main(string[] args)
        {
            //Reference data types
            Point newPoint = new Point() { X = 25, Y = 45 };//new - create dynamic memory

            //Value data types
            Time time = new Time() 
            { Hour = 16, Minute = 53, Second = 59 };//new - invoke default constructor

            Point p;//null  --> nullptr

            int a;
            Time t;

            try
            {

            }
            catch (Exception)
            {

                throw  new Exception("Reason");
            }










            //--------------- OUT -------------
            int h , m , s;
            //Console.WriteLine($"{h}:{m}:{s}");
            GetCurrentTime(out h, out m,out s);
            Console.WriteLine($"{h}:{m}:{s}");

            //--------------------- Ref == &--------------
            int num = 10;
            string str = "Hello academy";
            Point point = new Point() { X = 10, Y = 11 };

            Console.WriteLine($"Number : {num}");
            Console.WriteLine($"Str : {str}");
            Console.WriteLine($"Point : {point.X}  {point.Y}");

            Modify(ref num,ref str, ref point);

            Console.WriteLine($"Number : {num}");
            Console.WriteLine($"Str : {str}");
            Console.WriteLine($"Point : {point.X}  {point.Y}");

            // ------------------ Params ---------------
            /*int[] marks = new int[] { 1, 2, 4, 5, 6, 1, 3, 2, 4 };
            MethodWithPArams("Oleg",9, marks);
            MethodWithPArams("Vova",9, [7, 8, 6, 7, 8, 6, 7, 6, 8]); 

            MethodWithPArams("Ira", 11, 5, 7, 8, 9, 12, 10, 4, 6);
            MethodWithPArams("Petruk", 1, 2, 3, 1, 2, 3, 1, 2);
            */









            //MyClass @class = new MyClass();
            //@class.MethodWithPArams();

            //MyClass.MethodWithPArams();

            //Point point = new Point();
            //point.X = 10;
            //point.Y = 12;


            // _3D_object.Point p = new _3D_object.Point();
            Point p = new Point();
            p.X = 4;
            p.Y = 5;
            p.Z = 6;
        }
    }
}

