using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;
namespace LibraryManagement.Services;
public class LibraryService(LibraryDbContext db)
{
    private const decimal FinePerDay = 100m; private const int LoanPeriodDays = 14;
    public static int TotalBooks { get; private set; }
    public string ShowWelcomeMessage() => "Добро пожаловать в библиотеку!";
    public static string ShowLibraryName() => "Библиотека знаний";
    public async Task AddBook(string title, string author, int year) { db.Books.Add(new Book(title, author, year)); TotalBooks++; await db.SaveChangesAsync(); }
    public Task<int> GetBookCount() => db.Books.CountAsync();
    public Task<int> GetAvailableBooks() => db.Books.CountAsync(book => !book.IsBorrowed);
    public int CalculateBookAge(int year) => Math.Max(0, DateTime.Today.Year - year);
    public Task<Book?> FindBook(string title) => db.Books.FirstOrDefaultAsync(book => book.Title == title);
    public Task<Book?> FindBook(int id) => db.Books.Include(book => book.Reader).FirstOrDefaultAsync(book => book.Id == id);
    public Task<List<Book>> SearchBook(string title) => db.Books.Where(book => book.Title.Contains(title)).ToListAsync();
    public Task<List<Book>> SearchBook(string author, bool byAuthor) => db.Books.Where(book => book.Author.Contains(author)).ToListAsync();
    public Task<List<Book>> SearchBook(int year) => db.Books.Where(book => book.Year == year).ToListAsync();
    public async Task AddReader(string firstName) { db.Readers.Add(new Reader { FirstName = firstName }); await db.SaveChangesAsync(); }
    public async Task AddReader(string firstName, string lastName) { db.Readers.Add(new Reader { FirstName = firstName, LastName = lastName }); await db.SaveChangesAsync(); }
    public async Task AddReader(string firstName, string phone, bool hasPhone) { db.Readers.Add(new Reader { FirstName = firstName, Phone = phone }); await db.SaveChangesAsync(); }
    public Task<bool> IsReaderRegistered(string name) => db.Readers.AnyAsync(r => r.FirstName == name || (r.FirstName + " " + r.LastName) == name);
    public static decimal CalculateFine(int overdueDays) => Math.Max(0, overdueDays) * FinePerDay;
    public static int GetMaxBooks(int first, int second) => Math.Max(first, second);
    public async Task<int> CountBooksRecursive() => CountBooksRecursive(await db.Books.CountAsync());
    private static int CountBooksRecursive(int count) => count == 0 ? 0 : 1 + CountBooksRecursive(count - 1);
    public async Task SortBooksByYear() { _ = await db.Books.OrderBy(b => b.Year).ToListAsync(); }
    public async Task<(bool Success, string Message)> BorrowBook(int bookId, int readerId)
    { var book = await db.Books.FindAsync(bookId); var reader = await db.Readers.FindAsync(readerId); if (book is null || reader is null) return (false, "Книга или читатель не найдены."); if (!book.IsBookAvailable()) return (false, "Эта книга уже выдана."); book.Borrow(readerId); await db.SaveChangesAsync(); return (true, "Книга успешно выдана."); }
    public async Task<(bool Success, decimal Fine, string Message)> ReturnBook(int bookId)
    { var book = await db.Books.FindAsync(bookId); if (book is null || book.IsBookAvailable()) return (false, 0, "Книга не найдена или не была выдана."); int days = Math.Max(0, (DateTime.Today - book.BorrowedOn!.Value.Date).Days - LoanPeriodDays); decimal fine = CalculateFine(days); book.Return(); await db.SaveChangesAsync(); return (true, fine, fine > 0 ? $"Книга возвращена. Штраф: {fine:N0} ₸" : "Книга успешно возвращена."); }
    public async Task<DashboardViewModel> ShowStatistics() { var total = await GetBookCount(); var available = await GetAvailableBooks(); return new() { TotalBooks = total, AvailableBooks = available, BorrowedBooks = total - available, ReadersCount = await db.Readers.CountAsync(), RecentBooks = await db.Books.OrderByDescending(b => b.Id).Take(5).ToListAsync() }; }
}
