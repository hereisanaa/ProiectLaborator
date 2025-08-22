using System.ComponentModel.DataAnnotations;

namespace DomainModel
{
    public class BookDomain
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "A book id is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Value for {0} must be between {1} and {2}.")]
        public int BookId { get; set; }
        public virtual Book Book { get; set; }

        [Required(ErrorMessage = "A domain id is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Value for {0} must be between {1} and {2}.")]
        public int DomainId { get; set; }
        public virtual Domain Domain { get; set; }
    }
}