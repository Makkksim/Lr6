using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lr6
{
    class Withdrawal : BankTransaction
    {
        public Withdrawal(decimal amount) : base(amount) { }

        public override void ProcessTransaction()
        {
            Console.WriteLine($"Withdrawal completed: -{Amount} грн");
        }
    }

}
