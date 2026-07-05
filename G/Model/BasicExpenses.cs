using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G.Model

{
    public class BasicExpenses
    {
        private long _monthlyExpenses;
        public long MonthlyExpenses
        {
            get { return _monthlyExpenses; }
            private set 
            { 
                if(value > 0) { _monthlyExpenses = value; }
                else { throw new InvalidOperationException("Базовые расходы не могут быть неположительными"); }
            }
        }

        public BasicExpenses(long monthlyExpenses)
        {
            MonthlyExpenses = monthlyExpenses;
        }


        public void AnnualIndexation(decimal inflation)
        {
            decimal coefficient = (inflation + 4) / 100 + 1;
            decimal result = MonthlyExpenses * coefficient;
            MonthlyExpenses = (long)result;
        }
    }
}
