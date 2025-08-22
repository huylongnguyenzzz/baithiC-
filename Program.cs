using System;
using System.Collections.Generic;

namespace PracticeExam
{
    // PHẦN 1: Bank Account
    public interface IAccount
    {
        decimal GetBalance();
        void Transfer(decimal amount);
        void ShowBalance();
    }

    public abstract class Account : IAccount
    {
        protected decimal balance;

        public abstract decimal GetBalance();

        public virtual void Transfer(decimal amount)
        {
            if (amount > balance)
            {
                Console.WriteLine("Not enough balance.");
                return;
            }

            balance -= amount;
            Console.WriteLine($"Your transferred {amount:N0} đ, Your balancer : {balance:N0} đ");
        }

        public virtual void ShowBalance()
        {
            Console.WriteLine($"Your balancer: {GetBalance():N0} đ");
        }
    }

    public class NormalAccount : Account
    {
        public NormalAccount(decimal initialAmount)
        {
            balance = initialAmount;
        }

        public override decimal GetBalance()
        {
            return balance;
        }
    }

    public class ExchangeAccount : Account
    {
        private decimal exchangeRate;
        private decimal amount;

        public ExchangeAccount(decimal amount, decimal exchangeRate)
        {
            this.amount = amount;
            this.exchangeRate = exchangeRate;
            balance = exchangeRate * amount;
        }

        public override decimal GetBalance()
        {
            return balance;
        }
    }

    // PHẦN 2: Instrument
    public abstract class Instrument
    {
        public string Name { get; set; }
        public int Year { get; set; }

        public Instrument(string name, int year)
        {
            Name = name;
            Year = year;
        }

        public abstract void Play();
        public abstract void ShowInfo();
    }

    public class Guitar : Instrument
    {
        public int NumberOfStrings { get; set; }

        public Guitar(string name, int year, int numberOfStrings)
            : base(name, year)
        {
            NumberOfStrings = numberOfStrings;
        }

        public override void Play()
        {
            Console.WriteLine($"{Name} is playing with {NumberOfStrings} strings.");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Instrument: {Name}, Year: {Year}, Strings: {NumberOfStrings}");
        }
    }

    public class Piano : Instrument
    {
        public int NumberOfKeys { get; set; }

        public Piano(string name, int year, int numberOfKeys)
            : base(name, year)
        {
            NumberOfKeys = numberOfKeys;
        }

        public override void Play()
        {
            Console.WriteLine($"{Name} is playing with {NumberOfKeys} keys.");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Instrument: {Name}, Year: {Year}, Keys: {NumberOfKeys}");
        }
    }

    // MAIN PROGRAM
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("========= PRACTICAL EXAM: C# OOP =========");
            Console.WriteLine("1. Bank Account System");
            Console.WriteLine("2. Music Instrument Management");
            Console.Write("Choose [1-2]: ");
            var option = Console.ReadLine();

            if (option == "1")
            {
                RunBankAccount();
            }
            else if (option == "2")
            {
                RunInstrumentSystem();
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static void RunBankAccount()
        {
            Console.WriteLine("\n-- Bank Account --");
            Console.WriteLine("1. Normal Account");
            Console.WriteLine("2. Exchange Account");
            Console.Write("Choose account type: ");
            var choice = Console.ReadLine();

            IAccount account;

            if (choice == "1")
            {
                Console.Write("Enter amount (VND): ");
                decimal amount = decimal.Parse(Console.ReadLine());
                account = new NormalAccount(amount);
            }
            else
            {
                Console.Write("Enter amount (USD): ");
                decimal usd = decimal.Parse(Console.ReadLine());

                Console.Write("Enter exchange rate (e.g., 25000): ");
                decimal rate = decimal.Parse(Console.ReadLine());

                account = new ExchangeAccount(usd, rate);
            }

            account.ShowBalance();

            Console.Write("Enter amount to transfer (VND): ");
            decimal transfer = decimal.Parse(Console.ReadLine());
            account.Transfer(transfer);

            account.ShowBalance();
        }

        static void RunInstrumentSystem()
        {
            Console.WriteLine("\n-- Instrument List --");
            List<Instrument> instruments = new List<Instrument>
            {
                new Guitar("Fender Stratocaster", 2020, 6),
                new Piano("Yamaha P45", 2021, 88),
                new Guitar("Yamaha F310", 2022, 6),
                new Piano("Casio CDP-S100", 2023, 88),
                new Guitar("Taylor GS Mini", 2019, 6)
            };

            foreach (var instrument in instruments)
            {
                instrument.ShowInfo();
                instrument.Play();
                Console.WriteLine();
            }
        }
    }
}
