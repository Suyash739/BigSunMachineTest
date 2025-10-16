using System.ComponentModel.DataAnnotations.Schema;

namespace BigSunWorldMachineTest.DTO
{
    public class BorrowBookDto
    {
        public DateTime BorrowDate { get; set; }

        public bool IsReturned { get; set; }

        public int BookId { get; set; }

        public int MemberId { get; set; }

    }
}
