using BookLibrary.Models;

namespace BookLibrary.Services;

public class BookService
{
    private readonly List<Book> _books = new();
    private int _nextId = 1;

    public IEnumerable<Book> GetAllBooks() => _books;

    public void AddBook(Book book)
    {
        book.Id = _nextId++;
        _books.Add(book);
    }
}