namespace MeetodiKutsumine
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Meetodi kutsumine\n--");
            Console.WriteLine("Sisesta number:\n1. ForLoop\n2. WhileLoop\n--");
            int input = int.Parse(Console.ReadLine());
            if (input == 1)
            {
                ForLoop();
            }
            else if (input == 2)
            {
                WhileLoop();
            }
            else
            {
                Console.WriteLine("ERROR");
            }
        }
        static void ForLoop()
        {
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Tere tulemast for loop");
            }
        }
        static void WhileLoop()
        {
            int i = 0;
            do
            {
                Console.WriteLine("Tere tulemast while loop");
                i++;
            } while (i < 3);
        }
    }
}
