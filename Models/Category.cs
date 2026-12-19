using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FoodOrderingSystem.Models
{
    public class Category
    { 
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public string Description { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        public ICollection<FoodItem> FoodItem { get; set; }
    }
}

    