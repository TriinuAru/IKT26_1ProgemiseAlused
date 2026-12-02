namespace ForLoopArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] hello = { "H", "e", "l", "l", "o", "!"};

            for (int i = 0; i < hello.Length; i++)
            {
                Console.WriteLine(hello[i]);
                Thread.Sleep(50);
            }
            Console.WriteLine("--");

            foreach (var item in hello)
            {
                Thread.Sleep(50);
                Console.WriteLine(item);
            }
        }
    }
}
