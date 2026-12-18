Random n = new Random();
Console.WriteLine("Podaj liczbę pięter choinki");
if (!int.TryParse(Console.ReadLine(), out int a))
{
    Console.WriteLine("Nie podano liczby");
    return;
}
if (a < 3)
{
    Console.WriteLine("choinka jest za mała");
    return;
}
if (a > 15)
{
    Console.WriteLine("Choinka jest za duża i nie powstanie");
    return;
}
int p = a < 6 ? 2 : a < 10 ? 3 : 4;
int pien = p;
int w = 2 * p + 2;
Console.Clear();
for (int f = 0; f < 6; f++)
{
    Console.ForegroundColor = ConsoleColor.DarkYellow;
    Console.WriteLine(new string(' ', w) + (f % 2 == 0 ? "*" : "+"));
    Console.ForegroundColor = ConsoleColor.Green;
    for (int l = 1; l <= p; l++)
    {
        for (int j = 0; j < l + 2; j++)
        {
            int s = l + j;
            Console.Write(new string(' ', w - s) + "/");
            for (int k = 0; k < 2 * s - 1; k++)
            {
                if (j == l + 1)
                {
                    Console.Write('_');
                }
                else if (n.Next(7) == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;  
                    Console.Write("%#@o"[n.Next(4)]);
                    Console.ForegroundColor = ConsoleColor.Green;
                }
                else
                {
                    Console.Write(' ');
                }
            }
            Console.WriteLine("\\");
        }
    }
    Console.ForegroundColor = ConsoleColor.DarkYellow;
    for (int t = 0; t < pien; t++)
    {
        Console.WriteLine(new string(' ', w - 1) + "|_|");
    }
    Console.ForegroundColor= ConsoleColor.White;
    Environment.Exit(0); 
}
Console.ResetColor();
Console.ResetColor();
