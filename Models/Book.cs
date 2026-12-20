using System;
using System.ComponentModel.DataAnnotations;

namespace OnlineBookStore.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Author { get; set; } = string.Empty;


        public decimal Price { get; set; }

        public string Category { get; set; } = string.Empty;


        public string Image { get; set; } = string.Empty;


        public int Stock { get; set; }
    }
}
