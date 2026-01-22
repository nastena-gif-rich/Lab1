using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Создаем объект класса Student
            Student student = new Student();

            // 2. Задаем значения полям
            student.FIO = "Иванов";
            student.Ocenka1 = 3;
            student.Ocenka2 = 5;

            // 3. Выводим данные студента
            student.Show();

            // 4. Рассчитываем и выводим среднюю оценку
            float sred = student.SredOcenka();
            Console.WriteLine($"Средняя оценка: {sred:F1}");

            Console.ReadKey();
        }
    }

    class Student
    {
        // Открытые поля для хранения данных
        public string FIO;
        public int Ocenka1;
        public int Ocenka2;

        // Метод для отображения данных о студенте
        public void Show()
        {
            Console.WriteLine($"Студент: {FIO}");
            Console.WriteLine($"Оценка 1: {Ocenka1}");
            Console.WriteLine($"Оценка 2: {Ocenka2}");
        }

        // Метод для подсчета средней оценки
        public float SredOcenka()
        {
            return (Ocenka1 + Ocenka2) / 2.0f;
        }
    }
}