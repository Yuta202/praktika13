using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika13
{
    internal class Magazine: LibraryItem
    {
        private int number;
        private string frequency;
        public int Number
        {
            get { return number; }
            set
            {
                if(value < 0)
                {
                    Console.WriteLine("Номер не может быть отрицательным.");
                }
                else
                {
                    number = value;
                }
            }
        }
        public string Frequency { get; set; }
        public Magazine(string title, string avtor, int izdanie, string status,int number, string frequency): base(title, avtor, izdanie, status)
        {
            Number = number;
            Frequency = frequency;
        }
        public void Info()
        {
            base.Info();
            Console.WriteLine($"Номер выпуска: {Number}");
            Console.WriteLine($"Переодичность: {Frequency}");
        }
    }
}
