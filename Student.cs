using System;

namespace GradeSystem
{
    // Abstract Class (Abstraction)
    public abstract class Person
    {
        private string name;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public Person(string name)
        {
            this.name = name;
        }

        public abstract void ShowInfo();
    }

    // Student inherits from Person (Inheritance)
    public class Student : Person
    {
        private string studentID;
        private double score;
        private string grade;

        public string StudentID
        {
            get { return studentID; }
            set { studentID = value; }
        }

        public double Score
        {
            get { return score; }
            set { score = value; }
        }

        public string Grade
        {
            get { return grade; }
            set { grade = value; }
        }

        public Student(string id, string name, double score) : base(name)
        {
            studentID = id;
            this.score = score;

            Grade g = new Grade();
            grade = g.CalculateGrade(score);
        }

        // Override method (Polymorphism)
        public override void ShowInfo()
        {
            Console.WriteLine(studentID + " " + Name + " Score: " + score + " Grade: " + grade);
        }
    }
}
