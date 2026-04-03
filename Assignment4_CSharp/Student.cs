using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment4_CSharp
{
    // This class is a blueprint for a Student
    // It holds 3 pieces of information about each student

    internal class Student
    {
       
        
        
            // Property 1: A number to identify the student
            public int StudentId { get; set; }

            // Property 2: Student's first name
            public string FirstName { get; set; }

            // Property 3: Student's last name
            public string LastName { get; set; }
    }

}