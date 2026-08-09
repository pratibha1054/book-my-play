using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bookmyplay.API.Models
{
    [Table("categories")]
    public class Category
    {
        [Key]
        public long Id { get; set; }

        public string? CategoryName { get; set; }

        public string? Description { get; set; }

        public string? Icon { get; set; }
    }
}
