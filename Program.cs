using Subklasser;

Console.WriteLine("Skriv höjden");
double h = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Skriv breden");
double b = Convert.ToDouble(Console.ReadLine());
Triangel t = new Triangel(h, b);