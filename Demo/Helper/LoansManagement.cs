using Demo.DbContexts;
using Demo.Models;
using Demo.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Helper
{
    internal static class LoansManagement
    {
        public static bool BorrowBook(int memberId, int bookId, int borroDays, LibraryDbContext dbContext)
        {
            using var transaction = dbContext.Database.BeginTransaction();
            try
            {
                var member = dbContext.Members.Find(memberId);
                if (member == null || member.Status == MemberStatus.Suspended) return false;


                var book = dbContext.Books.Find(bookId);
                if (book == null || book.AvailableCopies == 0) return false;


                var loan = new Loan();
                dbContext.Loans.Add(loan);

                var memberLoans = new MemberLoans()
                {
                    BookId = bookId,
                    MemberId = memberId,
                    Loan = loan,
                    DueDate = DateTime.Now.AddDays(borroDays)
                };
                dbContext.MemberLoans.Add(memberLoans);
                book.AvailableCopies -= 1;
                dbContext.SaveChanges();
                transaction.Commit();
                return true;
            }
            catch (Exception)
            {
                transaction.Rollback();
                return false;
            }
        }

        public static bool ReturnBook(int memberId, int bookId, LibraryDbContext dbContext)
        {
            var memberLoans=dbContext.MemberLoans.Include(x=>x.Loan)
                .Include(x=>x.Book)
                .FirstOrDefault(x=>x.MemberId == memberId && x.BookId == bookId && x.ReturnDate == null);
            if (memberLoans == null) return false;

            memberLoans.ReturnDate= DateTime.Now;

            memberLoans.Book.AvailableCopies += 1;

            if(memberLoans.ReturnDate.Value.Date > memberLoans.DueDate.Date)
            {
                var OverDueDays = (memberLoans.ReturnDate.Value - memberLoans.DueDate.Date).Days;
                decimal dailyFine = 0.1m * memberLoans.Book.Price;
                var fine = new Fine()
                {
                    Amount = dailyFine * OverDueDays,
                    Loan =memberLoans.Loan

                }; 
                dbContext.Fines.Add(fine);
                memberLoans.Loan.Status = LoanStatus.Overdue;
                var member = dbContext.Members.FirstOrDefault(x => x.Id == memberLoans.MemberId);
                member.Status = MemberStatus.Suspended;


            }
            else
            {
                memberLoans.Loan.Status= LoanStatus.Returned;
            }
            dbContext.SaveChanges();
            return true;


        } 
    }
}
