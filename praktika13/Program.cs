using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika13
{
    internal class Program
    {
        static void Main(string[] args)
        {
           //задание 1
            Employee emp = new Employee("Петя", "Работник", 50000,26|12|15 );
            Manager man = new Manager("Лёха", 80000, 15 | 12 | 12, 10);
            Developer dev = new Developer("Анатолий", 100000, 10 | 10 | 10, "C#");
            Director dir = new Director("Руслан", 120000, 7 | 7 | 7, "IT");
            emp.Info();
            man.Sobr();
            dev.Info();
            dir.Info();
            //задание 2
            CheckingAccount chec = new CheckingAccount("Петя", 1523648, 1000, 500);
            SavingsAccount sav = new SavingsAccount("Люба",1448556984, 10000, 5);
            CreditAccount credit = new CreditAccount("Артемий", 1236548, 5000);
            // CheckingAccount
            chec.Info();
            chec.Withdraw(1200);
            chec.Withdraw(400);
            //SavingsAccount
            sav.Info();
            sav.Procent();
            // CreditAccount
            credit.Info();
            credit.Pogashenie(2000);
            // задание 4
            Course cours = new Course("Веб-разработка", "курс направлен на изучение основ веб-разработки", "Карлсон", 15000);
            VideoCurse video = new VideoCurse("Разборка и сборка автомата", "научим собирать и разбирать автомат", "Водолазов", 1500, 1, 15);
            TextCourse text = new TextCourse("Статические члены", "Разберем все что сможем", "Донателла", 5000, 2, 15);
            InteractiveCourse interactive = new InteractiveCourse("Веб-разработка", "Практический курс по разработке веб приложений", "Петя", 20000, 30, "Windows 9, HTML5, CSS3");
            cours.Info();
            video.Info();
            text.Info();
            interactive.CheckSystem("Windows 11, HTML5, CSS3");
            interactive.Info();
            // задание 3
            LibraryItem libr = new LibraryItem("Война и мир", "Л.Н.Толстой", 1828 - 1920, "В библеотеке");
            Book book = new Book("Преступление и наказание", "Ф.М.Достоевский",100,"В библеотеке",1000, 1 - 52354 - 5522);
            Magazine magaz = new Magazine("National Geographic", "Various Authors", 2024, "Не в библеотеке", 1500, "Ежемесячный");
            DVD dvd = new DVD("Гарри поттер и тайная комната", "Джоан Роулинг", 1997, "Фильм", 161, 10);
            Audiobook audio = new Audiobook("Ай болит", "Корней чуковский", 3, "В наличие", 50, "Петя");
            libr.Info();
            book.Info();
            magaz.Info();
            dvd.Info();
            audio.Info();

        }
    }
}
