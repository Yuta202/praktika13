using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika13
{
    internal class VideoCurse: Course
    {
        private int video;
        private double time;
        public int Video
        {
            get { return video; }
            set
            {
                if (value< 0)
                {
                    Console.WriteLine("Кол-во видео не может быть отрицательным.");
                }
                else
                {
                    video = value;
                }
            }
        }
        public double Time
        {
            get { return time; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Время видео не может быть меньше 0.");
                }
                else
                {
                    time = value;
                }
            }
        }
        public VideoCurse(string name,string opis, string avtor,int money, int video, double time):base(name, opis, avtor, money)
        { 
            Video = video;
            Time = time;
        }
        public void Info()
        {
            base.Info();
            Console.WriteLine("Тип урока: Видеокурс.");
            Console.WriteLine($"Кол-во видеоуроков: {Video}мин.");
            Console.WriteLine($"Время видео: {Time}");
        }
    }
}
