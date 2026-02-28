using System;
using System.Collections.Generic;
using System.Text;

namespace Observer
{
    public interface ISubject
    {
        void Attach(IObserver observer);
        void Detach(IObserver observer);
        void Notify(string currency, decimal rate);
    }

    public class CurrencyExchange : ISubject
    {
        private List<IObserver> observers = new List<IObserver>();
        public void Attach(IObserver observer)
        {
            observers.Add(observer);
        }
        public void Detach(IObserver observer)
        {
            observers.Remove(observer);
        }
        public void Notify(string currency, decimal rate)
        {
            foreach (var observer in observers)
            {
                observer.Update(currency, rate);
            }
        }

        public void SetRate(string currency, decimal rate)
        {
            Console.WriteLine($"Курс {currency} обновлен: {rate}");
            Notify(currency, rate);
        }
    }

}