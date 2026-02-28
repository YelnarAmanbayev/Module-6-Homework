using System;
using System.Collections.Generic;
using System.Text;

namespace StrategyPayment
{
    public interface IPaymentStrategy
    {
        void Pay(decimal amount);
    }




    public class CardPayment : IPaymentStrategy
    {
        private string cardNumber;

        public CardPayment(string cardNumber)
        {
            this.cardNumber = cardNumber;
        }

        public void Pay(decimal amount)
        {
            string last4 = cardNumber.Substring(cardNumber.Length - 4);
            Console.WriteLine($"Оплата {amount} с помощью карты ****{last4}");
        }
    }

    public class PayPalPayment : IPaymentStrategy
    {
        private string email;
        public PayPalPayment(string email)
        {
            this.email = email;
        }
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Оплата {amount} через PayPal {email}");
        }
    }

    public class CryptoPayment : IPaymentStrategy
    {
        private string walletAddress;
        public CryptoPayment(string walletAddress)
        {
            this.walletAddress = walletAddress;
        }
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Оплата {amount} криптовалютой на адрес {walletAddress}");
        }
    }




    class PaymentContext
    {
        private IPaymentStrategy paymentStrategy;
        public void SetPaymentStrategy(IPaymentStrategy strategy)
        {
            paymentStrategy = strategy;
        }
        public void Pay(decimal amount)
        {
            if (paymentStrategy == null)
            {
                Console.WriteLine("Пожалуйста, выберите способ оплаты.");
                return;
            }
            paymentStrategy.Pay(amount);
        }
    }
}


