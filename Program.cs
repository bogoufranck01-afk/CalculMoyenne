Console.WriteLine("Note 1 ?");
double note1 = double.Parse(Console.ReadLine()!);

Console.WriteLine("Note 2 ?");
double note2 = double.Parse(Console.ReadLine()!);

Console.WriteLine("Note 3 ?");
double note3 = double.Parse(Console.ReadLine()!);

double moyenne = (note1 + note2 + note3) / 3;

Console.WriteLine("Bravo, ta moyenne est : " + moyenne);
