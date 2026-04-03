using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment4_CSharp
{
    // This class is a blueprint for a Course
    // It holds 4 pieces of information about each course

    internal class Course
    {
        // Property 1: A number to identify the course
        public int CourseID { get; set; }

        // Property 2: The short code of the course (e.g. CMSK154)
        public string Code { get; set; }

        // Property 3: The full name of the course
        public string Name { get; set; }

        // Property 4: A list of students enrolled in this course
        // List<Student> means it can hold multiple Student objects
        public List<Student> Students { get; set; }
    }
}
