using System.ComponentModel.DataAnnotations;

namespace Controller_Model1.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters")]
        public string Title { get; set; }

        [Required]
        [StringLength(50)]
        public string Author { get; set; }

        [Range(1, 9999)]
        public int Pages { get; set; }

        [Required]
        public string ISBN { get; set; }
    }
}