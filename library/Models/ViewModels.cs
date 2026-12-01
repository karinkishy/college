namespace LibraryManagement.Models;
public class DashboardViewModel { public int TotalBooks { get; init; } public int AvailableBooks { get; init; } public int BorrowedBooks { get; init; } public int ReadersCount { get; init; } public List<Book> RecentBooks { get; init; } = []; }
public class BorrowViewModel { public int BookId { get; set; } public int ReaderId { get; set; } public Book? Book { get; set; } public List<Reader> Readers { get; set; } = []; }
