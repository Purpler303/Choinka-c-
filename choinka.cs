using System.Reflection.Metadata;
using System.Runtime.InteropServices;
Random n = new Random();
int r = n.Next(1, 5);
Console.WriteLine("Podaj liczbę pięter choinki");
int b = 2;
int c = 1;
int d = 1 ;
string p = "";
if (r == 1)
{
   p = "%";
}
else if (r == 2)
{
   p = "#";
}
else if (r == 3)
{
   p = "@";
}
else
{
   p = " ";
}
try
{ 
  int  a = int.Parse(Console.ReadLine());
    if (a <16 && a>2)
    {
        do
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine();

            c = 1;
            do
            {
                Console.Write(" ");
                c = c + 1;
            }
            while (c <= a);
            Console.Write("\t    *");
            Console.ForegroundColor = ConsoleColor.Green;
            if (a < 6)//2 piętra pnia
            {
                c = 3;
                Console.WriteLine();
                do
                {
                    Console.Write(" ");
                    c = c + 1;
                }
                while (c <= a);
                Console.WriteLine("\t   / \\");
                if ( a > 2);
                {
                    
                    Console.WriteLine("\t  /___\\ ");
                    Console.Write($"\t /  ");
                    Console.Write(p);
                    Console.Write("  \\ ");
                    r = n.Next(1,5);if (r == 1){p = "%";}else if (r == 2){p = "#";}else if (r == 3){p = "@";}else{p = " ";}Console.Write(p);
                    if (a > 3)
                    {
                        Console.Write($"\n\t/_______\\");
                    }
                }
            }
            else if (a > 5 && a < 10)//3 poziomy pnia
            {

            }
            else if (a > 9 && a < 16)//4 poziomy pnia
            {

            }
            b = 0;
        }
        while (b > 1);
        Console.ForegroundColor = ConsoleColor.White;
    }
    else if (a < 3) {
        Console.WriteLine("choinka jest za mała");
    }
    else
    { 
        Console.WriteLine("Choinka jest za duża i nie powstanie");
    }
}
catch (Exception)
{
    Console.Clear();
    Console.WriteLine("Nie podano liczby");
}