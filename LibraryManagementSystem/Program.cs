using System;
using LibManagement;
 
class Program
{
    static void BookUnavailable(Book book)
    {
        Console.WriteLine($"[EVENT] The book '{book.Title}' is now unavailable.");
    }
 
    static void BorrowLimitReached(User user)
    {
        Console.WriteLine($"[EVENT] {user.Name} has reached their borrowing limit.");
    }
    static void Main()
    {
   
        var library = new Library();
 
        library.BookUnavailableEvent += (book)=>Console.WriteLine($"{book.Title} is unavailable.");
        library.BorrowLimitReachedEvent += (user)=>Console.WriteLine($"{user.Name} reached borrow limit.");
 
 
        library.AddUser(new Student { Id = 1, Name = "Akash" });
        library.AddUser(new Faculty { Id = 2, Name = "Sudarsan" });
 
        library.AddBook(new Book { BookId = 101, Title = "c# Fundamentals", Author = "Muthu" });
        library.AddBook(new Book { BookId = 102, Title = "ASP .NET MVC 8", Author = "Prabha" });
        library.AddBook(new Book { BookId = 103, Title = "Angular Js", Author = "Kokila" });
        library.AddBook(new Book { BookId = 104, Title = "Java", Author = "Ravi" });
        library.AddBook(new Book { BookId = 105, Title = "OOPs", Author = "Bharani" });
        library.AddBook(new Book { BookId = 106, Title = "DBMS", Author = "Sam" });
 
 
        while (true)
        {
            Console.WriteLine("\n1. Borrow Book\n2. Return Book\n3. List Available Books\n4. List Borrowed Books\n5. User Borrowed Books\n6. Group Books by Author\n7. Filter Books\n8. Report\n0. Exit");
            Console.Write("Choose: ");
            int choice = int.Parse(Console.ReadLine());
 
            switch (choice)
            {
                case 1:
                    Console.Write("User ID: "); int uid = int.Parse(Console.ReadLine());
                    Console.Write("Book ID: "); int bid = int.Parse(Console.ReadLine());
                    library.BorrowBook(uid, bid);
                    break;
                case 2:
                    Console.Write("User ID: "); uid = int.Parse(Console.ReadLine());
                    Console.Write("Book ID: "); bid = int.Parse(Console.ReadLine());
                    library.ReturnBook(uid, bid);
                    break;
                case 3:
                    library.ListAvailableBooks();
                    break;
                case 4:
                    library.ListBorrowedBooks(); break;
                case 5:
                    Console.Write("User ID: "); uid = int.Parse(Console.ReadLine());
                    library.GetBorrowedBooksByUser(uid); break;
                case 6:
                    library.GroupBooksByAuthor(); break;
                case 7:
                    Console.Write("Keyword: "); string kw = Console.ReadLine();
                    library.FilterBooks(kw); break;
                case 8:
                    library.Report(); break;
                case 0:
                    return;
                default:
                    Console.WriteLine("Invalid choice."); break;
            }
        }
    }
}
 
 