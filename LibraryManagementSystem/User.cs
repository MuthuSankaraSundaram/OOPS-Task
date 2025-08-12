namespace LibManagement
{
    public abstract class User
    {
        public int Id;
        public string Name;
        public List<Book> BorrowedBooks = new List<Book>();
 
        public abstract void BorrowBook(Book book);
        public abstract void ReturnBook(Book book);
    }
 
    public class Student : User
    {
        private const int BorrowLimit = 3;
 
        public override void BorrowBook(Book book)
        {
            if (BorrowedBooks.Count >= BorrowLimit)
                throw new LimitReachedException($"{Name} has reached the borrow limit of {BorrowLimit} books.");
 
            if (book == null)
                throw new ArgumentNullException(nameof(book), "Book cannot be null.");
 
            if (!book.IsAvailable)
                throw new Exception($"Book '{book.Title}' is already borrowed.");
 
            book.Borrow(this);
            BorrowedBooks.Add(book);
        }
 
        public override void ReturnBook(Book book)
        {  
             if (book == null)
                throw new ArgumentNullException(nameof(book), "Book cannot be null.");
 
            if (!BorrowedBooks.Contains(book))
                throw new Exception($"{Name} cannot return a book they didn't borrow.");
 
            book.Return();
            BorrowedBooks.Remove(book);
        }
    }
 
    public class Faculty : User
{
    private const int BorrowLimit = 5;
 
    public override void BorrowBook(Book book)
    {
        if (BorrowedBooks.Count >= BorrowLimit)
                throw new LimitReachedException($"{Name} has reached the borrow limit of {BorrowLimit} books.");
 
        if (book == null)
                throw new ArgumentNullException(nameof(book), "Book cannot be null.");
 
        if (!book.IsAvailable)
                throw new Exception($"Book '{book.Title}' is already borrowed.");
 
        book.Borrow(this);
        BorrowedBooks.Add(book);
    }
 
    public override void ReturnBook(Book book)
    {
        if (book == null)
                throw new ArgumentNullException(nameof(book), "Book cannot be null.");
 
        if (!BorrowedBooks.Contains(book))
                throw new Exception($"{Name} cannot return a book they didn't borrow.");
 
       
        book.Return();
        BorrowedBooks.Remove(book);
    }
}
 
}