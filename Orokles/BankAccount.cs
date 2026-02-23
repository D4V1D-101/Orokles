using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orokles
{
    abstract internal class BankAccount : BankingService
    {

        public double Amount { get; protected set; }
        public BankAccount(Owner owner) : base(owner)
        {
            
        }
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                this.Amount += amount;
            }
        }
        public abstract bool Withdraw(double amount); // nem implementáljuk -> nem visszük tovább

        public BankCard NewCard(string cardNumber) 
        {
            return new BankCard(this.Owner, cardNumber, this);
        }
    }
}
