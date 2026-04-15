using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student();
            Console.WriteLine("Введите ФИО студента"); student.Name =Console.ReadLine();
            Console.WriteLine("\nВведите первую оценку"); student.Grade1=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("\nВведите вторую оценку");  student.Grade2=Convert.ToInt32(Console.ReadLine());
            student.show();
            float sr = student.SredOcenka();
            Console.WriteLine($"Средняя оценка - {sr:F1}");
            Console.ReadKey();
        }
    }
    class Student
    {
        private string name;
        private float grade1;
        private float grade2;
        public Student()
        {
            name = "";
            grade1 = 0; grade2 = 0;
        }

       
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                name = value;
            }
        }
        public float Grade1
        {
            get
            {
                return grade1;
            }
            set
            {
               grade1 += value;
            }
        }
        public float Grade2
        {
            get
            {
                return grade2;
            }
            set
            {
                grade2 += value;
            }
        }

        public float SredOcenka()
        {
            float b= (grade1 + grade2) / 2;
            return b;
        }

        public void show()
        {
            Console.WriteLine($"\nФИО: {name} \n1-я Оценка - {grade1}\n2-я Оценка - {grade2}");
        }
       
    }
    
    
}
