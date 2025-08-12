public class ReportGeneration
{
    public static async Task GenerateReportAsync(Student student)
    {
        Console.WriteLine($"{student.StudentName} report generation started.");
        await Task.Delay(1500);

        if (student.StudentName=="Karan")
        {
            throw new Exception("Report generation failed.");
        }
        Console.WriteLine($"[{student.StudentName}] Report generated.");
    }

    public static async Task SendNotificationAsync(Student student)
    {
        await Task.Delay(1500); 
        Console.WriteLine($"[{student.StudentName}] Notification sent.");
    }
}