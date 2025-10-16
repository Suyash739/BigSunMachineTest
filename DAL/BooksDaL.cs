using BigSunWorldMachineTest.DTO;
using BigSunWorldMachineTest.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using static System.Reflection.Metadata.BlobBuilder;

namespace BigSunWorldMachineTest.DAL
{
    public class BooksDaL : IBooksDaL
    {
        private readonly BigSunBooksDbContext db;
        public BooksDaL(BigSunBooksDbContext db) { this.db = db; }
        public async Task AddNewBooks(AddBookDto Dto)
        {
            bool exists = await db.Books.AnyAsync(b => b.Isbn == Dto.Isbn);
            if (exists)
                throw new Exception("ISBN must be unique");
            var books = new Book()
            {
                Title = Dto.Title,
                Author = Dto.Author,
                Isbn = Dto.Isbn,
                PublishedYear = Dto.PublishedYear,
                AvailableCopies = Dto.AvailableCopies
            };
            await db.Books.AddAsync(books);
            await db.SaveChangesAsync();
        }
        public async Task<List<GetAll>> GetAll()
        {
            var books = await db.Books.Select(b => new GetAll
            {
                Title = b.Title,
                Author = b.Author,
                ISBN = b.Isbn,
                PublishedYear = b.PublishedYear,
                AvailableCopies = b.AvailableCopies
            }).ToListAsync();
            return books;
        }

        public async Task AddMember(AddMemberDto dto)
        {
            bool IsMemberPresent = db.Members.Any(x => x.Email == dto.Email && x.Phone == dto.Phone);
            if (IsMemberPresent) throw new Exception("member exist with email and phone number");
            var member = new Member() { Email = dto.Email, Phone = dto.Phone, Names = dto.Names, JoinDate = dto.JoinDate };
            await db.Members.AddAsync(member);
            await db.SaveChangesAsync();
        }

        public async Task<int> AvailableBorrowBook(int id)
        {
            var books = await db.Books.FirstOrDefaultAsync(x => x.BookId.Equals(id));

            int available = books.AvailableCopies;

            return available;
        }

        public async Task BorrowBook(BorrowBookDto Dto)
        {

            var books = await db.Books.Where(x => x.AvailableCopies > 0 && x.BookId.Equals(Dto.BookId)).FirstOrDefaultAsync();
            if (books == null)
                throw new Exception("Their are no copies of books are avialable");

            var borrow = new BorrowRecord()
            {
                BookId = Dto.BookId,
                MemberId = Dto.MemberId,
                BorrowDate = Dto.BorrowDate,
                IsReturned = false


            };
            await db.BorrowRecords.AddAsync(borrow);
            await db.SaveChangesAsync();

            books.AvailableCopies = books.AvailableCopies - 1;
            db.Books.Update(books);
            await db.SaveChangesAsync();


        }

        public async Task ReturnBook(ReturnBookDto Dto)
        {
            var borrow = await db.BorrowRecords.Where(x => x.BookId.Equals(Dto.BookId) && x.MemberId.Equals(Dto.MemberId) && x.IsReturned.Equals(false)).FirstOrDefaultAsync();
            if (borrow == null) throw new Exception("No active borrow record for this member and book");
            borrow.IsReturned = true;
            borrow.ReturnDate = DateTime.Now;
            var book = await db.Books.FindAsync(Dto.BookId);
            if (book != null)
            {
                book.AvailableCopies = book.AvailableCopies + 1;
                db.Books.Update(book);
            }
            await db.SaveChangesAsync();

        }

        public async Task<List<TopBorrowedBookDto>> TopBorrowed()
        {
            var topBooks = await db.BorrowRecords.GroupBy(br => new { br.BookId, br.Book.Title }).Select(g => new TopBorrowedBookDto { BookId = g.Key.BookId,Title = g.Key.Title, BookCount = g.Count() }).OrderByDescending(b => b.BookCount).Take(5).ToListAsync();
            return topBooks;
        }

        public async Task<List<OverdueBookDto>> OverDue() 
        {
            var overdueBooks = await db.BorrowRecords.Where(br => !br.IsReturned && br.BorrowDate.Value.AddDays(14) < DateTime.Now)
                  .Select(br => new OverdueBookDto
                  {
                      BookId = br.Book.BookId,
                      Title = br.Book.Title,
                      MemberId = br.Member.MemberId,
                      MemberName = br.Member.Names,
                      BorrowDate = br.BorrowDate,
                      DueDate = br.BorrowDate.Value.AddDays(14),
                      IsReturned = br.IsReturned
                  }).ToListAsync();

            return overdueBooks;    
        }


    }
}
