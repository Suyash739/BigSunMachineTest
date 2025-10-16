CREATE TABLE Books
(
    BookId INT IDENTITY(1,1) PRIMARY KEY,
    Title VARCHAR(255) NOT NULL,
    Author VARCHAR(255) NOT NULL,
    ISBN VARCHAR(255) NOT NULL,
    PublishedYear INT NOT NULL,
    AvailableCopies INT NOT NULL
);
CREATE TABLE Users
(
    Id INT IDENTITY(1,1) PRIMARY KEY,  
    Email NVARCHAR(255) NOT NULL,      
    Password NVARCHAR(255) NOT NULL,   
    Role NVARCHAR(50) NOT NULL          
);
CREATE TABLE Members
(
    MemberId INT IDENTITY(1,1) PRIMARY KEY,
    Names VARCHAR(255) NOT NULL,
    Email VARCHAR(255) NOT NULL,
    Phone VARCHAR(20) NOT NULL,
    JoinDate DATETIME NOT NULL
);

CREATE TABLE BorrowRecords
(
    BorrowId INT IDENTITY(1,1) PRIMARY KEY,
    BorrowDate DATETIME NULL,
    ReturnDate DATETIME NULL,
    IsReturned BIT NOT NULL,
    BookId INT NOT NULL,
    MemberId INT NOT NULL,
    CONSTRAINT FK_Book_Borrow FOREIGN KEY (BookId) REFERENCES Books(BookId),
    CONSTRAINT FK_Members_Borrow FOREIGN KEY (MemberId) REFERENCES Members(MemberId)
);
--Sql queries are as follows

--Top 5 most borrowed books
select top(5) count(borrowid) as bookcount , bk.title from BorrowRecords as br join Books as bk on bk.BookId = br.BookId  group by br.BookId , bk.title order by count(BorrowId) desc 

--members who have borrowed more than 3 books in the last month.
 select COUNT(BorrowId) as totalborrowedbooks , mm.Names from BorrowRecords as br join Members as mm on br.MemberId = mm.MemberId where BorrowDate >= DATEADD(MONTH , -1 , GETDATE()) group by br.MemberId , mm.Names having COUNT(BorrowId)>3 order by count(BorrowId) desc


 -- Get all books that are currently borrowed by a given member.
 select BookId , MemberId  from BorrowRecords where MemberId =1 and IsReturned= 0 

  -- Get all books storeprocedure that are currently borrowed by a given member.

 create proc GetBooksBorrowbyMember
 @memberId int 
 as 
 begin
  select br.BookId , mm.Names  from BorrowRecords as br join Members as mm on br.MemberId = mm.MemberId where br.MemberId =@memberId and IsReturned= 0 
  end

  --Create a stored procedure to return books that are overdue (BorrowDate + 14 days, where IsReturned = 0).
  create proc overdue 
  as
  begin
  select bk.title ,  mm.Names , br.BorrowDate  , DATEADD(DAY , 14 , br.BorrowDate) as duedate,IsReturned from BorrowRecords as br join Members as mm on br.MemberId = mm.MemberId join Books as bk on bk.BookId = br.BookId    where   DATEADD(DAY , 14 , BorrowDate)< getdate() and IsReturned = 0
  end
  exec GetBooksBorrowbyMember '2'
  exec overdue

 


