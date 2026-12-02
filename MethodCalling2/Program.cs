namespace MethodCalling2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SayHello();
            SayGoodbye();

        }
        static void SayHello()
        {
            Console.WriteLine("Hello!");
        }
        static void SayGoodbye()
        {
            Console.WriteLine("Goodbye!");
        }
    }

}
