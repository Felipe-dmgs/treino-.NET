using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TreinoC_.Models;

namespace TreinoC_.Context
{
    public class BookContext : DbContext
    {
        
        public BookContext(DbContextOptions<BookContext> options) : base(options)
        {
            
        }

        public DbSet<Author> Authors{get; set;}
        public DbSet<Book> Books{get; set;}
        public DbSet<Loan> Loans{get; set;}
        public DbSet<User> users{get; set;}
    }
}