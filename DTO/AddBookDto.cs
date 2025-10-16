using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BigSunWorldMachineTest.DTO
{
    public class AddBookDto
    {

        [Required, MaxLength(255)]
        public string Title { get; set; } 

        [Required, MaxLength(255)]
        public string Author { get; set; }

        [Required, MaxLength(50)]
        public string Isbn { get; set; }

        [Required]
        [Range(1000, 9999, ErrorMessage = "Published year must be a 4-digit number")]
        public int PublishedYear { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Available copies must be 0 or greater")]
        public int AvailableCopies { get; set; }
    }
}
