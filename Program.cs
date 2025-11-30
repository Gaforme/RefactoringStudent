using System;

public class Student
{
    public string FirstName { get; set; }
    public string LastName { get; set; }

    private int _age;

    public int Age
    {
        get => _age;
        set
        {
            if (value < 6 || value > 100)
            {
                Console.WriteLine("Ошибка: Возраст должен быть в пределах от 6 до 100 лет.");
            }
            else
            {
                _age = value;
            }
        }
    }

    public Student(string firstName, string lastName, int age)
    {
        FirstName = firstName;
        LastName = lastName;
        Age = age;
    }

    public string FullName => $"{FirstName} {LastName}";
}