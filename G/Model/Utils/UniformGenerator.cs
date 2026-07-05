using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G.Model.Utils
{
    public class UniformGenerator
    {
        public UniformGenerator() { }

        public decimal Generate(decimal min,  decimal max)
        {
            Random random = new Random();
            decimal rand_decimal = min + (max - min) * (decimal)random.NextDouble();
            decimal result = Math.Round(rand_decimal, 2);
            return result;
        }
    }
}
