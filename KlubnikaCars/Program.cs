using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlubnikaCars
{
    class Program
    {
        static void Main()
        {
            List<DrivingSchoolMember> students = new List<DrivingSchoolMember> 
            { 

                new DrivingSchoolMember("Ivan", "Ivanov", "+375291991155", 20),
                new DrivingSchoolMember("Anna", "Smirnova", "+375331234567", 21),
                new DrivingSchoolMember("Alexey", "Petrov", "+375441234567", 30),
                new DrivingSchoolMember("Maria", "Sidorova", "+375291234568", 22),
                new DrivingSchoolMember("Dmitry", "SixSevenovich", "+375291234569", 67),
                new DrivingSchoolMember("Elena", "Volkova", "+375293456781", 23),
                new DrivingSchoolMember("Sergey", "Novikov", "+375292345670", 18)
            };

            List<Lesson> lessons = new List<Lesson>
            {
                new TheoryLesson(122, 90, "Правила ПДД", 500),
                new TheoryLesson(124, 90,"Дорожные знаки и разметка", 1500),
                new DriveLesson("BMW","Параллельная парковка", 45, 1200),
                new DriveLesson("Audi", "Заезд в гараж", 45, 1000),
                new OnlineLesson("https://meet.google.com/abc-defg-hij", "Повторение ПДД", 90, 2000)
            };

            Console.WriteLine("--- Список занятий автошколы ---");
            foreach (var lesson in lessons)
            {
                Console.WriteLine(lesson.Describe());
            }

            Console.WriteLine("\n--- Список учеников ---");
            foreach(var student in students)
            {
                Console.WriteLine(student.Describe());
            }

            Console.WriteLine("\n--- Попытка создать некорректное занятие ---");
            try
            {
                Lesson badLesson = new  OnlineLesson("","Повторение знаков и разметки", 60, 1000);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ожидаемая ошибка: {ex.Message}");
            }
        }
    }
}
