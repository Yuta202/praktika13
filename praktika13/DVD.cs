using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika13
{
    internal class DVD: LibraryItem
    {
        private int time;
        private int rating;
        public int Time
        {
            get { return time; }
            set
            {
                if(value<=0)
                {
                    Console.WriteLine("Время не может быть отрицательным или равно 0.");
                }
                else
                {
                    time = value;
                }
            }
        }
        public int Rating 
        {
            get { return rating; }
            set
            {
                if(value<0)
                {
                    Console.WriteLine("Рейтинг не может быть отрицательным.");
                }
                else
                {
                    rating = value;
                }
            }
        }
        public DVD(string title, string avtor, int izdanie, string status, int time, int rating):base( title, avtor, izdanie, status)
        {
            Time = time;
            Rating = rating;
        }
        public void Info()
        {
            base.Info();
            Console.WriteLine($"Продолжительность видео: {Time} минут");
            Console.WriteLine($"Рейтинг: {Rating}");
        }
    }
}
