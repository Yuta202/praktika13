using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika13
{
    internal class Manager: Employee
    {
        private int chel;
        public int Chel
        {
            get { return chel; }
            set {
                if (value < 0)
                {
                    Console.WriteLine("Ошибка. Кол-во человек не может быть меньше 0.");
                }
                else
                { chel = value; }
            }
        }
        public Manager(string name, int zp, double data, int chel) : base(name  ,"Менеджер", zp, data)
        {
            Chel = chel;
        }
        public void Sobr()
        {
            base.Info();
            Console.WriteLine($"Размер комманды: {chel} ");
        }
    }
}
