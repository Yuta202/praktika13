using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika13
{
    internal class Course
    {
        private string name;
        private string opis;
        private string avtor;
        private double money;
        public string Name { get; set; }
        public string Opis { get; set; }
        public string Avtor { get; set; }
        public double Money
        {
            get { return money; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Стоимость не может быть отрицательной.");
                }
                else
                {
                    money = value;
                }
            }
        }
        public Course(string name, string opis, string avtor, double money)
        {
            Name = name;
            Opis = opis;
            Avtor = avtor;
            Money = money;
        }
        public void Info()
        {
            Console.WriteLine($"Название курса: {Name} ");
            Console.WriteLine($"Описание: {Opis} ");
            Console.WriteLine($"Автор: {Avtor} ");
            Console.WriteLine($"Цена: {Money} ");
        }
    }
}
