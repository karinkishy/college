using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;
namespace LibraryManagement.Data;
public class LibraryDbContext(DbContextOptions<LibraryDbContext> options) : DbContext(options)
{ public DbSet<Book> Books => Set<Book>(); public DbSet<Reader> Readers => Set<Reader>(); }
