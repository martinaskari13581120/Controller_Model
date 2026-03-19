using System.ComponentModel.DataAnnotations;

namespace Controller_Model1.Models
{
    public class Borrowing
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int BookId { get; set; }

        [Required]
        public int ReaderId { get; set; }

        [Required]
        public DateTime BorrowedDate { get; set; }

        public DateTime? ReturnDate { get; set; }
    }
}