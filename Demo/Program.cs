using Demo.DbContexts;
using Demo.Helper;
using Microsoft.EntityFrameworkCore;

namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using LibraryDbContext dbContext = new LibraryDbContext();

            //bool result = LibraryDbContextSeed.Seed(dbContext);
            //Console.WriteLine(result ? "Seeding Done Successfully" : "Seeding Failed or Already Done");

            #region Data Manipulation 

            #region Q1 [Retrieve the book title, its category title , and the author’s full name for all books whose price is greater than 300.]
            //var result = (from book in dbContext.Books
            //             where book.Price > 300
            //             select new
            //             {
            //                 BookTitle = book.Title,
            //                 CategoryTitle = book.Category.Title,
            //                 AuthorFullName = book.Author.FirstName+ " " + book.Author.LastName
            //             }).ToList();
            //foreach (var item in result)
            //    Console.WriteLine($"Book Title: {item.BookTitle}, Category: {item.CategoryTitle}, Author: {item.AuthorFullName}");

            #endregion

            #region Q2 [Retrieve All Authors And His/Her Books if Exists.]
            //var result=dbContext.Authors.Include(x=> x.AuthorBooks).ToList();
            //foreach (var author in result)
            //{
            //    Console.WriteLine($"Author: {author.FirstName} {author.LastName}");
            //    if (author.AuthorBooks.Any())
            //    {
            //        foreach (var book in author.AuthorBooks)
            //            Console.WriteLine($"Book: {book.Title}");
            //    }
            //    else
            //        Console.WriteLine("No Books Found");

            //}
            #endregion

            #region Q3 [Member with id 1 Want To Borrow The Book With Id 2 And He Will Return it After 5 Days]

            //int memberId = 1;
            //int bookId = 2;
            //int borrowDays = 5;
            //bool result =LoansManagement.BorrowBook(memberId, bookId, borrowDays, dbContext);
            //if(result) 
            //    Console.WriteLine("Book Borrowed Successfully");
            //else
            //    Console.WriteLine("Book Borrowing Failed");


            #endregion

            #region Q4 [After 10 Days Member with id 1 Returned The Book]
            //int memberId = 1;
            //int bookId = 2;

            //bool result = LoansManagement.ReturnBook(memberId, bookId,dbContext);

            //if (result)
            //    Console.WriteLine("Book Returned Succefully");
            //else
            //    Console.WriteLine("Return Failed");

            #endregion

            #region Q5 [Retrieve all members who currently have active loans (i.e., loans that have not yet been returned)]

            //var membersWithActiveLoans = dbContext.Members
            //    .Where(m => dbContext.MemberLoans.Any(ml => ml.MemberId == m.Id && ml.ReturnDate==null))
            //    .ToList();

            //foreach (var member in membersWithActiveLoans)
            //    Console.WriteLine(member.Name);

            #endregion

            #endregion

        }
    }
}
