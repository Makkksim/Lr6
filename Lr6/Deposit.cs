using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lr6
{
    class Deposit : BankTransaction
    {
        public Deposit(decimal amount) : base(amount) { }

        public override void ProcessTransaction()
        {
            Console.WriteLine($"Deposit completed: +{Amount} грн");
        }
    }

}
