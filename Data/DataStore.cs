using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using LibraryMS.Models;

namespace LibraryMS.Data
{
    public static class DataStore
    {
        // Engine Initialization: Verifies relational schema structures and seeds initial state records
        public static void InitializeDatabase()
        {
            using var db = new LibraryContext();

            // Recreates the database file and schema automatically if it does not exist on disk
            db.Database.EnsureCreated();

            // Seed Data Pipeline: populates tables if they are empty
            if (!db.Books.Any())
            {
                db.Books.AddRange(new List<Book>
                {
                    new Book { Title="The Great Gatsby",        Author="F. Scott Fitzgerald", ISBN="9780743273565", Genre="Classic",   TotalCopies=5, AvailableCopies=3, PublishedYear=1925, Publisher="Scribner" },
                    new Book { Title="To Kill a Mockingbird",   Author="Harper Lee",          ISBN="9780061935466", Genre="Fiction",   TotalCopies=4, AvailableCopies=4, PublishedYear=1960, Publisher="HarperCollins" },
                    new Book { Title="1984",                    Author="George Orwell",       ISBN="9780451524935", Genre="Dystopian", TotalCopies=6, AvailableCopies=5, PublishedYear=1949, Publisher="Penguin" }
                });
                db.SaveChanges();
            }

            if (!db.Members.Any())
            {
                db.Members.AddRange(new List<Member>
                {
                    new Member { Name="Alice Johnson", Email="alice@email.com", Phone="03001234567", JoinDate=DateTime.Today.AddMonths(-6), IsActive=true  },
                    new Member { Name="Bob Smith",     Email="bob@email.com",   Phone="03009876543", JoinDate=DateTime.Today.AddMonths(-2), IsActive=true  }
                });
                db.SaveChanges();
            }

            if (!db.Transactions.Any())
            {
                db.Transactions.AddRange(new List<Transaction>
                {
                    new Transaction { BookId=1, MemberId=1, BookTitle="The Great Gatsby",      MemberName="Alice Johnson", IssueDate=DateTime.Today.AddDays(-10), DueDate=DateTime.Today.AddDays(4),  Status="Issued"   },
                    new Transaction { BookId=3, MemberId=2, BookTitle="1984",                  MemberName="Bob Smith",     IssueDate=DateTime.Today.AddDays(-20), DueDate=DateTime.Today.AddDays(-6), Status="Overdue", FineAmount=30m }
                });
                db.SaveChanges();
            }

            if (!db.Users.Any())
            {
                db.Users.AddRange(new List<User>
                {
                    new User { Username="admin", Password="admin123", Role="Admin" },
                    new User { Username="staff", Password="staff123", Role="Staff" }
                });
                db.SaveChanges();
            }
        }

        // Exposed Properties: Dynamically queries database collections to ensure the UI views stay fresh
        public static List<Book> Books => new LibraryContext().Books.AsNoTracking().ToList();
        public static List<Member> Members => new LibraryContext().Members.AsNoTracking().ToList();
        public static List<Transaction> Transactions => new LibraryContext().Transactions.AsNoTracking().ToList();
        public static List<User> Users => new LibraryContext().Users.AsNoTracking().ToList();

        // ── Books Data Persistence ──
        public static void AddBook(Book b)
        {
            using var db = new LibraryContext();
            db.Books.Add(b);
            db.SaveChanges();
        }

        public static void UpdateBook(Book b)
        {
            using var db = new LibraryContext();
            db.Books.Update(b);
            db.SaveChanges();
        }

        public static void DeleteBook(int id)
        {
            using var db = new LibraryContext();
            var book = db.Books.Find(id);
            if (book != null)
            {
                db.Books.Remove(book);
                db.SaveChanges();
            }
        }

        // ── Members Data Persistence ──
        public static void AddMember(Member m)
        {
            using var db = new LibraryContext();
            db.Members.Add(m);
            db.SaveChanges();
        }

        public static void UpdateMember(Member m)
        {
            using var db = new LibraryContext();
            db.Members.Update(m);
            db.SaveChanges();
        }

        public static void DeleteMember(int id)
        {
            using var db = new LibraryContext();
            var member = db.Members.Find(id);
            if (member != null)
            {
                db.Members.Remove(member);
                db.SaveChanges();
            }
        }

        // ── Transactions Loan Processing Business Logic ──
        public static bool IssueBook(int bookId, int memberId, out string error)
        {
            error = "";
            using var db = new LibraryContext();

            var book = db.Books.FirstOrDefault(b => b.BookId == bookId);
            if (book == null) { error = "Book not found."; return false; }
            if (book.AvailableCopies < 1) { error = "No copies available."; return false; }

            var member = db.Members.FirstOrDefault(m => m.MemberId == memberId);
            if (member == null) { error = "Member not found."; return false; }

            book.AvailableCopies--;

            db.Transactions.Add(new Transaction
            {
                BookId = bookId,
                MemberId = memberId,
                BookTitle = book.Title,
                MemberName = member.Name,
                IssueDate = DateTime.Today,
                DueDate = DateTime.Today.AddDays(14),
                Status = "Issued"
            });

            db.SaveChanges();
            return true;
        }

        public static bool ReturnBook(int transId, out string error)
        {
            error = "";
            using var db = new LibraryContext();

            var t = db.Transactions.FirstOrDefault(x => x.TransId == transId);
            if (t == null || t.Status == "Returned") { error = "Transaction not found or already returned."; return false; }

            var book = db.Books.FirstOrDefault(b => b.BookId == t.BookId);
            if (book != null) book.AvailableCopies++;

            t.ReturnDate = DateTime.Today;
            t.Status = "Returned";

            if (DateTime.Today > t.DueDate)
                t.FineAmount = (decimal)(DateTime.Today - t.DueDate).Days * 5m;

            db.SaveChanges();
            return true;
        }

        public static void RefreshOverdueStatus()
        {
            using var db = new LibraryContext();
            var activeLoans = db.Transactions.Where(x => x.Status == "Issued" && DateTime.Today > x.DueDate).ToList();

            foreach (var t in activeLoans)
            {
                t.Status = "Overdue";
                t.FineAmount = (decimal)(DateTime.Today - t.DueDate).Days * 5m;
            }

            if (activeLoans.Any())
            {
                db.SaveChanges();
            }
        }

        public static User Authenticate(string username, string password)
        {
            using var db = new LibraryContext();
            return db.Users.FirstOrDefault(u => u.Username == username && u.Password == password)!;
        }

        // ── Live Analytical Metrics ──
        public static int TotalBooks => new LibraryContext().Books.Sum(b => b.TotalCopies);
        public static int TotalMembers => new LibraryContext().Members.Count(m => m.IsActive);
        public static int BooksIssued => new LibraryContext().Transactions.Count(t => t.Status != "Returned");
        public static int OverdueCount => new LibraryContext().Transactions.Count(t => t.Status == "Overdue");
    }
}