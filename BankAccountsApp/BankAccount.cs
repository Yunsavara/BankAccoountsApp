using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountsApp
{
    public class BankAccount
    {
        public string Owner { get; set; }
        public Guid AccountNumber { get; set; }
        // visibility protected (only work in parent and its child class) for set
        public decimal Balance { get; protected set; }

        public BankAccount(string owner)
        {
            Owner = owner;
            AccountNumber = Guid.NewGuid();
            Balance = 0;
        } 

        // virtual make the function can be override by the child class
        public virtual string Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                return $"The amount {amount} is invalid!";
            }
            else if (amount >= 1000)
            {
                return $"Deposit Limit Reached!";
            }

            // set to Balance property
            Balance += amount;
            return $"Deposit {amount} Successfully!";
        }

        public string Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                return $"The amount isn't met the requirement";
            }

            if (amount > Balance)
            {
                return $"The balance isn't met the requirement";
            }

            // set to Balance property
            Balance -= amount;
            return $"Withdraw {amount} Successfully!";
        }
    }
}
