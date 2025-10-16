using System.ComponentModel.DataAnnotations;

namespace BigSunWorldMachineTest.DTO
{
    public class DtoLoginNew
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
