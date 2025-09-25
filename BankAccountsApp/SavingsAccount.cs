using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountsApp
{
    public class SavingsAccount:BankAccount
    {
        public decimal InterestRate { get; set; }

        public SavingsAccount(string owner, decimal interestRate):base(owner + $" ({interestRate}%)")
        {
            InterestRate = interestRate;
        }

        // polymorphism
        // override will override the parent function
        public override string Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                return $"The amount {amount} is invalid!";
            }
            else if (amount >= 1000)
            {
                return $"Deposit Limit Reached!";
            }

            decimal interestAmount = (InterestRate / 100) * amount;
            Balance += amount + interestAmount;
            return $"Deposit {amount} Successfully!";
        }
    }
}
