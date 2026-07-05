using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G.Model.FinancialSystem
{
    public interface IWeekInflationCalculator
    {
        decimal CalculateInflation(decimal keyRate, decimal inflation);  
    }
}
