using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace praktika13
{
    internal class CheckingAccount : BankAccount
    {
        private int owerdraft;
        public int Owerdraft { get; set; }
        public CheckingAccount(string name, int nomer, int balance, int owerdraft) : base(name, nomer, balance)
        {
            Owerdraft = owerdraft;
        }
        public bool Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Сумма снятия не может быть отрицательной.");
            }
            double avaliblbalance = Balance + Owerdraft;
            if (amount > avaliblbalance)
            {
                Console.WriteLine($"Текущий счет {Nomer},превышен лимит овердрафта. Запрошено: {amount}, имеется: {avaliblbalance}. ");
                return false;
            }
            double dolg = Balance - amount;
            Console.WriteLine($"Текущий счет {Nomer}: снятие{amount}, баланс {Balance}");
            if (dolg < 0)
            {
                Console.WriteLine($"Использован овердрафт. Задолжность: {dolg}");
            }
            return true;
        }
       public void Info()
       {
         base.Info();
            Console.WriteLine($"Лимит овердрафта: {Owerdraft} ");
            Console.WriteLine($"Доступно средств: {Balance + Owerdraft} ");
       }
    }
}
