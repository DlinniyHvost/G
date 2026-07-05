using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G.Model
{
    public class Account
    {
        public long Amount { get; private set; }

        public Account(long startBalance)
        {
            Amount = startBalance;
        }

        public void DepositMoney(long sum)
        {
            if(sum >= 0)
            {
                Amount += sum;
                return;
            }
            throw new InvalidOperationException("Невозможно внести на счет отрицательную сумму");
        }

        public void WriteOffMoney(long sum)
        {
            if(Amount - sum >= 0)
            {
                Amount -= sum;
                return;
            }
            throw new InvalidOperationException("Недостаточно средств на счете для проведения операции");
        }
    }
}
