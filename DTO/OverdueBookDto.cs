namespace BigSunWorldMachineTest.DTO
{
    public class OverdueBookDto
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; }
        public DateTime? BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsReturned { get; set; }

    }
}
