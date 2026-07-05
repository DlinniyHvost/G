using G.Model.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G.Model.FinancialSystem
{
    public class WeekInflationCalculator : IWeekInflationCalculator
    {
        private UniformGenerator generator;

        public WeekInflationCalculator()
        {
            generator = new UniformGenerator();
        }

        public decimal CalculateInflation(decimal keyRate, decimal inflation)
        {
            if (inflation >= 9)
            {
                if (keyRate < 11)
                    return generator.Generate(0.2m, 0.45m);
                else if (keyRate < 13)
                    return generator.Generate(0.12m, 0.3m);
                else if (keyRate < 15)
                    return generator.Generate(0.05m, 0.18m);
                else
                    return generator.Generate(0m, 0.1m);
            }
            else if (inflation >= 6 && inflation < 9)
            {
                if (keyRate < 8.5m)
                    return generator.Generate(0.15m, 0.35m);
                else if (keyRate < 10)
                    return generator.Generate(0.1m, 0.25m);
                else if (keyRate < 13)
                    return generator.Generate(0.05m, 0.1m);
                else
                    return generator.Generate(0m, 0.1m);
            }
            else if(inflation >= 4.5m && inflation < 6)
            {
                if (keyRate < 6)
                    return generator.Generate(0.07m, 0.2m);
                else if (keyRate < 7.5m)
                    return generator.Generate(0.05m, 0.12m);
                else if (keyRate < 11m)
                    return generator.Generate(0.02m, 0.1m);
                else
                    return generator.Generate(0m, 0.08m);
            }
            else
            {
                if (keyRate < 4)
                    return generator.Generate(0.08m, 0.15m);
                else if (keyRate < 6)
                    return generator.Generate(0.05m, 0.1m);
                else if (keyRate < 9)
                    return generator.Generate(0.03m, 0.1m);
                else
                    return generator.Generate(0m, 0.08m);
            }
        }
    }
}
