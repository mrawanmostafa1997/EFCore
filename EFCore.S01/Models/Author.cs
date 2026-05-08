using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore.S01.Models
{
    public class Author
    {
        public int AuthorId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmailAddress { get; set; }
        public string Bio { get; set; }
        public DateTime DateOfBirth { get; set; }   

        // Navigation property for related books
        public ICollection<Book> Books { get; set; }

        // Constructor

    }
}
