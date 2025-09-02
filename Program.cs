using System.Globalization;
using Subklasser;
using p;

Shape S = new Shape(0, 0);

Console.WriteLine("Skriv höjden");
double height = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Skriv breden");
double width = Convert.ToDouble(Console.ReadLine());

S = new Triangel(width, height);

Console.WriteLine(value: "omkrets: " + S.Omkrets());