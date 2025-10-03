using Homework23_ASP.NET_Testing.Models;
using Homework23_ASP.NET_Testing.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Homework23_ASP.NET_Testing.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookRepository _repository;

        public BooksController(IBookRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var books = _repository.GetAll();
            return Ok(books);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var book = _repository.GetById(id);
            if (book == null)
                return NotFound();
            return Ok(book);
        }

        [HttpPost]
        public IActionResult Create(Book book)
        {
            if (string.IsNullOrWhiteSpace(book.Title))
                return BadRequest("Title cannot be empty");

            _repository.Add(book);
            return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Book book)
        {
            var existing = _repository.GetById(id);
            if (existing == null)
                return NotFound();

            book.Id = id;
            _repository.Update(book);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existing = _repository.GetById(id);
            if (existing == null)
                return NotFound();

            _repository.Delete(id);
            return NoContent();
        }
    }
}
