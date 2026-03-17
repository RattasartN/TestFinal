using System;

namespace GradeSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Course course = new Course("CS101", "Programming");

            while (true)
            {
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Show All Students");
                Console.WriteLine("3. Show Highest Score");
                Console.WriteLine("4. Show Lowest Score");
                Console.WriteLine("5. Show Average Score");
                Console.WriteLine("6. Exit");

                Console.Write("Select Menu: ");
                int choice = int.Parse(Console.ReadLine());

                if (choice == 1)
                {
                    Console.Write("Student ID: ");
                    string id = Console.ReadLine();

                    Console.Write("Name: ");
                    string name = Console.ReadLine();

                    Console.Write("Score: ");
                    double score = double.Parse(Console.ReadLine());

                    Student s = new Student(id, name, score);
                    course.AddStudent(s);
                }
                else if (choice == 2)
                {
                    course.ShowStudents();
                }
                else if (choice == 3)
                {
                    course.ShowHighest();
                }
                else if (choice == 4)
                {
                    course.ShowLowest();
                }
                else if (choice == 5)
                {
                    course.ShowAverage();
                }
                else if (choice == 6)
                {
                    break;
                }
            }
        }
    }
}