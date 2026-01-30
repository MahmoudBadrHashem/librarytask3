
namespace StudentManagement
{
    class School
    {
        private List<Student> students;
        private List<Course> courses;

        public School()
        {
            students = new List<Student>();
            courses = new List<Course>();
        }

        public void AddStudent(Student student)
        {
            students.Add(student);
            Console.WriteLine($"Student '{student.Name}' added successfully.");
        }

        public void AddCourse(Course course)
        {
            courses.Add(course);
            Console.WriteLine($"Course '{course.Name}' added successfully.");
        }

        public void EnrollStudentInCourse(int studentID, string courseName)
        {
            Student student = students.FirstOrDefault(s => s.ID == studentID);
            Course course = courses.FirstOrDefault(c => c.Name.Equals(courseName, StringComparison.OrdinalIgnoreCase));

            if (student == null)
            {
                Console.WriteLine($"Student with ID {studentID} not found.");
                return;
            }

            if (course == null)
            {
                Console.WriteLine($"Course '{courseName}' not found.");
                return;
            }

            student.EnrollCourse(courseName);
        }

        public void DisplayAllStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students available.");
                return;
            }

            foreach (Student student in students)
            {
                student.DisplayDetails();
                Console.WriteLine("------------------------");
            }
        }

        public void DisplayAllCourses()
        {
            if (courses.Count == 0)
            {
                Console.WriteLine("No courses available.");
                return;
            }

            foreach (Course course in courses)
            {
                course.DisplayDetails();
            }
        }
    }
}
