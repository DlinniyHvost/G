using G.Model.FinancialSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G.Model
{
    public class Game
    {
        public RosStat rosStat { get; private set; }
        public CentralBank CB { get; private set; }
        public Account account { get; private set; }
        public BasicExpenses basicExpenses { get; private set; }
        public Work work { get; private set; }
        public int move { get; private set; }

        public Game(decimal startKeyRate, long startBalance, long startMonthlyExpenses, short startWorkLevel, long startSalary)
        {
            rosStat = new RosStat(new WeekInflationCalculator());
            CB = new CentralBank(startKeyRate, rosStat);
            account = new Account(startBalance);
            basicExpenses = new BasicExpenses(startMonthlyExpenses);
            work = new Work(startWorkLevel, startSalary);
            move = 1;
        }

        public void MakeAMove1()
        {
            rosStat.UpdateInflation(CB.KeyRate);
            if(move % 104 == 0)
            {
                work.Promotion();       // раз в 2 года
                work.SalaryIndexation(rosStat.Inflation);           // ежегодно
                basicExpenses.AnnualIndexation(rosStat.Inflation);  // ежегодно
                account.DepositMoney(work.Salary);                      // ежемесячно
                account.WriteOffMoney(basicExpenses.MonthlyExpenses);   // ежемесячно

                if (move % 6 == 0)
                    CB.UpdateKeyRate();
            }
            else if(move % 52 == 0)
            {
                work.SalaryIndexation(rosStat.Inflation);           // ежегодно
                basicExpenses.AnnualIndexation(rosStat.Inflation);  // ежегодно
                account.DepositMoney(work.Salary);                      // ежемесячно
                account.WriteOffMoney(basicExpenses.MonthlyExpenses);   // ежемесячно
                if (move % 6 == 0)
                    CB.UpdateKeyRate();
            }
            else if(move % 6 == 0)
            {
                CB.UpdateKeyRate();
                if(move % 4 == 0)
                {
                    account.DepositMoney(work.Salary);                      // ежемесячно
                    account.WriteOffMoney(basicExpenses.MonthlyExpenses);   // ежемесячно
                }
            }
            else if(move % 4 == 0)
            {
                account.DepositMoney(work.Salary);                      // ежемесячно
                account.WriteOffMoney(basicExpenses.MonthlyExpenses);   // ежемесячно
            }
            move++;
        }

        
        public void MakeAMove()
        {
            rosStat.UpdateInflation(CB.KeyRate);

            UpdateWork();
            UpdateBasicExpenses();
            UpdateAccount();

            if(move % 6 == 0) { CB.UpdateKeyRate(); }
            move++;
        }


        private void UpdateWork()
        {
            WorkPromotionMaybe();   // повышение, раз в 2 года
            SalaryIndexationMaybe(); // индексация зп, раз в год
        }

        private void WorkPromotionMaybe()
        {
            if(move % 104 == 0) { work.Promotion(); }
        }
        private void SalaryIndexationMaybe()
        {
            if(move % 52 == 0) { work.SalaryIndexation(rosStat.Inflation); }
        }


        private void UpdateBasicExpenses()
        {
            if(move % 52 == 0) { basicExpenses.AnnualIndexation(rosStat.Inflation); }   // индексадия, раз в год
        }


        private void UpdateAccount()    // зачисление зп, списание базовых месячных расходов
        {
            if(move % 4 == 0)
            {
                account.DepositMoney(work.Salary);
                account.WriteOffMoney(basicExpenses.MonthlyExpenses);
            }
        }

        
    }
}
