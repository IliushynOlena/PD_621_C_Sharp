

using System.Globalization;
using System.Text;
/*
string name;// references --> null;
name = "Olena";

name = "Ira";
string lname = "Oliunuk";

string fullaname = name + " " + lname;//concantenation
Console.WriteLine($"Fullname : {fullaname}");

char[] letters = { 'H', 'e', 'l', 'l', 'o', '!' };
//string greeting = new string(letters);
string greeting = new string(letters,1,3);
Console.WriteLine($"Greeting : {greeting}");

string[] words = { "Hello ", " my ", " dear ", " friend ", "!" };
for (int i = 0; i < words.Length; i++)
{
    Console.Write(words[i] + " ");
}
Console.WriteLine("\n---------------------");
foreach (var w in words)
{
    Console.Write(w + " ");
}
Console.WriteLine("\n--------------------");
string message = string.Join(" - ", words);
Console.WriteLine($"Message : {message}");



string [] splitedWords = message.Split(" - ");
foreach (string item in splitedWords)
{
    Console.WriteLine(item);
}

string line = "Lorem Ipsum is simply dummy text of the printing " +
    "and typesetting industry. " +
    "Lorem Ipsum has been the industry's standard " +
    "dummy text ever since 1966, when designers at " +
    "Letraset and James Mosley, the librarian at St Bride " +
    "Printing Library in London, took a 1914 Cicero translation " +
    "and scrambled it to make dummy text for Letraset's Body Type sheets.";

string [] split_line = line.Split(new char[] { ' ', '\n', '.', ',', '!', '?' 
}, StringSplitOptions.RemoveEmptyEntries);
Console.WriteLine($"Size arr : {split_line.Length}");
//foreach (string w in split_line)
//{
//    Console.WriteLine($"|{w}|");
//}

DateTime dateNow = DateTime.Now;
Console.WriteLine(dateNow);
Console.WriteLine(dateNow.ToShortDateString());
Console.WriteLine(dateNow.ToShortTimeString());
Console.WriteLine(dateNow.ToLongDateString());
Console.WriteLine(dateNow.ToLongTimeString());
Console.WriteLine(dateNow.ToString("HH:mm:ss"));
Console.WriteLine(dateNow.ToString("dd-MM-yyyy"));

DateTime vacation = new DateTime(2026, 12, 18);

TimeSpan difference = vacation - dateNow;
Console.WriteLine(difference);
Console.WriteLine($"Milliseconds : {difference.Milliseconds}");
Console.WriteLine($"Seconds : {difference.Seconds}");
Console.WriteLine($"Minutes : {difference.Minutes}");
Console.WriteLine($"Hours : {difference.Hours}");
Console.WriteLine($"Days : {difference.Days}");


Console.WriteLine($"TotalMilliseconds : {difference.TotalMilliseconds}");
Console.WriteLine($"TotalSeconds : {difference.TotalSeconds}");
Console.WriteLine($"TotalMinutes : {difference.TotalMinutes}");
Console.WriteLine($"TotalHours : {difference.TotalHours}");
Console.WriteLine($"TotalDays : {difference.TotalDays}");

dateNow = dateNow.AddDays(17);
dateNow = dateNow.AddHours(7);
dateNow = dateNow.AddMinutes(54);
dateNow = dateNow.AddSeconds(25);
Console.WriteLine(dateNow);

decimal money = 35.082132465456m;

Console.OutputEncoding = System.Text.Encoding.Unicode; 
//CultureInfo culture = new CultureInfo("de-DE");
//CultureInfo culture = new CultureInfo("en-US");
//CultureInfo culture = new CultureInfo("zh-HK");
CultureInfo culture = new CultureInfo("zh-CN");
Console.WriteLine(money);
Console.WriteLine($"{money:f2}");
Console.WriteLine($"{money:f4}");
Console.WriteLine($"{money:c2}");
Console.WriteLine(Math.Round(money,2));

Console.WriteLine($"Price of product : {money.ToString("C2",culture)}");

//-------------- Methods --------------------

string nullStr = null;

if (nullStr != null)
    nullStr.ToLower();

//null-conditional operator
nullStr?.ToLower();

string emptyStr = "";

if(string.IsNullOrEmpty(emptyStr) && string.IsNullOrEmpty(nullStr))
    Console.WriteLine("Is null or empty!");

string str = "             ";
if( string.IsNullOrWhiteSpace(str))
    Console.WriteLine("Is null or whitespaces");

string str1 = "This is text";
string str2 = "This is test";

if( string.Compare(str1, str2)== 0)
    Console.WriteLine("Str is same");
else
    Console.WriteLine("In not same");

string str3 = "This is tes_ting ";
if( str3.Contains("test"))
    Console.WriteLine("Is test in line");
else
    Console.WriteLine("No test in line");

string str4 = "Every morning I am brush my teeth";
string substring = str4.Substring(6, 7);
Console.WriteLine(substring);

//C / c
//Задаємо грошові одиниці , вказуючи кількість цифр після коми C2 C3 c1
//
//D / d
//Цілочисельний формат, де ми вказуємо максимальну кількість цифр (5)
//  15
//  125
//  3215

//  00015
//  00155
//  01478
//  00587
//
//E / e
//Кількість цифр після коми
//
//F / f
//Кількість цифр після коми
//
//G / g
//Вибирає більш короткий варіант : F або E
//
//
//P / p
//Задает відображення знаку відсотків поряд з числом
//

int number = 23;
string result = String.Format("Number : {0:d5}", number);
Console.WriteLine(result);
Console.WriteLine($"Number : {number:d5}");

double number2 = 25.44;
Console.WriteLine($"Number 2 : {number2}");
Console.WriteLine($"Number 2 : {number2:f3}");

long phone = 380964587123;
string p1 = String.Format("{0:+# (###) ###-##-##}", phone);
Console.WriteLine(p1);
*/
Console.WriteLine($"Name : {"Ivan",-20}, Age : {23,15}");
Console.WriteLine($"Name : {"Veronika",-20}, Age : {18,15}");

string s1 = "hello";
string s2 = "world";
string s3 = s1 + " " + s2;
string s4 = String.Concat(s3, "!!!");
Console.WriteLine(s4);


string line1 = "Hello world";
Console.WriteLine(line1.IndexOf('o'));
Console.WriteLine(line1.IndexOf("wor"));
Console.WriteLine(line1.IndexOf("F"));


string str6 = "  ?   Me tendo to be honest!!!      ";
str6 = str6.Trim(new char[] { '?', ' ', '!' });
Console.WriteLine($"Line afted trimming : /{str6}/");

//str6 = str6.TrimStart(new char[] { '?', ' ', '!' });
//Console.WriteLine($"Line afted trimming : /{str6}/");

//str6 = str6.TrimEnd(new char[] { '?', ' ', '!' });
//Console.WriteLine($"Line afted trimming : /{str6}/");







