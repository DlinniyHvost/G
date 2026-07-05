using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G.Model
{
    public class Work
    {
        private short _level;
        public short Level
        {
            get { return _level; }
            set
            {
                if (value < 1)
                    _level = 1;
                else if(value > 6)
                    _level = 6;
                else
                    _level = value;
            }
        }

        private long _salary;
        public long Salary
        {
            get { return _salary; }
            set
            {
                if (value < 0)
                    _salary = 0;
                else
                    _salary = value;
            }
        }

        public Work(short level, long salary)
        {
            Level = level;
            Salary = salary;
        }


        public void Promotion()
        {
            if(Level < 10)
            {
                Level += 1;
                Salary = (long)(Salary * 1.2);
            }
        }

        public void SalaryIndexation(decimal inflation)
        {
            decimal index = ((inflation + 2) / 100) + 1;
            Salary = (long)(Salary * index);
        }
    }
}
