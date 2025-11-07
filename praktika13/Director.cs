using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika13
{
    internal class Director: Employee
    {
        private string otdel;
        public string Otdel { get; set; }
        public Director(string name, int zp, double data, string otdel): base(name, "Директор", zp, data)
        {
            Otdel = otdel;
        }
        public void Info()
        {
            base.Info();
            Console.WriteLine($"{Name}, утвердил бюджет {Otdel}");
        }
         
    }
}
