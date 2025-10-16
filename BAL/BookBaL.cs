using System.Threading.Tasks;
using BigSunWorldMachineTest.DAL;
using BigSunWorldMachineTest.DTO;

namespace BigSunWorldMachineTest.BAL
{
    public class BookBaL : IBookBaL
    {
        private readonly IBooksDaL dal;
        public BookBaL(IBooksDaL dal) { this.dal = dal; }

        public async Task addbooks(AddBookDto dto)
        {
            await dal.AddNewBooks(dto);
        }

        public async Task<List<GetAll>> GetAllBooks()

        {
            var result = await dal.GetAll();

            return result;
        }


        public async Task AddMembers(AddMemberDto dto)
        {
            await dal.AddMember(dto);
        }

        public async Task<int> BorrowBook(BorrowBookDto dto)
        {
            int bookid = int.Parse(dto.BookId.ToString());
            await dal.BorrowBook(dto);
            int availablecopies = await dal.AvailableBorrowBook(bookid);
            return availablecopies;
        }

        public async Task<int> ReturnBook(ReturnBookDto dto)
        {
            int bookid = int.Parse(dto.BookId.ToString());
            await dal.ReturnBook(dto);
            int availablecopies = await dal.AvailableBorrowBook(bookid);
            return availablecopies;
        }

        public async Task<List<TopBorrowedBookDto>> TopBorrowed() 
        {
            var topborrowed = await dal.TopBorrowed();
            return topborrowed;
        }

        public async Task<List<OverdueBookDto>> OverDue() 
        {
            var overdue = await dal.OverDue();  
            return overdue;
        }


    }
}
