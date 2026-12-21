int geheimzahl = Random.Shared.Next(1, 101);
Console.WriteLine("Willkommen zum Zahlenraten-Spiel!");
while(true)
{
int tipp = int.Parse(Console.ReadLine());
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
}