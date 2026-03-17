using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TreinoC_.Models
{
    public class Book
    {
        public int id { get; set; }
        public string titulo { get; set; }
        public int authorId { get; set; }
        public Author author { get; set; }
        public string genero { get; set; }
        public int anoPublicacao { get; set; }
        public bool isDisponivel { get; set; }
    }
}