using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp17
{
    internal class Error
    {
        static void Main(string[] args)
        {
            Student student = new Student("Иван", "Петров", 20);
            Console.WriteLine($"Полное имя: {student.FullName}, Возраст: {student.Age}");

            student.Age = 5;
            Console.WriteLine($"Возраст после попытки установки: {student.Age}");

            student.Age = 25;
            Console.WriteLine($"Возраст после установки: {student.Age}");







            // При запуске выдаст ошибку и обьяснит почему
        }
    }
}
