using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orokles
{
    internal class SavingsAccount : BankAccount
    {
        public const double INSTREST = 0.2;
        public double Interest { get; set; }
        public SavingsAccount(Owner owner) : base(owner)
        {
            this.Interest = INSTREST;
        }

        public override bool Withdraw(double amount)
        {
            if (amount>0 &&(this.Amount-amount) <0)
            {
                return false;
            }
            this.Amount -= amount;
            return true;

        }
        public void AddInterest()
        {
            if (this.Amount > 0)
            {
                this.Amount += this.Amount/ 100*this.Interest;
            }
        }

    }
}
