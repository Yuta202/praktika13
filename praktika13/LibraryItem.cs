using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika13
{
    internal class LibraryItem
    {
        private string title;
        private string avtor;
        private int izdanie;
        private string status;
        public string Title { get; set; }
        public string Avtor { get; set; }
        public int Izdanie
        {
            get { return izdanie; }
            set
            {
                if (value < 0 && value > 2025)
                {
                    Console.WriteLine("Такой даты не существует.");
                }
                else
                {
                    izdanie = value;
                }
            }
        }
        public string Status { get; set; }
        public LibraryItem(string title, string avtor, int izdanie, string status)
        {
            Title = title;
            Avtor = avtor;
            Izdanie = izdanie;
            Status = status;
        }
        public  void Info()
        {
            Console.WriteLine($"Название книги: {Title}");
            Console.WriteLine($"Имя автора: {Avtor}");
            Console.WriteLine($"Год издания: {Izdanie}");
            Console.WriteLine($"Статус доступности: {Status}");
        }
    }
}
