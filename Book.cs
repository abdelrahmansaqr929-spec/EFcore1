using EFcore1;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFcore1
{

    [Table("BookInventory")]
    [Index(nameof(Book.ISBN), IsUnique = true)]
    public class Book
    {
        [Key]
        public int BookCode { get; set; }


        [Required]
        [StringLength(200)]
        public string Title { get; set; } = null!;

        [Required]
        [StringLength(13, MinimumLength = 10)]
        [Column(TypeName = "varchar(13)")]
        public string ISBN { get; set; } = null!;

        [Column(TypeName = "decimal(8,2)")]
        public decimal Price { get; set; }

        [Column("NumberOfPages")]
        public int Pages { get; set; }

        public int PublicationYear { get; set; }

        public bool InStock { get; set; }

        public int CategoryCode { get; set; }

        [ForeignKey(nameof(CategoryCode))]
        public Category Category { get; set; } = null!;

       
    }
}