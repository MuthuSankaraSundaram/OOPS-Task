namespace StudentMangementSystem.Exceptions
{
    public class InvalidStudentException : Exception
    {
        public InvalidStudentException(string name) : base(name) {
            
        }
    }
}