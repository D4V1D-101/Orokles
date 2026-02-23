using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orokles
{
    abstract internal class BankingService
    {
        public Owner Owner { get; }

        protected BankingService(Owner owner)
        {
            this.Owner = owner;
        }   
    }
}
