using System;
using StudentMangementSystem.Exceptions;
using StudentMangementSystem.Models;
using StudentMangementSystem.Services;

class Program
{
    //For adding Student im just created a method and while calling this i can get id, name, department from user
    public static Student EnteringInputStudent()
    {

        Student studentObject = new Student();


        Console.WriteLine("Enter the Student ID: ");
        studentObject.StudentId = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter the Student Name: ");
        studentObject.StudentName = Console.ReadLine();
        Console.WriteLine("Enter the Student Department: ");
        studentObject.StudentDepartment = Console.ReadLine();
        Console.WriteLine("Enter the Student Age: ");
        studentObject.StudentAge = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter the Student Marks: ");
        studentObject.StudentMarks = int.Parse(Console.ReadLine());

        Console.Write("Enter the Student Level (UG, PG, Diploma): ");
        string levelInput = Console.ReadLine();
        studentObject.StudentLevel = (Level)Enum.Parse(typeof(Level), levelInput, ignoreCase: true);

        Address address = new Address();

        Console.Write("Enter the Street: ");
        address.Street = Console.ReadLine();

        Console.Write("Enter the City: ");
        address.City = Console.ReadLine();

        Console.Write("Enter the Pincode: ");
        address.PinCode = int.Parse(Console.ReadLine());

        studentObject.StudentAddress = address;

        return studentObject;

    }
    public static void Main(string[] args)
    {
        //for accessing the operations i have created objects
        StudentManager studentManagerObject = new StudentManager();
        studentManagerObject.StudentLimitReached += studentManagerObject.StudentLimitReachedNotification;

        while (true)
        {
            Console.WriteLine("Student Mangement System");
            Console.WriteLine("1. Add Student: ");
            Console.WriteLine("2. Update Student: ");
            Console.WriteLine("3. Delete Student: ");
            Console.WriteLine("4. Display All Students : ");
            Console.WriteLine("5. Group By Departments : ");
            Console.WriteLine("6. Top Scorer : ");
            Console.WriteLine("7. Summary Details : ");
            Console.WriteLine("Press 8 to Exit : ");
            Console.Write("\nEnter Your Choice: ");
            try
            {
                int userChoice = int.Parse(Console.ReadLine());

                switch (userChoice)
                {
                    case 1:
                        Student oneStudent = EnteringInputStudent();
                        studentManagerObject.AddStudent(oneStudent);
                        Console.WriteLine("User Record Added Successfully...");
                        // break;//goes to the next line(after the switch if anything console is written it will print)
                        break;//it will execute the program immediately 
                    case 2:
                        Console.Write("Enter the Id which should need to be update : ");
                        int userInputId = int.Parse(Console.ReadLine());
                        studentManagerObject.UpdateStudent(userInputId);
                        Console.WriteLine("Student Record Updated Successfully...");
                        break;
                    case 3:
                        Console.Write("Enter the Id for Deleting the Student: ");
                        int userDeleteInputId = int.Parse(Console.ReadLine());
                        studentManagerObject.DeleteStudent(userDeleteInputId);
                        Console.WriteLine("User Record Deleted Successfully...");
                        break;
                    case 4:
                        studentManagerObject.ListAllStudents();
                        break;
                    case 5:
                        studentManagerObject.GroupingStudent();
                        break;
                    case 6:
                        studentManagerObject.StudentListBasedOnMarksOrder();
                        break;
                    case 7:
                        var summary = studentManagerObject.GetSummary();
                        Console.WriteLine($"Total Students: {summary.totalStudents}");
                        Console.WriteLine($"Average Marks: {summary.averageMarks}");
                        break;
                    case 8:
                        Console.WriteLine("Exit Program.");
                        return;
                    default:
                        Console.WriteLine("Invalid Option...");
                        break;
                }
            }
            catch (InvalidStudentException e)//we should use our exception before the Exception it is exception order
            {
                Console.WriteLine("Error : " + e.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine("Error : " + e.Message);
            }
            finally
            {
                Console.WriteLine("Student Mangement System Program Completed!!!\n\n");
            }
        }
    }
}