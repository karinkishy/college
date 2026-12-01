using System.ComponentModel.DataAnnotations;
namespace LibraryManagement.Models;
public class Reader
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Укажите имя."), StringLength(80)] public string FirstName { get; set; } = "";
    [StringLength(80)] public string? LastName { get; set; }
    [StringLength(30)] public string? Phone { get; set; }
    public string FullName => string.Join(' ', new[] { FirstName, LastName }.Where(x => !string.IsNullOrWhiteSpace(x)));
}
