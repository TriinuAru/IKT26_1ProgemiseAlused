using System.Text;
using System.Text.RegularExpressions;

namespace FindWord
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sisesta otsitav sõna");
            Console.WriteLine("Kasuta formaati: s--a, kus - tähistab tundmatut tähte");

            string input = Console.ReadLine();
            //kui meetodil on parameeter, siis see eeldab välja kutsumisel ka parameetrit
            //milleks antud juhul on stringi input (int ei töötaks kuna meetodis on string)
            WordFinder(input);
        }
        private static void WordFinder(string choice)
        {
            //asendab sidekriipsud \w mustriga, \b lisab sõnapiiri kontrolli mustri algusesse.
            //Compile kompileerib mustrid kiirema otsingu jaiks ja Ignore ignoreerib suure ja võikeste tõhete vahe
            Regex regularExp = new Regex(@"\b" + choice.Replace("-", "\\w"),
                RegexOptions.Compiled | RegexOptions.IgnoreCase);

            try
            {
                using (StreamReader sr = new StreamReader("C:/Users/opilane/Desktop/lemmad.txt", Encoding.Default))
                {
                    int lineNr = 0;

                    while (sr.EndOfStream == false)
                    {
                        string line = sr.ReadLine();

                        if (line.Length == choice.Length)
                        {
                            MatchCollection matchCollection = regularExp.Matches(line);

                            if (matchCollection.Count > 0)
                            {
                                lineNr++;
                                Console.WriteLine(lineNr + " " + line);
                            }
                        }
                    }
                    sr.Close();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
