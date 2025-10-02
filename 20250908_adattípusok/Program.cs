namespace _20250908_adattípusok
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Egész típusok
            int a; //deklaráció
            uint aOldal; //unsigned int camelCase: többSzavasVáltozó
            // aOldal = -1;
            byte életkor;
            ulong fizetés = 14757837271; // definíció

            char c = 'a'; // karakter '-ok között 1 db karakter
            Console.WriteLine(c+1);
            Console.WriteLine(c);

            //  ASCII kódhoz - karakterhez rendelt kód
            // UTF8 (2byte)


            // Valós típusok
            double testömeg = 43.5;
            float táv = 123.53747474f; // az f betűvel lesz float
            Console.WriteLine(táv);
            double testtömeg = 43.5754;
            Console.WriteLine(testtömeg);
        }
    }
}
