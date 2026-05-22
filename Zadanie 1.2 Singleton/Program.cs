using System;

namespace BuforDrukarki
{
    class BuforWydruku
    {
        private static BuforWydruku instance = null;
        private Queue<string> kolejkaZadan;

        private BuforWydruku()
        {
            kolejkaZadan = new Queue<string>();
        }

        public static BuforWydruku GetInstance()
        {
            if (instance == null)
            {
                instance = new BuforWydruku();
            }
            return instance;
        }

        public void DodajZadanie(string dokument)
        {
            kolejkaZadan.Enqueue(dokument);
            Console.WriteLine("Dodano do bufora: " + dokument);
        }

        public void DrukujWszystko()
        {
            Console.WriteLine("\n--- Start drukowania ---");
            while (kolejkaZadan.Count > 0)
            {
                string dokument = kolejkaZadan.Dequeue();
                Console.WriteLine("Wydrukowano: " + dokument);
            }
            Console.WriteLine("--- Kolejka pusta ---\n");
        }
    }

    class Program
    {
        static void Main()
        {
            BuforWydruku komputer1 = BuforWydruku.GetInstance();
            komputer1.DodajZadanie("1");
            komputer1.DodajZadanie("2");

            BuforWydruku komputer2 = BuforWydruku.GetInstance();
            komputer2.DodajZadanie("3");

            if (komputer1 == komputer2)
            {
                Console.WriteLine("\nOba komputery uzywaja tego samego bufora drukarki.");
            }

            komputer2.DrukujWszystko();

            Console.ReadLine();
        }
    }
}