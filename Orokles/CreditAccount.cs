using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orokles
{
    internal class CreditAccount : BankAccount
    {
        public double CreditAmount { get; }
        public CreditAccount(Owner owner) : base(owner)
        {
            this.CreditAmount = CreditAmount;
        }
        public override bool Withdraw(double amount)
        {
            if ((this.Amount - amount)< -1*this.CreditAmount)
            {
                return false;
            }
            this.Amount -= amount;
            return true;
        }
        

    }
}
