using Microsoft.AspNetCore.Mvc;
using BookLibrary.Models;
using BookLibrary.Services;

namespace BookLibrary.Controllers;

public class BookController : Controller
{
    private readonly BookService _bookService;

    public BookController(BookService bookService)
    {
        _bookService = bookService;
    }

    public IActionResult Index()
    {
        var books = _bookService.GetAllBooks();
        return View(books);
    }

    [HttpGet]
    public IActionResult Add() => View();

    [HttpPost]
    public IActionResult Add(BookViewModel model)
    {
        if (ModelState.IsValid)
        {
            var newBook = new Book
            {
                Title = model.Title,
                Author = model.Author,
                Genre = model.Genre,
                Year = model.Year
            };
            _bookService.AddBook(newBook);
            return RedirectToAction("Index");
        }
        return View(model);
    }
}


