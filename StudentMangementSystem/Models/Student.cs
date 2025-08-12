namespace StudentMangementSystem.Models
{
    public class Student
    {
        public int StudentId { get; set; }//C# will create a private field and public get set for each property
        public  string StudentName { get; set; }
        public int StudentAge{ get; set; }
        public  string StudentDepartment { get; set; }
        public double StudentMarks{ get; set; }
        public Level StudentLevel { get; set; }
        public Address StudentAddress{ get; set; }

    }
}