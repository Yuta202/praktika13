using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika13
{
    internal class Book: LibraryItem
    {
        private int pages;
        private int isbn;
        public int Pages
        {
            get { return pages; }
            set
            {
                if(value<= 0)
                {
                    Console.WriteLine("Кол-во страниц не может равняться или быть меньше 0");
                }
                else
                {
                    pages = value;
                }
            }
        }
        public int ISBN { get; set; }
        public Book(string title, string avtor, int izdanie, string status, int pages, int isbn ): base(title, avtor, izdanie, status)
        {
            Pages = pages;
            ISBN = isbn;
        }
        public void Info()
        {
            base.Info();
            Console.WriteLine($"Номер издания: {ISBN}");
            Console.WriteLine($"Кол-во страниц: {Pages}");

        }
    }
}
