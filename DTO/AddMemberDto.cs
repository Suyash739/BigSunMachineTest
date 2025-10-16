using System.ComponentModel.DataAnnotations;

namespace BigSunWorldMachineTest.DTO
{
    public class AddMemberDto
    {
        [Required, MaxLength(255)]
        public string Names { get; set; }

        [Required, EmailAddress, MaxLength(255)]
        public string Email { get; set; }

        [MaxLength(20)]
        [RegularExpression(@"^\+?[0-9]*$")]
        public string Phone { get; set; }
        public DateTime JoinDate { get; set; } = DateTime.Now;

    }
}
