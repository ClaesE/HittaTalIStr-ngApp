string s = "29535123p48723487597645723645";
//s = "2234532";
Console.WriteLine(s + '\n');

long Total = 0;

for (int i = 0; i < s.Length; i++)
{
    int l = 1;

    while (i + l < s.Length && s[i + l] != s[i]) l++;

    l++;
    if (i + l <= s.Length) //Console.WriteLine(s.Substring(i, l));
    {
        long value;
        if (long.TryParse(s.Substring(i, l), out value))
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(s.Substring(0, i));
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(s.Substring(i, l));
            Console.ForegroundColor = ConsoleColor.White;
            //Console.WriteLine(s.Substring(i + l, s.Length - i - l));
            Console.WriteLine(s.Substring(i + l));

            Total += value;
        }
    }
}

Console.ForegroundColor = ConsoleColor.Gray;
Console.WriteLine($"\n\nTotal = {Total}");
Console.ReadKey();
