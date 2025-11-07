using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika13
{
    internal class BankAccount
    {
        private string name;
        private int nomer;
        private int balance;
        public string Name { get; set; }
        public int Nomer {  get; set; }
        public int Balance
        {
            get { return balance; }
            set
            {
                if(value < 0)
                {
                    Console.WriteLine("Ошибка. Баланс не может быть отрицательным.");
                }
                else
                {
                    balance = value;
                }
            }
        }
           
        public BankAccount(string name, int nomer, int balance)
        {
            Name = name;
            Nomer = nomer;
            Balance = balance;
        }
        public void Info()
        {
            Console.WriteLine($"Имя: {Name} ");
            Console.WriteLine($"Номер счета: {Nomer} ");
            Console.WriteLine($"Баланс: {Balance} ");

        }
    }
}
