using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika13
{
    internal class Audiobook: LibraryItem
    {
        private int time;
        private string dictor;
        public int Time
        {
            get { return time; }
            set
            {
                if(value < 0)
                {
                    Console.WriteLine("Время не может быть отрицательным или равно 0.");
                }
                else
                {
                    time = value;
                }
            }

        }
        public string Dictor { get; set; }
        public Audiobook(string title, string avtor, int izdanie, string status, int time, string dictor):base(title, avtor, izdanie, status)
        {
            Time = time;
            Dictor = dictor;
        }
        public void Info()
        {
            base.Info();
            Console.WriteLine($"Длительность аудиокниги: {Time} мин.");
            Console.WriteLine($"Озвучивает: {Dictor}");
        }

    }
}
