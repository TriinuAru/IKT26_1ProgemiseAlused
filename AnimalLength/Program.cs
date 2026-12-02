using System.Reflection.Metadata;

namespace AnimalLength
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] animalName = { "jänes", "siplegasiil", "lendorav" };

            int longerName = animalName[0].Length;
            string longerNameString = animalName[0];

            for (int i = 0; i < animalName.Length; i++)
            {
                if (longerName < animalName[i].Length)
                {
                    longerName = animalName[i].Length;
                    longerNameString = animalName[i];
                }
                int animalLength = AnimalLength(animalName[i]);
                Console.WriteLine(animalName[i] + " = " + animalLength);
                Console.WriteLine();
            }
            Console.WriteLine("Kõige pikem nimi oli {0} ja mille nime pikkus oli {1}", longerNameString, longerName);
        }

        static int AnimalLength(string animalName)
        {
            return animalName.Length;
        }
    }
}
