using BookStore_API_2.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore_API_2.Config
{
  public class BookDb : DbContext
  {
    public BookDb(DbContextOptions<BookDb> options) : base(options) { }

    public DbSet<Book> Books => Set<Book>();
  }
}