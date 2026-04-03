using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment4_CSharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // --------------------------------------------------
            // STEP 1: Create Course 1 and its students
            // --------------------------------------------------
            Course course1 = new Course();
            course1.CourseID = 1;
            course1.Code = "CMSK154";
            course1.Name = "C# Fundamentals";

            // Create student 1
            Student student1 = new Student();
            student1.StudentId = 1;
            student1.FirstName = "John";
            student1.LastName = "Jones";

            // Create student 2
            Student student2 = new Student();
            student2.StudentId = 2;
            student2.FirstName = "Karen";
            student2.LastName = "Knight";

            // Create student 3
            Student student3 = new Student();
            student3.StudentId = 3;
            student3.FirstName = "Susan";
            student3.LastName = "Steavens";

            // Add all 3 students to course 1
            course1.Students = new List<Student>();
            course1.Students.Add(student1);
            course1.Students.Add(student2);
            course1.Students.Add(student3);

            // --------------------------------------------------
            // STEP 2: Create Course 2 and its students
            // --------------------------------------------------
            Course course2 = new Course();
            course2.CourseID = 2;
            course2.Code = "CMSK152";
            course2.Name = "JavaScript Fundamentals";

            // Create student 4
            Student student4 = new Student();
            student4.StudentId = 4;
            student4.FirstName = "Allan";
            student4.LastName = "Anderson";

            // Create student 5
            Student student5 = new Student();
            student5.StudentId = 5;
            student5.FirstName = "Gerry";
            student5.LastName = "Garvis";

            // Add both students to course 2
            course2.Students = new List<Student>();
            course2.Students.Add(student4);
            course2.Students.Add(student5);

            // --------------------------------------------------
            // STEP 3: Create master course list and add courses
            // --------------------------------------------------
            List<Course> courseList = new List<Course>();
            courseList.Add(course1);
            courseList.Add(course2);

            // --------------------------------------------------
            // STEP 4: Print the output
            // --------------------------------------------------
            Console.WriteLine("Course List");
            Console.WriteLine("--------------------------------------------------");

            // Outer loop: goes through each course one by one
            foreach (Course course in courseList)
            {
                // Print course details
                Console.WriteLine("{0}   {1}   {2}", course.CourseID, course.Code, course.Name);

                // Inner loop: goes through each student in that course
                foreach (Student student in course.Students)
                {
                    // Print student details indented under the course
                    Console.WriteLine("      {0}   {1} {2}", student.StudentId, student.FirstName, student.LastName);
                }
            }
        }
    }
}
