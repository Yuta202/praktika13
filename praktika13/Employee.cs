using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika13
{
    internal class Employee
    {
        private string name;
        private string post;
        private int zp;
        private double data;
        public string Name
        { get; set; }
        public string Post
            { get; set; }
        public int Zp
        {
            get {  return zp; }
            set
            {
                if( value < 0 )
                {
                    Console.WriteLine("Ошибка. Зарплата не может быть отрицательной.");
                }
                else
                {
                    zp = value;
                }
            }
        }
        public double Data
        {
            get { return data; }
            set
            {
                if( value < 0)
                {
                    Console.WriteLine("Дата не может быть отрицательной.");
                }
                else if(value > 31)
                {
                    Console.WriteLine("Такой даты не существует");
                }
                else
                {
                    data = value;
                }
            }
        }
        public Employee(string name, string post, int zp,double data)
        {
            Name = name;
            Post = post;
            Zp = zp;
            Data = data;
        }
        public void Info()
        {
            Console.WriteLine($"Сотрудник {Name} ");
            Console.WriteLine($"Должность {Post} ");
            Console.WriteLine($"Зарплата {zp} ");
            Console.WriteLine($"Дата приема {data} ");
        }

    }
}
