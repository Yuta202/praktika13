using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika13
{
    internal class CreditAccount: BankAccount
    {
        private int creditlemit;
        public int Creditlemit { get; set; }
        public CreditAccount(string name, int nomer, int creditlemit):base(name, nomer, creditlemit)
        {
            Creditlemit = creditlemit;
        }
        public void Pogashenie(int number)
        {
            if(number <= 0)
            {
                Console.WriteLine("Сумма платежа должна быть положительной.");
            }
            Balance += number;
            if(Balance> Creditlemit)
            {
                Balance = Creditlemit;
            }
            Console.WriteLine($"Кредитный счет {Nomer}: внесен платеж{number}");
            Console.WriteLine($"доступный кредит: {Balance} ");
            Console.WriteLine($"Использовано: {Creditlemit - Balance} ");
        }
        public void Info()
        {
            Console.WriteLine($"Номер счета: {Nomer} ");
            Console.WriteLine($"Владелец: {Name} ");
            Console.WriteLine($"Кредитный лимит: {Creditlemit} ");
            Console.WriteLine($"Доступный кредит: {Balance} ");
            Console.WriteLine($"Использовано: {Creditlemit - Balance} ");
            Console.WriteLine("Дата погашения: 26.09.2007");
        }

    }
}
