namespace MethodCallWithParameters
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Intro("Mari", 18);

            //kui kasutad andmetüübi meetodit, tuleb class uuesti välja kutsuda e initsialiseerida
            Program pro = new();
            Console.WriteLine(pro.NameAge("Rögabert", 67));

            //---
            Console.WriteLine("Sisesta esimene number");
            int nr1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Sisesta teine number");
            int nr2 = int.Parse(Console.ReadLine());

            int sum = pro.Adding(nr1, nr2);
            Console.WriteLine("Kahe numbri liitmisel said: " + sum);
        }
        static void Intro(string name, int age)
        {
            Console.WriteLine($"Minu nimi on {name} ja vanus on {age}");
        }
        public string NameAge(string name, int age)
        {
            return $"Minu nimi on {name} ja vanus on {age}";
            //kuna meetod on string, ei saa tagada näiteks int andmetüüpe (return age <-- viga)
        }
        public int Adding(int nr1, int nr2)
        {
            return nr1 + nr2;
        }
    }
}
