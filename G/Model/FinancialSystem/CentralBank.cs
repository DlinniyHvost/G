using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G.Model.FinancialSystem
{
    public class CentralBank
    {
        private decimal _keyRate;
        public decimal KeyRate
        {
            get { return _keyRate; }
            private set
            {
                if(value > 0)
                    _keyRate = value;
                else
                    _keyRate = 5m;
            }
        }
        private RosStat _rosStat;
        
        public CentralBank(decimal startKeyRate, RosStat _rosStat)
        {
            KeyRate = startKeyRate;
            _rosStat = _rosStat;
        }


        public void UpdateKeyRate()
        {
            decimal changeRate;
            decimal inflation = _rosStat.Inflation;

            if(inflation > 9)
            {
                if(KeyRate < 11) { changeRate = 7; }
                else if(KeyRate < 13) { changeRate = 4; }
                else if(KeyRate < 15) { changeRate = 2; }
                else { changeRate = 1; }
            }
            else if(inflation > 6)
            {
                if (KeyRate < 8.5m) { changeRate = 4m; }
                else if (KeyRate < 10) { changeRate = 2; }
                else if (KeyRate < 13) { changeRate = 0.25m; }
                else { changeRate = -1; }
            }
            else if(inflation > 4.5m)
            {
                if (KeyRate < 6m) { changeRate = 0.5m; }
                else if (KeyRate < 7.5m) { changeRate = 0.25m; }
                else if (KeyRate < 11) { changeRate = -1m; }
                else { changeRate = -2.5m; }
            }
            else
            {
                if (KeyRate < 4) { changeRate = 0.25m; }
                else if (KeyRate < 6) { changeRate = -0.25m; }
                else if (KeyRate < 9) { changeRate = -1m; }
                else { changeRate = -3; }
            }

            KeyRate += changeRate;
            if (KeyRate > 21) { KeyRate = 21m; }
            if(KeyRate < 3) { KeyRate = 3m; }
        }
    }
}
