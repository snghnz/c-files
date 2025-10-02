namespace _20250929_Kinevetavegen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //két játékos dob kockával, annyit megy előre amennyit dobott
            //a cél 50-nél van, csak pontos dobással lehet célba érni
            //csak 6-os dobással lehet elindulni

            const int cél = 50;

            Random random = new Random();
            int játékos1 = 0;
            int játékos2 = 0;

            while (játékos1 != cél && játékos2 != cél){
                for (int i = 1; i < 3; i++){
                    int dobás = random.Next(1, 7);
                    Console.WriteLine($"Játékos1 dobása: {dobás}");

                    switch (i)
                    {
                        case 1:
                        
                            if (játékos1 + dobás <= 50)
                            {
                                játékos1 += dobás;
                            }
                            else
                            {
                                Console.WriteLine("Túl nagy dobás.");
                            }
                            Console.WriteLine($"Játékos {i} pozíciója: {játékos1}");
                            break;
                        case 2:
                            if (játékos2 + dobás <= 50)
                            {
                                játékos2 += dobás;
                            }
                            else
                            {
                                Console.WriteLine("Túl nagy dobás.");
                            }
                            Console.WriteLine($"Játékos {i} pozíciója: {játékos2}");
                            break;
                    }
                
                   
                        
                    
                }
            }
        }
    }
}
