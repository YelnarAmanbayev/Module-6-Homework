using System;
using System.Collections.Generic;
using System.Text;

namespace Observer
{
    public interface IObserver
    {
        void Update(string currency, decimal rate);
    }

    public class ConsoleObserver : IObserver
    {
        private string name;
        public ConsoleObserver(string name)
        {
            this.name = name;
        }
        public void Update(string currency, decimal rate)
        {
            Console.WriteLine($"{name} получил обновление: Курс {currency} - {rate}");
        }
    }

    public class BankObserver : IObserver
    {
        private string bankName;
        private decimal depositUsd;

        public BankObserver(string bankName, decimal depositUsd)
        {
            this.bankName = bankName;
            this.depositUsd = depositUsd;
        }

        public void Update(string currency, decimal rate)
        {
            if (currency.ToUpper() == "USD")
            {
                decimal total = depositUsd * rate;
                Console.WriteLine($"Банк {bankName}: вклад {depositUsd} USD = {total} KZT по курсу {rate}");
            }
        }
    }

    public class MobileAppObserver : IObserver
    {
        private string appName;
        private string deviceId;

        public MobileAppObserver(string appName, string deviceId)
        {
            this.appName = appName;
            this.deviceId = deviceId;
        }

        public void Update(string currency, decimal rate)
        {
            Console.WriteLine($"Push-уведомление [{deviceId}] через {appName}: {currency} = {rate}");
        }
    }
}
