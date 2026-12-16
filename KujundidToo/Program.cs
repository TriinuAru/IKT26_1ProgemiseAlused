namespace KujundidToo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Millist kujudit soovid? Sisesta number:");
            Console.WriteLine("1. Püramiid\n2. Ristkülik\n3. Ruut\n4. Trapets\n");
            int input = int.Parse(Console.ReadLine());
            if (input == 1)
            {
                Pyramiid();
            }
            else if (input == 2)
            {
                Ristkylik();
            }
            else if (input == 3)
            {
                Ruut();
            }
        }
        static void Pyramiid()
        {
            int i, k;
            int h = Convert.ToInt16(Console.ReadLine());

            for (i = 0; i <= h; i++)
            {
                for (k = 1; k <= h - i; k++)
                {
                    Console.Write(" ");
                }
                for (k = 1; k <= 2 * i - 1; k++)
                {
                    Console.Write("*");
                }
                Console.Write("\n");
            }
            int a = 2 * h - 1;
            int b, c;
            Console.WriteLine("P = a + b + c");

            Console.WriteLine("S = a*a + 2ah");
        }
        static void Ristkylik()
        {
            Console.WriteLine("Sisesta kõrgus:");
            int b = int.Parse(Console.ReadLine());
            Console.WriteLine("\nSisesta laius:");
            int a = int.Parse(Console.ReadLine());
            Console.WriteLine();

            for (int i = 0; i < b; i++)
            {
                for (int k = 0; k < a; k++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            int S = a * b;
            Console.WriteLine("\nS = " + a + " * " + b + " = " + S);
            int P = 2 * (a + b);
            Console.WriteLine("P = 2 * " + "(" + a + " + " + b + ") = " + P);
        }
        static void Ruut()
        {
            Console.WriteLine("Sisesta külje pikkus:");
            int a = int.Parse(Console.ReadLine());
            Console.WriteLine();

            for (int i = 0; i < a; i++)
            {
                for (int k = 0; k < a; k++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            int S = a * a;
            Console.WriteLine("\nS = " + a + " * " + a + " = " + S);
            int P = 4 * a;
            Console.WriteLine("P = 4  * " + a + " = " + P);
        }
    }
}
