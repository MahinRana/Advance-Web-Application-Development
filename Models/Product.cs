using System.ComponentModel.DataAnnotations;

namespace Assignment1.Models
{
    public class Product
    {
        [Required]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        [Required]
        public string Category { get; set; }

        [Required, Range(0.01, 99999)]
        public decimal Price { get; set; }

        public bool InStock { get; set; }

        public DateTime DateAdded { get; set; }

        // Computed property
        public bool IsNewArrival => DateAdded >= DateTime.Now.AddDays(-30);
    }
}
