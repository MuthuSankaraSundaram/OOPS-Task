using StudentMangementSystem.Exceptions;
using StudentMangementSystem.Models;

namespace StudentMangementSystem.Services
{
    public delegate void MyDelegate();
    public class StudentManager
    {
        public event MyDelegate StudentLimitReached;// Event can't be declare outside of class, struct, interface 
                                                    //notify that the student limit reached using event
                                                    //public event Action StudentLimitReached;//Ithuvanthu builtin delegate
        public void StudentLimitReachedNotification()
        {
            Console.WriteLine("Student Limit have been reached.");
        }
        private List<Student> listOfStudents = new List<Student>();

        //1. Add Student Logic 
        public void AddStudent(Student student)
        {
            if (student.StudentAge < 0 || student.StudentAge > 110)
                throw new InvalidStudentException("Age Cannot be greater than 0 or 110 \nPlease Enter Valid Age");
            if (student.StudentMarks > 100 || student.StudentMarks < 0)
                throw new InvalidStudentException("Enter the Marks been 1 to 100...");
            if (listOfStudents.Any(s => s.StudentId == student.StudentId))
                throw new InvalidStudentException($"Student ID {student.StudentId} already exists. Please use a unique ID.");

            if (listOfStudents.Count > 5)
            {
                Console.WriteLine("Event Triggered");
                StudentLimitReached?.Invoke();
            }

            //muthu try///////////////////////////////////////////////////////////////////////try
            listOfStudents.Add(student);
        }

        //2. Update Student
        public void UpdateStudent(int id)
        {
            var student = listOfStudents.FirstOrDefault(check => check.StudentId == id);

            //if my student not found means 
            if (student == null)
                throw new Exception("Student Not Found...");

            Console.Write("Enter the New Student Name : ");
            string newStudentName = Console.ReadLine();
            Console.Write("Enter the New Student Age : ");
            int newStudentAge = int.Parse(Console.ReadLine());
            //If we want to update particular fields means we can use like this
            student.StudentName = newStudentName;
            student.StudentAge = newStudentAge;
        }

        //3. Delete Student
        public void DeleteStudent(int id)
        {
            var student = listOfStudents.FirstOrDefault(check => check.StudentId == id);


            if (student == null)
                throw new Exception("Student Not Found");

            listOfStudents.Remove(student);
            Console.WriteLine("Student Record Deleted Successfully.....");
        }

        //4. Printing all Students
        public void ListAllStudents()
        {
            if (listOfStudents.Count == 0)
                throw new Exception("No Student Records where Added. Please Add...\n");
            else
            {

                foreach (var i in listOfStudents)
                {
                    Console.WriteLine($"Student Id : {i.StudentId}");
                    Console.WriteLine($"Student Name : {i.StudentName}");
                    Console.WriteLine($"Student Age : {i.StudentAge}");
                    Console.WriteLine($"Student Department : {i.StudentDepartment}");
                    Console.WriteLine($"Student Marks : {i.StudentMarks}");
                    Console.WriteLine($"Student Level : {i.StudentLevel}");
                    Console.WriteLine($"Student Address : {i.StudentAddress.Street} - Pincode : {i.StudentAddress.PinCode}");
                }
            }
        }


        //5. Grouping Student using Departments 
        public void GroupingStudent()
        {
            if (listOfStudents.Count == 0)
                throw new Exception("Please Add Student Datas to Group Them...\n");

            else
            {

                var groupStudentByLinq = listOfStudents.GroupBy(g => g.StudentDepartment);
                foreach (var group in groupStudentByLinq)
                {
                    Console.WriteLine("Group : " + group.Key);
                    foreach (var item in group)
                    {
                        Console.WriteLine(item.StudentId + " - " + item.StudentName + " - " + item.StudentDepartment);
                    }
                }
            }
        }

        //6.Need to return student Details with Highest Marks
        public void StudentListBasedOnMarksOrder()
        {
            var topStudent = listOfStudents.OrderByDescending(o => o.StudentMarks).FirstOrDefault();
            if (topStudent != null)
            {
                Console.WriteLine("Student Name : " + topStudent.StudentName + " | Student Mark : " + topStudent.StudentMarks);
            }
            else
            {
                Console.WriteLine("No students available");
            }
        }

        //7.Get total students and average Marks
        public (int totalStudents, double averageMarks) GetSummary()
        {
            int totalCountOfStudents = listOfStudents.Count;
            double averageMarks = listOfStudents.Average(a => a.StudentMarks);
            return (totalCountOfStudents, averageMarks);
        }
    }
}