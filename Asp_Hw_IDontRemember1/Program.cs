using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

List<Book> books = new List<Book>
{
    new Book("Book 1", "Engineering"),
    new Book("Book 2", "Engineering"),
    new Book("Book 3", "Cooking"),
    new Book("Book 4", "Cooking"),
    new Book("Book 5", "Fiction"),

};

builder.Services.AddSingleton(books);

var app = builder.Build();

app.UseMiddleware<MyAuthenticationMiddleware>();

app.MapGet("/allbooks", (List<Book> books) => Results.Content(GetTable(books), "text/html"));

app.MapGet("/getbooks", (HttpContext context, List<Book> books) =>
{
    string? c = context.Request.Query["category"];
    
    List<Book> filtered = books.Where(b => b.Category.Equals(c, StringComparison.OrdinalIgnoreCase)).ToList();
    
    if (filtered.Count == 0) return Results.Content("<p>No books found in this category.</p>", "text/html");
    
    return Results.Content(GetTable(filtered), "text/html");
});

app.Run();

string GetTable(IEnumerable<Book> books)
{
    var table = "<table>";
    table += "<tr><th>Title</th><th>Category</th></tr>";
    foreach (var b in books) table += $"<tr><td>{b.Title}</td><td>{b.Category}</td></tr>";
    table += "</table>";
    return table;
}


record Book(string Title, string Category);

public class MyAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private const string ValidToken = "a";

    public MyAuthenticationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path.StartsWithSegments("/getbooks"))
        {
            string? token = context.Request.Query["token"];
            if (token != ValidToken)
            {
                await context.Response.WriteAsync("Invalid token");
                return;
            }
        }
        
        await _next(context);
    }
}