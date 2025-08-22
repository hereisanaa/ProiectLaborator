using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModel
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "The book title cannot be null")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "The length must be between 3 and 100")]
        public string Title { get; set; }

        [Required(ErrorMessage = "A book should be part of at least one domain")]
        public List<BookDomain> BookDomains { get; set; }
    }
}
