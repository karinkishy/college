using System.ComponentModel.DataAnnotations;
namespace LibraryManagement.Models;
public class Book
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Укажите название."), StringLength(150)] public string Title { get; set; } = "";
    [Required(ErrorMessage = "Укажите автора."), StringLength(120)] public string Author { get; set; } = "";
    [Range(1, 9999, ErrorMessage = "Укажите корректный год.")] public int Year { get; set; }
    public bool IsBorrowed { get; private set; }
    public int? ReaderId { get; private set; }
    public Reader? Reader { get; private set; }
    public DateTime? BorrowedOn { get; private set; }
    public Book() { }
    public Book(string title, string author, int year) => (Title, Author, Year) = (title, author, year);
    public string DisplayInfo() => $"{Title} — {Author} ({Year}), {(IsBorrowed ? "выдана" : "доступна")}";
    public void SetTitle(string title) => Title = title;
    public bool IsBookAvailable() => !IsBorrowed;
    public void Borrow(int readerId) { IsBorrowed = true; ReaderId = readerId; BorrowedOn = DateTime.Today; }
    public void Return() { IsBorrowed = false; ReaderId = null; BorrowedOn = null; }
}
