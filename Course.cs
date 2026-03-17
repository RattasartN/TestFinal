using System;
using System.Collections.Generic;
using System.Linq;

namespace GradeSystem
{
    public class Course
    {
        private string courseID;
        private string courseName;

        private List<Student> students = new List<Student>();

        public string CourseID
        {
            get { return courseID; }
            set { courseID = value; }
        }

        public string CourseName
        {
            get { return courseName; }
            set { courseName = value; }
        }

        public Course(string id, string name)
        {
            courseID = id;
            courseName = name;
        }

        public void AddStudent(Student s)
        {
            students.Add(s);
        }

        public void ShowStudents()
        {
            Console.WriteLine("\nStudent List");

            foreach (Student s in students)
            {
                s.ShowInfo();
            }
        }

        public void ShowHighest()
        {
            var max = students.OrderByDescending(s => s.Score).First();
            Console.WriteLine("\nHighest Score:");
            max.ShowInfo();
        }

        public void ShowLowest()
        {
            var min = students.OrderBy(s => s.Score).First();
            Console.WriteLine("\nLowest Score:");
            min.ShowInfo();
        }

        public void ShowAverage()
        {
            double avg = students.Average(s => s.Score);
            Console.WriteLine("\nAverage Score: " + avg);
        }
    }
}