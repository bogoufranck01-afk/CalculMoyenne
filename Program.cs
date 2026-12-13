Console.WriteLine("Note 1 ?");
double note1 = double.Parse(Console.ReadLine()!);

Console.WriteLine("Note 2 ?");
double note2 = double.Parse(Console.ReadLine()!);

Console.WriteLine("Note 3 ?");
double note3 = double.Parse(Console.ReadLine()!);

Console.WriteLine("Note 4 ?");
double note4 = double.Parse(Console.ReadLine()!);

Console.WriteLine("Note 5 ?");
double note5 = double.Parse(Console.ReadLine()!);

double moyenne = (note1 + note2 + note3 + note4 + note5) / 5;
Console.WriteLine("Bravo, ta moyenne est : " + moyenne);