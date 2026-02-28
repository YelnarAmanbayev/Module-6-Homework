using System;

namespace StrategyPayment
{
    class Program
    {
        static void Main(string[] args)
        {
            PaymentContext context = new PaymentContext();

            while (true)
            {
                Console.Write("Введите сумму: ");
                decimal amount = decimal.Parse(Console.ReadLine());

                Console.WriteLine("Выберите способ оплаты: \n1: Банковская карта \n2: PayPal \n3: Криптовалюта");
                Console.Write("Ваш выбор: \n");
                string choice = Console.ReadLine();

                IPaymentStrategy strategy = null;

                switch (choice)
                {
                    case "1":
                        Console.Write("Введите номер карты: ");
                        string card = Console.ReadLine();
                        strategy = new CardPayment(card);
                        break;

                    case "2":
                        Console.Write("Введите email PayPal: ");
                        string email = Console.ReadLine();
                        strategy = new PayPalPayment(email);
                        break;

                    case "3":
                        Console.Write("Введите адрес кошелька: ");
                        string wallet = Console.ReadLine();
                        strategy = new CryptoPayment(wallet);
                        break;

                    default:
                        Console.WriteLine("Неверный выбор.");
                        return;
                }

                context.SetPaymentStrategy(strategy);
                context.Pay(amount);

                Console.Write("Хотите изменить способ оплаты и оплатить снова? (да/нет): ");
                string again = Console.ReadLine().Trim().ToLower();
                if (again != "да") break;

                Console.WriteLine();
            }
        }
    }
}