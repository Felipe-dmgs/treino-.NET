using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TreinoC_.Models
{
    public class Loan
    {   
        public int id { get; set; }
        public int bookid { get; set; }
        public Book book { get; set; }
        public int userid { get; set; }
        public User user { get; set; }
        public DateTime dataEmprestimo { get; set; }
        public DateTime dataDevolucaoPrevista { get; set; }
    }
}