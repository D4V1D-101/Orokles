using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orokles
{
    internal class BankCard : BankingService
    {
        public string Number { get; }
        public BankAccount Account { get; }
        public BankCard(Owner owner, string cardNumber, BankAccount account) : base(owner)
        {
            this.Number = cardNumber;
            this.Account = account;
        }
        public bool Perchase(double amount)
        {
            return this.Account.Withdraw(amount);
        }
    }
}
