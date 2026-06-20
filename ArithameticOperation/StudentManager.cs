using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
public delegate void  ShowMessage(string message);

namespace ArithameticOperation
{
    internal class StudentManager
    {

        private List<Student> students = new List<Student>();

        public ShowMessage showmsg;
        public StudentManager(ShowMessage Fnmsg)
        {
            showmsg = Fnmsg;

        }
        public void AddStudent(Student student)
        {
            students.Add(student);
            showmsg?.Invoke("Added student");
        }
        public void ListStudents()
        {
            foreach(var s in students)
            {
                Console.WriteLine($"{s.Id} {s.Name} {s.Age} {s.CourseId} ");
            }
        }

        public void UpdateStudent(int id ,string name , int age)
        {
            foreach(var student in students)
            {
                if(student.Id == id)
                {
                    student.Name = name;
                    student.Age = age;
                    showmsg?.Invoke("Student is Updated");
                    break;
                }
                
            }
           
        }
        public void DeleteStudent(int id)
        {
            var filterd = students.FirstOrDefault(st => st.Id == id);
            if(filterd != null)
            {
                students.Remove(filterd);
                showmsg?.Invoke("Student is Deleted");
                       
            }

        }
        public void AboveEighteen(int id)
        {
            var student = students.Where(sd => sd.Age >= id);
            foreach(var st in students)
            {
                Console.WriteLine(st.Name);
            }
        }
        public void StudentsPerCourse(int id )
        {
            var StudentByCourse = students.Where(st => st.CourseId == id);

            foreach(var st in StudentByCourse)
            {
                Console.WriteLine(st.Name);
            }
    }
}
}
