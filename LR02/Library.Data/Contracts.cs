namespace Library.Data;

public interface IRepository<T> where T : class
{
    T GetById(int id);
    IEnumerable<T> GetAll();
    void Add(T entity);
    void Update(T entity);
    void Delete(int id);

    Task<T> GetByIdAsync(int id);
    Task<List<T>> GetAllAsync();
    Task AddAsync(T entity);
    Task DeleteAsync(int id);
}

public interface IBookRepository : IRepository<Book>
{
    List<Book> FindByAuthor(int authorId);
}

public interface IAuthorRepository : IRepository<Author>
{
    Author? FindByName(string name);
}

public interface IUnitOfWork
{
    IAuthorRepository Authors { get; }
    IBookRepository Books { get; }
    int Save();
    Task<int> SaveAsync();
}
