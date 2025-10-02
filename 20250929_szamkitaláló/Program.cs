namespace _20250929_szamkitaláló
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            int patrik = random.Next(1, 101);
            //Console.WriteLine(patrik);

            
            int tipp = -1;
            int tippekPatrik = 0;
            while (patrik != tipp)
            {
                Console.Write("Tipp: ");
                tipp = int.Parse(Console.ReadLine());
                tippekPatrik++;
                if (tipp < patrik)
                {
                    Console.WriteLine("Nagyobb a szám, mint a tipp");
                }
                else if (tipp > patrik)
                {
                    Console.WriteLine("Kisebb a szám, mint a tipp");
                }
            }
            Console.WriteLine($"Talált! Tippek száma: {tippekPatrik}");
        }
    }
}
