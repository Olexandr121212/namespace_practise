using System;
using System.Collections.Generic;
using System.Text;

namespace namespace_practise
{
    struct Employee
    {
        string name;
        int? age;
        int? salary;

        public Employee(string name, int? age, int? salary)
        {
            this.name = name;
            this.age = age;
            this.salary = salary;
        }

        public void showInfo()
        {
            Console.WriteLine($"Ім'я: {name}");
            Console.WriteLine(age != null ? age : "Не вказано");
            Console.WriteLine(salary != null ? salary : "Не вказано");
        }
    }
}
