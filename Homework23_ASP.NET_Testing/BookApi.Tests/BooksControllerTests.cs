using Homework23_ASP.NET_Testing.Controllers;
using Homework23_ASP.NET_Testing.Models;
using Homework23_ASP.NET_Testing.Repositories;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Homework23_ASP.NET_Testing.BookApi.Tests
{
    public class BooksControllerTests
    {
        private BooksController GetControllerWithData()
        {
            var repo = new InMemoryBookRepository();
            repo.Add(new Book { Title = "Book 1", Author = "Author 1", Year = 2000 });
            repo.Add(new Book { Title = "Book 2", Author = "Author 2", Year = 2001 });
            return new BooksController(repo);
        }

        [Fact]
        public void GetAll_ReturnsAllBooks()
        {
            var controller = GetControllerWithData();
            var result = controller.GetAll() as OkObjectResult;
            var books = result!.Value as IEnumerable<Book>;
            Assert.Equal(2, books!.Count());
        }

        [Fact]
        public void GetAll_ReturnsEmptyList_WhenNoBooks()
        {
            var controller = new BooksController(new InMemoryBookRepository());
            var result = controller.GetAll() as OkObjectResult;
            var books = result!.Value as IEnumerable<Book>;
            Assert.Empty(books!);
        }

        [Fact]
        public void GetById_ReturnsBook_WhenExists()
        {
            var controller = GetControllerWithData();
            var result = controller.GetById(1) as OkObjectResult;
            var book = result!.Value as Book;
            Assert.Equal("Book 1", book!.Title);
        }

        [Fact]
        public void GetById_ReturnsNotFound_WhenNotExists()
        {
            var controller = GetControllerWithData();
            var result = controller.GetById(99);
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public void Create_AddsNewBook()
        {
            var repo = new InMemoryBookRepository();
            var controller = new BooksController(repo);
            var newBook = new Book { Title = "New Book", Author = "Author", Year = 2022 };
            var result = controller.Create(newBook) as CreatedAtActionResult;
            Assert.NotNull(result);
            Assert.Single(repo.GetAll());
        }

        [Fact]
        public void Create_ReturnsBadRequest_WhenTitleEmpty()
        {
            var repo = new InMemoryBookRepository();
            var controller = new BooksController(repo);
            var newBook = new Book { Title = "", Author = "Author", Year = 2022 };
            var result = controller.Create(newBook);
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public void Update_UpdatesBook_WhenExists()
        {
            var repo = new InMemoryBookRepository();
            repo.Add(new Book { Title = "Old", Author = "A", Year = 2000 });
            var controller = new BooksController(repo);
            var updated = new Book { Title = "New", Author = "B", Year = 2022 };

            var result = controller.Update(1, updated);
            Assert.IsType<NoContentResult>(result);
            Assert.Equal("New", repo.GetById(1)!.Title);
        }

        [Fact]
        public void Update_ReturnsNotFound_WhenNotExists()
        {
            var repo = new InMemoryBookRepository();
            var controller = new BooksController(repo);
            var updated = new Book { Title = "X", Author = "Y", Year = 2000 };
            var result = controller.Update(1, updated);
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public void Delete_RemovesBook_WhenExists()
        {
            var repo = new InMemoryBookRepository();
            repo.Add(new Book { Title = "Test", Author = "A", Year = 2000 });
            var controller = new BooksController(repo);

            var result = controller.Delete(1);
            Assert.IsType<NoContentResult>(result);
            Assert.Empty(repo.GetAll());
        }

        [Fact]
        public void Delete_ReturnsNotFound_WhenNotExists()
        {
            var controller = new BooksController(new InMemoryBookRepository());
            var result = controller.Delete(42);
            Assert.IsType<NotFoundResult>(result);
        }
    }
}
