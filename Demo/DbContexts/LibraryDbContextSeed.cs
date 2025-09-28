using Demo.Helper;
using Demo.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DbContexts
{
    internal class LibraryDbContextSeed
    {
        public static bool Seed(LibraryDbContext dbContext)
        {
            try
            {
                dbContext.Database.Migrate();
                bool hasAuthors = dbContext.Authors.Any();
                bool hasCategories = dbContext.Categories.Any();
                bool hasBooks = dbContext.Books.Any();
                bool hasMembers = dbContext.Members.Any();

                if (hasAuthors && hasCategories && hasBooks && hasMembers) return false;

                if (! hasAuthors)
                {
                    var Authors= JsonSeeder.loadingDataFromJsonFile<Author>("files/Authors.json");
                    dbContext.Authors.AddRange(Authors);
                }
                if (!hasCategories)
                {
                    var Categories = JsonSeeder.loadingDataFromJsonFile<Category>("files/Categories.json");
                    dbContext.Categories.AddRange(Categories);
                }
                dbContext.SaveChanges();
                if (!hasBooks)
                {
                    var Books = JsonSeeder.loadingDataFromJsonFile<Book>("files/Books.json");
                    dbContext.Books.AddRange(Books);
                }
                if (!hasMembers)
                {
                    var Members = JsonSeeder.loadingDataFromJsonFile<Member>("files/Members.json");
                    dbContext.Members.AddRange(Members);
                }

                int RowsAffected = dbContext.SaveChanges();
                return RowsAffected > 0;


            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }

        }

    }
}
