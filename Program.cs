using BookStore_API_2.Config;
using BookStore_API_2.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<BookDb>(options => options.UseInMemoryDatabase("BookStore"));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApiDocument(config =>
{
  config.DocumentName = "BookStoreAPI";
  config.Title = "Book Store API";
  config.Version = "v1";
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
  app.UseOpenApi();
  app.UseSwaggerUi(config =>
  {
    config.DocumentTitle = "Book Store API";
    config.Path = "/swagger";
    config.DocumentPath = "/swagger/{documentName}/swagger.json";
    config.DocExpansion = "list";
  });
}

var booksApi = app.MapGroup("/books");

booksApi.MapGet("/", async (BookDb db) => await db.Books.ToListAsync());

booksApi.MapGet("/{id}", async (int id, BookDb db) => await db.Books.FindAsync(id) is Book book ? Results.Ok(book) : Results.NotFound());

booksApi.MapPost("/", async (Book book, BookDb db) =>
{
  db.Books.Add(book);

  await db.SaveChangesAsync();

  return Results.Created($"/books/{book.Id}", book);
});

booksApi.MapPut("/{id}", async (int id, Book updatedBook, BookDb db) =>
{
  var book = await db.Books.FindAsync(id);

  if (book is null) return Results.NotFound();

  book.Title = updatedBook.Title;
  book.Author = updatedBook.Author;
  book.Price = updatedBook.Price;

  await db.SaveChangesAsync();

  return Results.NoContent();
});

booksApi.MapDelete("/{id}", async (int id, BookDb db) =>
{
  if (await db.Books.FindAsync(id) is Book book)
  {
    db.Books.Remove(book);

    await db.SaveChangesAsync();

    return Results.NoContent();
  }

  return Results.NotFound();
});

// app.MapGet("/", () => "Hello World!");

app.Run();
