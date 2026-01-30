using System;

namespace StudentManagement
{
    class Course
    {
        private string name;
        private string instructor;

        public Course(string name, string instructor)
        {
            this.name = name;
            this.instructor = instructor;
        }

       
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Instructor
        {
            get { return instructor; }
            set { instructor = value; }
        }

       
        public void DisplayDetails()
        {
            Console.WriteLine($"Course: {name}, Instructor: {instructor}");
        }
    }
}
