using System.Runtime.Intrinsics.Arm;
using System.Text;

string str = "Hello";
Console.WriteLine($"Size : {str.Length}");

str += "bla ";
Console.WriteLine($"Size : {str.Length}");
str += "bla ";
Console.WriteLine($"Size : {str.Length}");
str += "bla ";
Console.WriteLine($"Size : {str.Length}");
str += "bla ";
str += "bla ";
str += "bla ";
str += "bla";
str += "bla";
str += "bla";
str += "bla";
Console.WriteLine(str);


StringBuilder builder = new StringBuilder();
Console.WriteLine($"Size : {builder.Length}" );
Console.WriteLine($"Capacity : {builder.Capacity}" );

builder.Append("Hello");
builder.Append("Hello");
builder.Append("Hello");
builder.Append("Hello");
builder.AppendLine("Hello");
Console.WriteLine(builder);
Console.WriteLine($"Size : {builder.Length}");
Console.WriteLine($"Capacity : {builder.Capacity}");

builder.Append("Hello");
builder.Append("Hello");
builder.Append("Hello");
builder.Append("Hello");
builder.AppendLine("Hello");
Console.WriteLine(builder);
Console.WriteLine($"Size : {builder.Length}");
Console.WriteLine($"Capacity : {builder.Capacity}");


string s1 = "he winter llo";
s1 = "hella";

foreach (char letter in s1)
{
    Char.IsLower(letter);
}
