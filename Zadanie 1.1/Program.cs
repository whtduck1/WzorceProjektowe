using System;

namespace ProjektLogowanie
{
    class Logger
    {
        private static Logger instance = null;
        private List<string> logi;

        private Logger()
        {
            logi = new List<string>();
        }

        public static Logger GetInstance()
        {
            if (instance == null)
            {
                instance = new Logger();
            }
            return instance;
        }

        public void DodajLog(string tekst)
        {
            logi.Add(tekst);
            Console.WriteLine("Log: " + tekst);
        }

        public void PokazLogi()
        {
            Console.WriteLine("\n--- LOGI ---");
            foreach (string l in logi)
            {
                Console.WriteLine(l);
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Logger log1 = Logger.GetInstance();
            log1.DodajLog("Start");
            log1.DodajLog("Akcja 1");

            Logger log2 = Logger.GetInstance();
            log2.DodajLog("Akcja 2");

            if (log1 == log2)
            {
                Console.WriteLine("\nSingleton dziala");
            }

            log2.PokazLogi();
            Console.ReadLine();
        }
    }
}