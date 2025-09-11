using System.Globalization;
using Subklasser;


Triangel T = new Triangel(0, 0);
Rectangel R = new Rectangel(0, 0);

Console.WriteLine("Skriv höjden");
double height = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Skriv breden");
double width = Convert.ToDouble(Console.ReadLine());

T = new Triangel(width, height);
R = new Rectangel(width, height);

Console.WriteLine(value: "Area: " + T.Area());
Console.WriteLine(value: "Omkrets: " + T.Omkrets());
Console.WriteLine(value: "Area: " + R.Area());
Console.WriteLine(value: "Omkrets: " + R.Omkrets());