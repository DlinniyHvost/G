using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G.Model.FinancialSystem
{
    public class RosStat
    {
        private IWeekInflationCalculator inflationCalculator;

        public decimal LastWeekInflation { get; private set; } // все значения инфляции в процентах (т.е. нужно делить на 100)
        private decimal[] yearInflation;
        public decimal Inflation
        {
            get
            {
                decimal sum = 0m;
                for(int i = 0; i < 52; i++)
                    sum += yearInflation[i];
                return sum;
            }
        }
        public decimal SixWeekInflation
        {
            get
            {
                decimal result = 0;
                for(int i = 46; i < 52; i++)
                    result += yearInflation[i];
                return result;
            }
        }
        public decimal SixWeekAgoInflation
        {
            get
            {
                decimal result = 0;
                for (int i = 40; i < 46; i++)
                    result += yearInflation[i];
                return result;
            }
        }

        public RosStat(IWeekInflationCalculator infl_calculator)
        {
            yearInflation = new decimal[52];
            for(int i = 0; i < 52; i++)
            {
                yearInflation[i] = 0.12m;
            }
            inflationCalculator = infl_calculator;
        }


        public void UpdateInflation(decimal keyRate)
        {
            LastWeekInflation = inflationCalculator.CalculateInflation(keyRate, Inflation);
            UpdateYearInflation();
        }

        private void UpdateYearInflation()
        {
            for (int i = 0; i < 51; i++)
                yearInflation[i] = yearInflation[i + 1];
            yearInflation[51] = LastWeekInflation;
        }
    }
}
