using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika13
{
    internal class Developer : Employee
    {
        private string programm;
        public string Programm { get; set; }
        public Developer(string name, int zp, double data, string programm) : base(name, "Разработчик", zp, data)
        {
            Programm = programm;
        }
        public void Info()
        {
            base.Info();
            Console.WriteLine($"{Name}, пишет код на: {Programm}");
        }
    }
}
