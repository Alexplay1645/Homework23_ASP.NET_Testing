using Homework23_ASP.NET_Testing.Models;

namespace Homework23_ASP.NET_Testing.Repositories
{
    public interface IBookRepository
    {
        IEnumerable<Book> GetAll();
        Book? GetById(int id);
        void Add(Book book);
        void Update(Book book);
        void Delete(int id);
    }
    public class InMemoryBookRepository : IBookRepository
    {
        private readonly List<Book> _books = new();

        public IEnumerable<Book> GetAll() => _books;

        public Book? GetById(int id) => _books.FirstOrDefault(b => b.Id == id);

        public void Add(Book book)
        {
            book.Id = _books.Count == 0 ? 1 : _books.Max(b => b.Id) + 1;
            _books.Add(book);
        }

        public void Update(Book book)
        {
            var existing = GetById(book.Id);
            if (existing == null) return;
            existing.Title = book.Title;
            existing.Author = book.Author;
            existing.Year = book.Year;
            existing.IsAvailable = book.IsAvailable;
        }

        public void Delete(int id)
        {
            var book = GetById(id);
            if (book != null)
                _books.Remove(book);
        }
    }
}
