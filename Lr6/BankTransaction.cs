using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lr6
{
    abstract class BankTransaction
    {
        public decimal Amount { get; set; }

        public BankTransaction(decimal amount)
        {
            Amount = amount;
        }

        public abstract void ProcessTransaction();
    }

}
