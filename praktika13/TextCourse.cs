using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika13
{
    internal class TextCourse : Course
    {
        private int glava;
        private int text;
        public int Glava { get; set; }
        public int Text { get; set; }
        public TextCourse(string name, string opis, string avtor, int money, int glava, int text) : base(name, opis, avtor, money)
        {
            Glava = glava;
            Text = text;
        }
        public void Info()
        {
            base.Info();
            Console.WriteLine("Тип урока: Текстовый курс");
            Console.WriteLine($"Кол-во глав: {Glava} ");
            Console.WriteLine($"Общий объем текста: {Text} ");

        }
    }
}
