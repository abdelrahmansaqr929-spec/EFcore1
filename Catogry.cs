using EFcore1;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace EFcore1
{

    [Table("BookCategories")]
    public class Category
    {
        [Key]
        public int CategoryCode { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        [MaxLength(200)]
        public string? Description { get; set; }

        public bool IsActive { get; set; }

 
    }
}
