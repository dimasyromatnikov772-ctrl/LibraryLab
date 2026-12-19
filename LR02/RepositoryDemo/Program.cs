using Library.Data;
using Microsoft.EntityFrameworkCore;

using var db = new LibraryContext();
await db.Database.OpenConnectionAsync();
await db.Database.EnsureCreatedAsync();
IUnitOfWork unit = new UnitOfWork(db);
var service = new CatalogService(unit);
var books = unit.Books;

var first = await service.RegisterAsync("А. С. Пушкин", "Дубровски");
db.ChangeTracker.Clear();
var read = await books.GetByIdAsync(first.Id);
Console.WriteLine($"Создание и чтение → {read.Id}, {read.Title}");
service.Rename(first.Id, "Дубровский");
db.ChangeTracker.Clear();
var fixedBook = books.GetById(first.Id);
Console.WriteLine($"Исправление → {fixedBook.Title}");

var second = new Book
{
    Title = "Капитанская дочка", AuthorId = first.AuthorId
};
books.Add(second);
unit.Save();
var other = await service.RegisterAsync("Л. Н. Толстой", "Детство");
db.ChangeTracker.Clear();
var found = books.FindByAuthor(first.AuthorId);
var titles = string.Join(", ", found.Select(b => b.Title));
Console.WriteLine($"Все книги → {books.GetAll().Count()}");
Console.WriteLine($"Поиск по автору → {titles}");
if (found.Count != 2 || found[0].Title != "Дубровский"
    || found[1].Title != second.Title)
    throw new Exception("Ошибка поиска или изменения");

books.Delete(second.Id);
unit.Save();
await books.DeleteAsync(other.Id);
await unit.SaveAsync();
db.ChangeTracker.Clear();
var left = await books.GetAllAsync();
var authors = await unit.Authors.GetAllAsync();
Console.WriteLine($"После удаления → {left.Single().Title}");
Console.WriteLine($"Книг осталось {left.Count}, авторов {authors.Count}");
if (left.Single().Id != first.Id || authors.Count != 2)
    throw new Exception("Ошибка удаления");

try
{
    service.Rename(first.Id, "   ");
    throw new Exception("Пропущено пустое название");
}
catch (ArgumentException)
{
    Console.WriteLine("Пустое название отклонено");
}
