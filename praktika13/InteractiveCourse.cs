using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika13
{
    internal class InteractiveCourse: Course
    {
        private int upr;
        private string system;
        public int Upr {  get; set; }
        public string System { get; set; }
        public InteractiveCourse(string name, string opis, string avtor, int money, int upr, string system): base(name,opis,avtor,money)
        {
            Upr = upr;
            System = system;
        }
        public void CheckSystem(string systemp)
        {
            if (systemp.Contains(System))
            {
                Console.WriteLine($"Ваша система совместима с курсом: {Name}");
            }
            else
            {
                Console.WriteLine($"Ваша система не совместима с этим куhсом. Нужен комп помощнее.");
            }
        }
        public void Info()
        {
            base.Info();
            Console.WriteLine("Тип курса: Интерактивный курс");
            Console.WriteLine($"Кол-во упражнений: {Upr}");
            Console.WriteLine($"Системные требования: {System}");
        }
    }
}
