
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace IlokaLab3_API.Models
{
    
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Genre { get; set; }

        [Range(0, 5000)]
        public int Pages { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 1000)]
        public decimal Price { get; set; }

        public DateTime PublishedDate { get; set; }

        public int AuthorId { get; set; }

        [ForeignKey("AuthorId")]
        public Author? Author { get; set; }
    }
}
