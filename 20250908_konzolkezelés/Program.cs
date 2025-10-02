namespace _20250908_konzolkezelés
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Konzol osztály
            Console.WriteLine("patrik nincs enter");
            Console.WriteLine("patrik enterrel");
            Console.WriteLine("pa\trik közepén enter");

            //Bekérés
            Console.WriteLine("patrik: ");
            Console.ReadLine(); // egy sort olvas be (enter), nincs paramétere, visszaadott típus: string

            ConsoleKeyInfo beolvasottKaraket = Console.ReadKey();
            char karakter = beolvasottKaraket.KeyChar;

            char másik = Console.ReadKey().KeyChar;

            //Változó kiírása
            Console.WriteLine("A szöveg változó tartalma: {0}", szöveg);
            int a = 0;
            int b = 1;
            Console.WriteLine("{0} + {1} = {2}", a, b, a+b);

            //Változó kiírás .2
            Console.WriteLine(($"{a} + {b}");
        }
    }
}
