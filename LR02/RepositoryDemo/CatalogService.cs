using Library.Data;

public class CatalogService(IUnitOfWork unit)
{
    public async Task<Book> RegisterAsync(string name, string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        var author = unit.Authors.FindByName(name.Trim());
        if (author is null)
        {
            author = new Author { Name = name.Trim() };
            await unit.Authors.AddAsync(author);
        }
        var book = new Book { Title = title.Trim(), Author = author };
        await unit.Books.AddAsync(book);
        await unit.SaveAsync();
        return book;
    }

    public void Rename(int id, string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        Book book = unit.Books.GetById(id);
        book.Title = title.Trim();
        unit.Books.Update(book);
        unit.Save();
    }
}
