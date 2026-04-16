using System;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;

class Program
{
    static void Main()
    {
        Console.Write("Введите ваш вес (кг): ");
        double weight = Convert.ToDouble(Console.ReadLine());

        Console.Write("Введите ваш рост (м): ");
        double height = Convert.ToDouble(Console.ReadLine());

        double bmi = weight / (height * height);

        Console.WriteLine($"\nваш ИМТ: {bmi:F2}");

        if (bmi <18.5)
        {
            Console.writleline("Недостаточный вес");
        }
        else if (bmi < 25)
        {
            Console.WriteLine("нормальный вес");
        }
        else if (bmi < 30)
        {
            Console.WriteLine("избыточный вес");
        }
        else if (bmi < 35)
        {
            Console.WriteLine("одирение 1 степени");
        }
        else if (bmi < 40)
        {
            Console.WriteLine("ожирение 2 степени");
        }
        else
        {
            Console.WriteLine("ожирение 3 степени");
        }
    
    }

}kaput
