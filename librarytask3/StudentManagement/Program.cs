using System;

namespace StudentManagement
{
    class Program
    {
        static void Main(string[] args)
        {
            School school = new School();

            while (true)
            {
                Console.WriteLine("\n--- Student Management System ---");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Add Course");
                Console.WriteLine("3. Enroll Student in Course");
                Console.WriteLine("4. Display All Students");
                Console.WriteLine("5. Display All Courses");
                Console.WriteLine("6. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter Student Name: ");
                        string name = Console.ReadLine();
                        Console.Write("Enter Student ID: ");
                        int id = int.Parse(Console.ReadLine());
                        school.AddStudent(new Student(name, id));
                        break;

                    case "2":
                        Console.Write("Enter Course Name: ");
                        string courseName = Console.ReadLine();
                        Console.Write("Enter Instructor Name: ");
                        string instructor = Console.ReadLine();
                        school.AddCourse(new Course(courseName, instructor));
                        break;

                    case "3":
                        Console.Write("Enter Student ID: ");
                        int studentID = int.Parse(Console.ReadLine());
                        Console.Write("Enter Course Name: ");
                        string enrollCourse = Console.ReadLine();
                        school.EnrollStudentInCourse(studentID, enrollCourse);
                        break;

                    case "4":
                        school.DisplayAllStudents();
                        break;

                    case "5":
                        school.DisplayAllCourses();
                        break;

                    case "6":
                        Console.WriteLine("Exiting program...");
                        return;

                    default:
                        Console.WriteLine("Invalid option. Try again.");
                        break;
                }
            }
        }
    }
}
