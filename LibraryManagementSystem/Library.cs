using System;
using System.Collections.Generic;
using System.Linq;
using LibManagement;
public class Library
{
    public List<User> Users = new List<User>();
    public List<Book> Books = new List<Book>();
 
    public delegate void BookUnavailable(Book book);
    public event BookUnavailable BookUnavailableEvent;
 
    public delegate void BorrowLimitReached(User user);
    public event BorrowLimitReached BorrowLimitReachedEvent;
 
    public void AddUser(User user)
    {  
        Users.Add(user);
    }
    public void AddBook(Book book)
    {
        Books.Add(book);
    }
    public void BorrowBook(int userId, int bookId)
    {
        var user = Users.FirstOrDefault(u => u.Id == userId);
        var book = Books.FirstOrDefault(b => b.BookId == bookId);
 
        if (user == null || book == null)
            throw new Exception("User or Book not found.");
 
        try
        {
            user.BorrowBook(book);
 
            Console.WriteLine($"{book.Title} has borrowed by {user.Name}");
 
            if (!book.IsAvailable)
                BookUnavailableEvent?.Invoke(book);
           
           
        }
        catch (LimitReachedException ex)
        {
            BorrowLimitReachedEvent?.Invoke(user);
            Console.WriteLine($"{ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{ex.Message}");
        }
    }
 
    public void ReturnBook(int userId, int bookId)
    {
        var user = Users.FirstOrDefault(u => u.Id == userId);
        var book = Books.FirstOrDefault(b => b.BookId == bookId);
 
        if (user == null || book == null) throw new Exception("User or Book not found.");
 
        try
        {
            user.ReturnBook(book);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{ex.Message}");
        }
    }
 
    public void ListAvailableBooks()
    {
        var available = Books.Where(b => b.IsAvailable);
        if (!available.Any())
            Console.WriteLine("No books are available");
           
        foreach (var b in available)
            Console.WriteLine($"{b.Title} by {b.Author}");
 
       
 
    }
 
    public void ListBorrowedBooks()
    {
        var borrowed = Books.Where(b => !b.IsAvailable);
        foreach (var b in borrowed)
            Console.WriteLine($"{b.Title} borrowed by {b.BorrowedBy.Name}");
    }
 
    public void GetBorrowedBooksByUser(int userId)
    {
        var user = Users.FirstOrDefault(u => u.Id == userId);
        if (user == null) return;
 
        foreach (var b in user.BorrowedBooks)
            Console.WriteLine($"{b.Title} by {b.Author}");
    }
 
    public void GroupBooksByAuthor()
    {
        var groups = Books.GroupBy(b => b.Author);
        foreach (var group in groups)
        {
            Console.WriteLine($"Author: {group.Key}");
            foreach (var book in group)
                Console.WriteLine($" - {book.Title}");
        }
    }
 
    public void Report()
    {
        Console.WriteLine($"Total Books: {Books.Count}");
        Console.WriteLine($"Borrowed Books: {Books.Count(b => !b.IsAvailable)}");
        Console.WriteLine($"Available Books: {Books.Count(b => b.IsAvailable)}");
 
        var topUsers = Users.OrderByDescending(u => u.BorrowedBooks.Count).Take(3);
        Console.WriteLine("Top 3 Users by Borrow Count:");
        foreach (var u in topUsers)
            Console.WriteLine($" - {u.Name}: {u.BorrowedBooks.Count} books");
    }
 
    public void FilterBooks(string keyword)
    {
        var filtered = Books.Where(b => b.Title.Contains(keyword));
        foreach (var b in filtered)
            Console.WriteLine($"{b.Title} by {b.Author}");
    }
}
 