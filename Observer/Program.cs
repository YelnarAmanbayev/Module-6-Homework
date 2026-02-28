using System;

namespace Observer
{
    class Program
    {
        static void Main(string[] args)
        {
            CurrencyExchange exchange = new CurrencyExchange();
            ConsoleObserver consoleObserver = new ConsoleObserver("Консольный наблюдатель");
            BankObserver bankObserver = new BankObserver("Банк А", 1000);
            MobileAppObserver mobileAppObserver = new MobileAppObserver("Мобильное приложение", "device123");
            exchange.Attach(consoleObserver);
            exchange.Attach(bankObserver);
            exchange.Attach(mobileAppObserver);
            exchange.SetRate("USD", 450);
            Console.WriteLine();
            exchange.SetRate("EUR", 500);
            Console.WriteLine();
            exchange.Detach(bankObserver);
            exchange.SetRate("USD", 460);
        }
    }
}