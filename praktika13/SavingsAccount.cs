using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika13
{
    internal class SavingsAccount: BankAccount
    {
        private int interestRate;
        public int InterestRate { get; set; }
        public SavingsAccount(string name, int nomer, int balance, int interestRate): base(name, nomer, balance)
        {
            InterestRate = interestRate;
        }
        public void Procent()
        {
            double interest = Balance * InterestRate;
            Console.WriteLine($"Сберегательный счет {Nomer}: начислены проценты {interest}, по ставке {InterestRate} ");
        }
        public void Info()
        {
            base.Info();
            Console.WriteLine($"процентная ставка: {InterestRate} ");
            Console.WriteLine($"Доход за год {Balance * InterestRate} ");
        }
    }
}
