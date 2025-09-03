using System;

namespace BankAccountNS
{
    /// <summary>
    /// Bank account demo class.
    /// </summary>
    public class BankAccount
    {
        private readonly string m_customerName;
        private double m_balance;

        // Constants for error messages
        public const string DebitAmountExceedsBalanceMessage = "Debit amount exceeds balance";
        public const string DebitAmountLessThanZeroMessage = "Debit amount is less than zero";

        private BankAccount() { }

        public BankAccount(string customerName, double balance)
        {
            m_customerName = customerName;
            m_balance = balance;
        }

        public string CustomerName
        {
            get { return m_customerName; }
        }

        public double Balance
        {
            get { return m_balance; }
        }

        public void Debit(double amount)
        {
            if (amount > m_balance)
            {
                throw new ArgumentOutOfRangeException("amount", amount, DebitAmountExceedsBalanceMessage);
            }

            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException("amount", amount, DebitAmountLessThanZeroMessage);
            }

            // Correct: subtract amount
            m_balance -= amount;
        }
        
        public void Credit(double amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException("amount", amount, "Credit amount is less than zero");
            }

            m_balance -= amount;
        }

        public void TransferTo(BankAccount destination, double amount)
        {
            if (destination == null)
                throw new ArgumentNullException(nameof(destination));

            this.Debit(amount);
            destination.Credit(amount);
        }

        public static void Main()
        {
            var acc1 = new BankAccount("Alice", 100);
            var acc2 = new BankAccount("Bob", 50);

            acc1.TransferTo(acc2, 40);

            Console.WriteLine(acc1.Balance); // 60
            Console.WriteLine(acc2.Balance); // 90

        }
    }
}
