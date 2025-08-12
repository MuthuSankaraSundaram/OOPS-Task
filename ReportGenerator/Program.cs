public class Program
{
    public static async Task Main(string[] args)
    {
        Console.WriteLine("Student Data Loading, Please Wait.....");

        //creating object for StudentDetailsLoading 
        StudentDetailsLoading studentDetailsLoadingObject = new StudentDetailsLoading();
        List<Student> students = await studentDetailsLoadingObject.LoadStudentDataAsync("students.txt");

        Console.WriteLine("Generating Reports...");
        int successfullReports = 0;
        int failedReports = 0;


        var tasks = new List<Task>();

        foreach (var student in students)
        {
            var task = ProcessStudentAsync(student);
            tasks.Add(task);
        }

        // Wait for all students to finish processing
        await Task.WhenAll(tasks);

        Console.WriteLine("\nAll reports completed.\n");
        Console.WriteLine("Report Summary:");
        Console.WriteLine($"- Total Students: {students.Count}");
        Console.WriteLine($"- Successful Reports: {successfullReports}");
        Console.WriteLine($"- Failed Reports: {failedReports}");

        // Local function to process one student
        async Task ProcessStudentAsync(Student student)
        {
            try
            {
                await ReportGeneration.GenerateReportAsync(student);
                successfullReports++;
                await ReportGeneration.SendNotificationAsync(student);
            }
            catch (Exception)
            {
                failedReports++;
                Console.WriteLine($"[{student.StudentName}] Report generation failed.");
            }
        }

    }
}