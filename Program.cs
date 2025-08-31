using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseHttpsRedirection();
//app.UseAuthorization();

// Simulação de "banco de dados" em memória
var users = new ConcurrentDictionary<string, User>();
var authors = new ConcurrentDictionary<string, Author>();
var books = new ConcurrentDictionary<string, Book>();

// ------------------ AUTH ------------------
app.MapPost("/Auth/RegisterUser", ([FromBody] User user) =>
{
    user.Id = Guid.NewGuid().ToString();
    users[user.Id] = user;
    return Results.Ok(user);
});

app.MapGet("/Auth/GetUserByEmail/{email}", (string email) =>
{
    var user = users.Values.FirstOrDefault(u => u.Email == email);
    return user is not null ? Results.Ok(user) : Results.NotFound();
});

app.MapGet("/Auth/GetUser/{id}", (string id) =>
{
    return users.TryGetValue(id, out var user) ? Results.Ok(user) : Results.NotFound();
});

// ------------------ AUTHOR ------------------
app.MapPost("/Author/Add", ([FromBody] Author author) =>
{
    author.Id = Guid.NewGuid().ToString();
    authors[author.Id] = author;
    return Results.Ok(author);
});

app.MapPost("/Author/Edit", ([FromBody] Author author) =>
{
    if (!authors.ContainsKey(author.Id)) return Results.NotFound();
    authors[author.Id] = author;
    return Results.Ok(author);
});

app.MapGet("/Author/GetAll", () => authors.Values);

app.MapGet("/Author/Get/{id}", (string id) =>
{
    return authors.TryGetValue(id, out var author) ? Results.Ok(author) : Results.NotFound();
});

// ------------------ BOOK ------------------
app.MapPost("/Book/Add", ([FromBody] Book book) =>
{
    book.Id = Guid.NewGuid().ToString();
    books[book.Id] = book;
    return Results.Ok(book);
});

app.MapPost("/Book/Edit", ([FromBody] Book book) =>
{
    if (!books.ContainsKey(book.Id)) return Results.NotFound();
    books[book.Id] = book;
    return Results.Ok(book);
});

app.MapGet("/Book/GetAll", () => books.Values);

app.MapGet("/Book/Get/{id}", (string id) =>
{
    return books.TryGetValue(id, out var book) ? Results.Ok(book) : Results.NotFound();
});


// ------------------ DADOS FAKE ------------------
var user1 = new User
{
    Id = Guid.NewGuid().ToString(),
    Email = "bill@clinton.com",
    PasswordHash = "MTIz" //123
};

var user2 = new User
{
    Id = Guid.NewGuid().ToString(),
    Email = "wendelviana@gmail.com",
    PasswordHash = "MTIz"//123
};

users[user1.Id] = user1;
users[user2.Id] = user2;

var author1 = new Author
{
    Id = Guid.NewGuid().ToString(),
    FirstName = "Barack",
    LastName = "Obama",
    Eamil = "barack@obama.com", // mantém igual ao Postman (mesmo com o erro de digitação)
    Phone = "555-123456",
    Address1 = "123 Main Avenue",
    City = "New York",
    State = "NY",
    Zip = "01234",
    Country = "USA"
};

var author2 = new Author
{
    Id = Guid.NewGuid().ToString(),
    FirstName = "George",
    LastName = "Bush",
    Eamil = "george@bush.com",
    Phone = "555-654321",
    Address1 = "456 Elm Street",
    City = "Dallas",
    State = "TX",
    Zip = "54321",
    Country = "USA"
};

authors[author1.Id] = author1;
authors[author2.Id] = author2;

var book1 = new Book
{
    Id = Guid.NewGuid().ToString(),
    Title = "Dreams from My Father",
    Description = "Memoir by Barack Obama",
    Isbn = "ISBN-001",
    Publisher = "Crown Publishing",
    Language = "English",
    Price = 39.90m
};

var book2 = new Book
{
    Id = Guid.NewGuid().ToString(),
    Title = "Decision Points",
    Description = "Memoir by George W. Bush",
    Isbn = "ISBN-002",
    Publisher = "Crown Publishing",
    Language = "English",
    Price = 29.90m
};

books[book1.Id] = book1;
books[book2.Id] = book2;


app.Run();

// ------------------ MODELOS ------------------
record User
{
    public string Id { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
}

record Author
{
    public string Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Eamil { get; set; } // manter igual ao Postman (mesmo com erro de digitação)
    public string Phone { get; set; }
    public string Address1 { get; set; }
    public string Address2 { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public string Zip { get; set; }
    public string Country { get; set; }
}

record Book
{
    public string Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Isbn { get; set; }
    public string Publisher { get; set; }
    public string Language { get; set; }
    public decimal Price { get; set; }
}
