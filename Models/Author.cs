using System.ComponentModel.DataAnnotations;

namespace IlokaLab3_API.Models
{
    public class Author
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }

        public DateTime BirthDate { get; set; }

        public string? Country { get; set; }

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}