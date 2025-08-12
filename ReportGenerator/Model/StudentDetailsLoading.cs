public class StudentDetailsLoading
{
    public async Task<List<Student>> LoadStudentDataAsync(string filePath)//return type(why because we are returing multiple student objects)
    {
        List<Student> listOfStudents = new List<Student>();
        string[] everyLinesInTextFile = await File.ReadAllLinesAsync(filePath);

        foreach (var line in everyLinesInTextFile)
        {
            string[] parts = line.Split(',');
            if (parts.Length == 3)
            {
                int id = int.Parse(parts[0]);
                string name = parts[1];
                string department = parts[2];

                listOfStudents.Add(new Student
                {
                    StudentId = id,
                    StudentName = name.Trim(),
                    StudentDepartment = department.Trim()
                });
            }
        }
        return listOfStudents;
    }
}