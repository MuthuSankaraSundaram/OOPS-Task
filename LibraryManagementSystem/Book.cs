namespace LibManagement
{
    public class Book
    {
        public int BookId;
        public string Title;
        public string Author;
        private bool isAvailable = true;
        public User BorrowedBy;
 
        public bool IsAvailable
        {
            get { return isAvailable; }
        }
 
        public void Borrow(User user)
        {
            if (!isAvailable)
                throw new Exception("Book is not available.");
 
            if (user == null)
                throw new ArgumentNullException(nameof(user), "User cannot be null.");
 
 
            isAvailable = false;
            BorrowedBy = user;
        }
 
        public void Return()
        {
            isAvailable = true;
            BorrowedBy = null;
        }
    }
 
    public class LimitReachedException : Exception
{
        public LimitReachedException(string message) : base(message)
        {
           
        }
}
 
}