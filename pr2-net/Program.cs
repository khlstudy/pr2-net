using System;

namespace BankEventsApp
{
    public delegate void BalanceChangedHandler(decimal newBalance);

    enum MenuOption
    {
        Exit = 0,
        Deposit = 1,
        Withdraw = 2
    }

    class BankAccount
    {
        private decimal balance;

        public event BalanceChangedHandler BalanceChangedDeposit;
        public event BalanceChangedHandler BalanceChangedWithdraw;

        private bool IsValidAmount(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Сума повинна бути бiльше 0!");
                return false;
            }
            return true;
        }

        public void Deposit(decimal amount)
        {
            if (!IsValidAmount(amount))
                return;

            balance += amount;
            Console.WriteLine($"Поповнено: {amount}");

            BalanceChangedDeposit?.Invoke(balance);
        }

        public void Withdraw(decimal amount)
        {
            if (!IsValidAmount(amount))
                return;

            if (amount > balance)
            {
                Console.WriteLine("Недостатньо коштiв!");
                return;
            }

            balance -= amount;
            Console.WriteLine($"Знято: {amount}");

            BalanceChangedWithdraw?.Invoke(balance);
        }
    }

    class AccountMonitor
    {
        public void OnBalanceChanged(decimal newBalance)
        {
            Console.WriteLine($"Новий баланс: {newBalance}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            BankAccount account = new BankAccount();
            AccountMonitor monitor = new AccountMonitor();

            account.BalanceChangedDeposit += monitor.OnBalanceChanged;
            account.BalanceChangedWithdraw += monitor.OnBalanceChanged;

            while (true)
            {
                MenuOption? choice = ReadChoice();

                if (choice == null)
                    continue;

                if (choice == MenuOption.Exit)
                    break;

                decimal? amount = ReadAmount();
                if (amount == null)
                    continue;

                switch (choice)
                {
                    case MenuOption.Deposit:
                        account.Deposit(amount.Value);
                        break;

                    case MenuOption.Withdraw:
                        account.Withdraw(amount.Value);
                        break;
                }
            }

            static MenuOption? ReadChoice()
            {
                Console.WriteLine("\nОберiть дiю:");
                Console.WriteLine("1 - Поповнити рахунок");
                Console.WriteLine("2 - Зняти кошти");
                Console.WriteLine("0 - Вийти");

                Console.Write("Ваш вибiр: ");

                if (int.TryParse(Console.ReadLine(), out int value) &&
                    Enum.IsDefined(typeof(MenuOption), value))
                {
                    return (MenuOption)value;
                }

                Console.WriteLine("Неправильний вибiр!");
                return null;
            }

            static decimal? ReadAmount()
            {
                Console.Write("Введiть суму: ");

                if (!decimal.TryParse(Console.ReadLine(), out decimal amount))
                {
                    Console.WriteLine("Некоректна сума!");
                    return null;
                }

                return amount;
            }
        }
    }
}