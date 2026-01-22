using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles(); 
app.UseStaticFiles();

List<Book> library = new List<Book>
{
    new Book { Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", IsBorrowed = false },
    new Book { Id = 2, Title = "1984", Author = "George Orwell", IsBorrowed = false }
};

app.MapGet("/books", () => library);

app.MapPost("/books", (Book newBook) => {
    newBook.Id = library.Count > 0 ? library.Max(b => b.Id) + 1 : 1;
    library.Add(newBook);
    return Results.Ok(newBook);
});

app.MapPut("/borrow/{id}", (int id) => {
    var book = library.FirstOrDefault(b => b.Id == id);
    if (book == null) return Results.NotFound();
    
    book.IsBorrowed = true;
    return Results.Ok(book);
});

app.Run();

public class Book {
    public int Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public bool IsBorrowed { get; set; }
}