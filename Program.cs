int geheimzahl = Random.Shared.Next(1, 101);
Console.WriteLine("rate eine zahl.");
int versuche = 0;
while(true)
{
int tipp = int.Parse(Console.ReadLine());
versuche++;
if (tipp == geheimzahl)
{
    Console.WriteLine("richtig");
    break;
}
else
{
    if (tipp < geheimzahl)
    {
        Console.WriteLine("zu niedrig!");
    }
    if (tipp > geheimzahl)
    {
        Console.WriteLine("zu hoch!");
    }
}
if (versuche == 2)
    {
        Console.WriteLine("zu viele versuche!");
        Console.WriteLine(geheimzahl);
        break;
    }
}
