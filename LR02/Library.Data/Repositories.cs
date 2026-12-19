using Microsoft.EntityFrameworkCore;

namespace Library.Data;

public class GenericRepository<T>(LibraryContext db) : IRepository<T>
    where T : class
{
    protected readonly DbSet<T> Items = db.Set<T>();

    public T GetById(int id) => Items.Find(id)
        ?? throw new KeyNotFoundException($"Запись {id} не найдена");

    public IEnumerable<T> GetAll() => Items.ToList();
    public void Add(T entity) => Items.Add(entity);
    public void Update(T entity) => Items.Update(entity);
    public void Delete(int id) => Items.Remove(GetById(id));

    public async Task<T> GetByIdAsync(int id) =>
        await Items.FindAsync(id)
        ?? throw new KeyNotFoundException($"Запись {id} не найдена");

    public Task<List<T>> GetAllAsync() => Items.ToListAsync();

    public async Task AddAsync(T entity)
    {
        await Items.AddAsync(entity);
    }

    public async Task DeleteAsync(int id)
    {
        Items.Remove(await GetByIdAsync(id));
    }
}

public class BookRepository(LibraryContext db)
    : GenericRepository<Book>(db), IBookRepository
{
    public List<Book> FindByAuthor(int authorId) =>
        Items.Where(b => b.AuthorId == authorId)
             .OrderBy(b => b.Id).ToList();
}

public class AuthorRepository(LibraryContext db)
    : GenericRepository<Author>(db), IAuthorRepository
{
    public Author? FindByName(string name) =>
        Items.FirstOrDefault(a => a.Name == name);
}

public class UnitOfWork(LibraryContext db) : IUnitOfWork
{
    public IAuthorRepository Authors { get; } = new AuthorRepository(db);
    public IBookRepository Books { get; } = new BookRepository(db);
    public int Save() => db.SaveChanges();
    public Task<int> SaveAsync() => db.SaveChangesAsync();
}
