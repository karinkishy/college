using LibraryManagement.Data;
using LibraryManagement.Models;
using LibraryManagement.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace LibraryManagement.Controllers;
public class BooksController(LibraryDbContext db, LibraryService library) : Controller
{
    public async Task<IActionResult> Index(string? query, string mode = "title") { List<Book> books = string.IsNullOrWhiteSpace(query) ? await db.Books.Include(b => b.Reader).OrderBy(b => b.Title).ToListAsync() : mode == "year" && int.TryParse(query, out var year) ? await library.SearchBook(year) : mode == "author" ? await library.SearchBook(query, true) : await library.SearchBook(query); return View(books); }
    public IActionResult Create() => View(new Book());
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Create(Book book) { if (!ModelState.IsValid) return View(book); await library.AddBook(book.Title, book.Author, book.Year); TempData["Message"] = "Книга добавлена."; return RedirectToAction(nameof(Index)); }
    public async Task<IActionResult> Borrow(int id) { var book = await library.FindBook(id); if (book is null) return NotFound(); return View(new BorrowViewModel { BookId = id, Book = book, Readers = await db.Readers.OrderBy(r => r.FirstName).ToListAsync() }); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Borrow(BorrowViewModel model) { var result = await library.BorrowBook(model.BookId, model.ReaderId); TempData["Message"] = result.Message; return RedirectToAction(nameof(Index)); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Return(int id) { var result = await library.ReturnBook(id); TempData["Message"] = result.Message; return RedirectToAction(nameof(Index)); }
}
