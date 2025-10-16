using BigSunWorldMachineTest.DTO;

namespace BigSunWorldMachineTest.BAL
{
    public interface IBookBaL
    {
        Task addbooks(AddBookDto dto);
        Task AddMembers(AddMemberDto dto);
        Task<List<GetAll>> GetAllBooks();

        Task<int> BorrowBook(BorrowBookDto dto);
        Task<int> ReturnBook(ReturnBookDto dto);

        Task<List<TopBorrowedBookDto>> TopBorrowed();
        Task<List<OverdueBookDto>> OverDue();




    }
}
