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
            else if (input == 4)
            {
                Trapets();
            }
            else
            {
                Console.WriteLine("ERROR");
            }
        }
        static void Pyramiid()
        {
            Console.WriteLine("Sisesta kõrgus:");
            float h = float.Parse(Console.ReadLine());

            for (int i = 0; i <= h; i++)
            {
                for (int k = 1; k <= h - i; k++)
                {
                    Console.Write(" ");
                }
                for (int j = 1; j <= 2 * i - 1; j++)
                {
                    Console.Write("*");
                }
                Console.Write("\n");
            }
            float a = 2 * h - 1;

            float P = a + h + h;
            Console.WriteLine("\nP = " + a + " + " + h + " + " + h + " = " + P);
            float S = a * a + 2 * a * h;
            Console.WriteLine("S = " + a + " * " + a + " + " + "2 * " + a + " * " + h + " = " + S);
        }
        static void Ristkylik()
        {
            Console.WriteLine("Sisesta kõrgus:");
            float b = float.Parse(Console.ReadLine());
            Console.WriteLine("\nSisesta laius:");
            float a = float.Parse(Console.ReadLine());
            Console.WriteLine();

            for (int i = 0; i < b; i++)
            {
                for (int k = 0; k < a; k++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            float S = a * b;
            Console.WriteLine("\nS = " + a + " * " + b + " = " + S);
            float P = 2 * (a + b);
            Console.WriteLine("P = 2 * " + "(" + a + " + " + b + ") = " + P);
        }
        static void Ruut()
        {
            Console.WriteLine("Sisesta külje pikkus:");
            float a = float.Parse(Console.ReadLine());
            Console.WriteLine();

            for (int i = 0; i < a; i++)
            {
                for (int k = 0; k < a; k++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            float S = a * a;
            Console.WriteLine("\nS = " + a + " * " + a + " = " + S);
            float P = 4 * a;
            Console.WriteLine("P = 4  * " + a + " = " + P);
        }
        static void Trapets()
        {
            Console.WriteLine("Sisesta alus a:");
            float a = float.Parse(Console.ReadLine());
            Console.WriteLine("\nSisesta alus b:");
            float b = float.Parse(Console.ReadLine());
            Console.WriteLine("\nSisesta külg c:");
            float c = float.Parse(Console.ReadLine());
            Console.WriteLine("\nSisesta külg d:");
            float d = float.Parse(Console.ReadLine());
            Console.WriteLine("\nSisesta kõrgus:");
            float h = float.Parse(Console.ReadLine());

            float S = (a + b) * h / 2;
            Console.WriteLine("\nS = (" + a + " + " + b +") * " + h + " / " + " 2 " + " = " + S);
            float P = a + b + c + d;
            Console.WriteLine("P = " + a +" + " + b + " + " + c + " + " + d + " = " + P);
        }
    }
}
