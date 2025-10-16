using System.ComponentModel.DataAnnotations;

namespace BigSunWorldMachineTest.DTO
{
    public class ReturnBookDto
    {
        [Required]
        public int MemberId { get; set; }

        [Required]
        public int BookId { get; set; }
    }
}
