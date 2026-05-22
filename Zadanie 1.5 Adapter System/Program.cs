using System;

namespace AdapterLoggera
{
    class NowyLogger
    {
        public void ZapiszKomunikat(string wiadomosc, string poziom)
        {
            Console.WriteLine($"[{poziom}] {wiadomosc}");
        }
    }

    interface IStaryLogger
    {
        void WpiszLog(string tekst);
    }

    class LoggerAdapter : IStaryLogger
    {
        private NowyLogger _nowyLogger;

        public LoggerAdapter(NowyLogger nowyLogger)
        {
            _nowyLogger = nowyLogger;
        }

        public void WpiszLog(string tekst)
        {
            _nowyLogger.ZapiszKomunikat(tekst, "INFO");
        }
    }

    class Program
    {
        static void Main()
        {
            NowyLogger nowaBiblioteka = new NowyLogger();
            IStaryLogger logger = new LoggerAdapter(nowaBiblioteka);

            logger.WpiszLog("Start programu");
            logger.WpiszLog("Akcja uzytkownika");

            Console.ReadLine();
        }
    }
}