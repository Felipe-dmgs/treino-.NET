using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TreinoC_.Context;
using TreinoC_.Models;

namespace TreinoC_.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly BookContext _bookContext;
        public BooksController(BookContext bookContextpar)
        {
            _bookContext = bookContextpar;
        }

        [HttpGet("AllBooks")]
        public async Task<IActionResult> AllBooks()
        {
            var books = await _bookContext.Books.ToListAsync();
            return Ok(books);
        }

        [HttpGet("AllAuthors")]
        public async Task<IActionResult> AllAuthors()
        {
            var authors = await _bookContext.Authors.ToListAsync();
            return Ok(authors);
        }
        [HttpGet("{category}")]
        public async Task<IActionResult> BookCategory(string category)
        {
            var books =  await _bookContext.Books.FindAsync(category);
            if (books == null) {return NotFound();}
            return Ok(books);
        }

        [HttpGet]
        public async Task<IActionResult> AllLoans()
        {
            return Ok();
        }
        [HttpGet]
        public async Task<IActionResult> AllUsers()
        {
            return Ok();
        }
        [HttpPost]
        public async Task<IActionResult> LivrosPost(Book book)
        {
            return Ok();
        }
        [HttpPost]
        public async Task<IActionResult> AuthorsPost(Author author)
        {
            return Ok();
        }
        [HttpPost]
        public async Task<IActionResult> UsersPost(User user)
        {
            return Ok();
        }
        [HttpPost]
        public async Task<IActionResult> LoansPost(Loan loan)
        {
            return Ok();
        }
        [HttpPut("titulo")]
        public async Task<IActionResult> BooksUpd(string titulo, Book book)
        {
            return Ok();
        }
        [HttpPut("name")]
        public async Task<IActionResult> AuthorsUpd(string name, Author author)
        {
            return Ok();
        }
        [HttpPut("nameUser")]
        public async Task<IActionResult> UsersUpd(string nameUser, User user)
        {
            return Ok();
        }
        [HttpPut("{bookid}")]
        public async Task<IActionResult> LoansUpd(int bookid, Loan loan)
        {
            return Ok();
        }
        [HttpDelete]
        public async Task<IActionResult> BookDel()
        {
            return Ok();
        }
        [HttpDelete]
        public async Task<IActionResult> AuthorDel()
        {
            return Ok();
        }
        [HttpDelete]
        public async Task<IActionResult> UserDel()
        {
            return Ok();
        }
        [HttpDelete]
        public async Task<IActionResult> LoanDel()
        {
            return Ok();
        }
        
    }
}