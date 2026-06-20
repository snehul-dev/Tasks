using ArithameticOperation;

class Progress
{
    public static void Main()
    {
        ShowMessage sm = Console.WriteLine;
       
        StudentManager SManager = new StudentManager(sm);
        SManager.AddStudent(new Student
        {
            Id = 1,
            Name = "snehul",
            Age = 24,
            CourseId = 101
        }
        );
        SManager.AddStudent(new Student
        {
            Id = 2,
            Name = "Shekin",
            Age = 25,
            CourseId = 201
        }
   );


        SManager.UpdateStudent(1, "snehul vv", 24);
        
    
        SManager.ListStudents();
        CourseManager cManager = new CourseManager();
  

        cManager.AddCourse(new Course
        {
            CourseName = ".NET",
            CourseId = 101
        });


    }
}