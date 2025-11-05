// tamrin 7 parham.karimi
while (true)
{
    Console.WriteLine("Ye adad asli bedeh:");
    int main = int.Parse(Console.ReadLine());

    Console.WriteLine("Se ta adad dige bedeh:");
    int a = int.Parse(Console.ReadLine());
    int b = int.Parse(Console.ReadLine());
    int c = int.Parse(Console.ReadLine());

    int da = Math.Abs(main - a);
    int db = Math.Abs(main - b);
    int dc = Math.Abs(main - c);

    int min = da;
    int close = a;

    if (db < min) { min = db; close = b; }
    if (dc < min) { min = dc; close = c; }

    Console.WriteLine("Be " + main + " naziktar in bood: " + close);
}