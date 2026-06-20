using System;
using System.Collections.Generic;
using System.Text;

namespace ArithameticOperation
{
    internal class CourseManager
    {

      private List<Course> courses = new List<Course>();
        public void AddCourse(Course course)
        {
            courses.Add(course);
         
        }

        public void ListCourse()
        {
            foreach(var c in courses)
            {
                Console.WriteLine(c.CourseName);
            }
        }
        
    }
}
