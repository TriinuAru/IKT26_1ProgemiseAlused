namespace ForCircle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double radius;
            double thickness = 0.4;
            string symbol = "*";

            do
            {
                Console.WriteLine("Enter radius: ");
                if (!double.TryParse(Console.ReadLine(), out radius) || radius <= 0)
                {
                    Console.WriteLine("Radius must be a positive number");
                }
            } while (radius <= 0);

            Console.WriteLine();
            double rIn = radius - thickness, r0ut = radius + thickness;

            for (double y = radius; y >= -radius; --y)
            {
                for (double x = -radius; x < r0ut; x += 0.5)
                {
                    double value = x * x + y * y;
                    if (value >= rIn * rIn && value <= r0ut * r0ut)
                    {
                        Console.Write(symbol);
                    }
                    else
                    {
                        Console.Write(" ");
                    }
                }
                Console.WriteLine();
            }
            double C = 2 * Math.PI * radius;
            double S = Math.PI * radius * radius;
            Console.WriteLine("Ringjoone pikkus: 2 * PI * {0} = {1}", radius, C);
            Console.WriteLine("Ringi pindala: PI * {0} * {0} = {1}", radius, S);
        }
    }
}
