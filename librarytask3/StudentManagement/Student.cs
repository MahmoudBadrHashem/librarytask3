using System;
using System.Collections.Generic;

namespace StudentManagement
{
    class Student
    {
        private string name;
        private int id;
        private List<string> courses;

        // Constructor
        public Student(string name, int id)
        {
            this.name = name;
            this.id = id;
            this.courses = new List<string>();
        }

        // Copy Constructor with empty courses list
        public Student(Student other)
        {
            this.name = other.name;
            this.id = other.id;
            this.courses = new List<string>(); // empty list
        }

        // Properties
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int ID
        {
            get { return id; }
            set { id = value; }
        }

        public List<string> Courses
        {
            get { return courses; }
        }

      
        public void EnrollCourse(string courseName)
        {
            if (!courses.Contains(courseName))
            {
                courses.Add(courseName);
                Console.WriteLine($"{name} enrolled in course '{courseName}'.");
            }
            else
            {
                Console.WriteLine($"{name} is already enrolled in '{courseName}'.");
            }
        }

       
        public void DisplayDetails()
        {
            Console.WriteLine($"Name: {name}, ID: {id}");
            if (courses.Count > 0)
            {
                Console.WriteLine("Courses Enrolled: " + string.Join(", ", courses));
            }
            else
            {
                Console.WriteLine("Courses Enrolled: None");
            }
        }
    }
}
