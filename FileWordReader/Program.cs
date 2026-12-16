namespace FileWordReader
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Luuletus");
            FileWordReader();
        }
        static void FileWordReader()
        {
            string line;

            try
            {
                using (StreamReader sr = new StreamReader("C:/Users/opilane/Desktop/luuletus.txt"))
                {
                    int nr = 1;
                    while (sr.EndOfStream == false)
                    {
                        line = sr.ReadLine();
                        Console.WriteLine(nr + " " + line + " " + line.Length);
                        nr++;
                    }
                    sr.Close(); //faili lugemise lõpetaja
                }
            }
            catch (Exception e)
            {
                throw;
            }
        }
    }
}
