using BigSunWorldMachineTest.DTO;
using BigSunWorldMachineTest.Models;

namespace BigSunWorldMachineTest.DAL
{
    public interface IBooksDaL
    {
        Task  AddNewBooks(AddBookDto Dto);
        Task<List<GetAll>> GetAll();

        Task AddMember(AddMemberDto Dto);
        Task<int> AvailableBorrowBook(int id);
        Task BorrowBook(BorrowBookDto Dto);
        Task ReturnBook(ReturnBookDto Dto);
        Task<List<TopBorrowedBookDto>> TopBorrowed();
        Task<List<OverdueBookDto>> OverDue();

    }
}
