using System;
using System.Collections.Generic;
using System.Linq;
using LibraryMS.Models;

namespace LibraryMS.Data
{
    [cite_start]// Data Access Layer: In-memory simulation repository managing persistence collections [cite: 24]
    public static class DataStore
    {
        // Auto-increment sequence identity trackers for seed data sync
        private static int _bookId = 4, _memberId = 3, _transId = 3;

        public static List<Book> Books { get; } = new()
        {
            new Book { BookId=1, Title="The Great Gatsby",        Author="F. Scott Fitzgerald", ISBN="9780743273565", Genre="Classic",   TotalCopies=5, AvailableCopies=3, PublishedYear=1925, Publisher="Scribner" },
            new Book { BookId=2, Title="To Kill a Mockingbird",   Author="Harper Lee",          ISBN="9780061935466", Genre="Fiction",   TotalCopies=4, AvailableCopies=4, PublishedYear=1960, Publisher="HarperCollins" },
            new Book { BookId=3, Title="1984",                    Author="George Orwell",       ISBN="9780451524935", Genre="Dystopian", TotalCopies=6, AvailableCopies=5, PublishedYear=1949, Publisher="Penguin" },
        };

        public static List<Member> Members { get; } = new()
        {
            new Member { MemberId=1, Name="Alice Johnson", Email="alice@email.com", Phone="03001234567", JoinDate=DateTime.Today.AddMonths(-6), IsActive=true  },
            new Member { MemberId=2, Name="Bob Smith",     Email="bob@email.com",   Phone="03009876543", JoinDate=DateTime.Today.AddMonths(-2), IsActive=true  },
        };

        public static List<Transaction> Transactions { get; } = new()
        {
            new Transaction { TransId=1, BookId=1, MemberId=1, BookTitle="The Great Gatsby",      MemberName="Alice Johnson", IssueDate=DateTime.Today.AddDays(-10), DueDate=DateTime.Today.AddDays(4),  Status="Issued"   },
            new Transaction { TransId=2, BookId=3, MemberId=2, BookTitle="1984",                  MemberName="Bob Smith",     IssueDate=DateTime.Today.AddDays(-20), DueDate=DateTime.Today.AddDays(-6), Status="Overdue", FineAmount=30m },
        };

        public static List<User> Users { get; } = new()
        {
            new User { UserId=1, Username="admin", Password="admin123", Role="Admin" },
            new User { UserId=2, Username="staff", Password="staff123", Role="Staff" },
        };

        // ── Books CRUD Operations ──
        public static void AddBook(Book b) { b.BookId = ++_bookId; Books.Add(b); }
        public static void UpdateBook(Book b) { var i = Books.FindIndex(x => x.BookId == b.BookId); if (i >= 0) Books[i] = b; }
        public static void DeleteBook(int id) { Books.RemoveAll(x => x.BookId == id); }

        // ── Members CRUD Operations ──
        public static void AddMember(Member m) { m.MemberId = ++_memberId; Members.Add(m); }
        public static void UpdateMember(Member m) { var i = Members.FindIndex(x => x.MemberId == m.MemberId); if (i >= 0) Members[i] = m; }
        public static void DeleteMember(int id) { Members.RemoveAll(x => x.MemberId == id); }

        [cite_start]// Method Purpose: Validates inventory constraints and registers a dynamic tracking loan transaction [cite: 13, 25]
        public static bool IssueBook(int bookId, int memberId, out string error)
        {
            error = "";
            var book = Books.FirstOrDefault(b => b.BookId == bookId);
            if (book == null) { error = "Book not found."; return false; }

            [cite_start]// Business Rule: Restrict checkout transactions if remaining available inventory is zero [cite: 7]
            if (book.AvailableCopies < 1) { error = "No copies available."; return false; }

            var member = Members.FirstOrDefault(m => m.MemberId == memberId);
            if (member == null) { error = "Member not found."; return false; }

            book.AvailableCopies--;
            Transactions.Add(new Transaction
            {
                TransId = ++_transId,
                BookId = bookId,
                MemberId = memberId,
                BookTitle = book.Title,
                MemberName = member.Name,
                IssueDate = DateTime.Today,
                DueDate = DateTime.Today.AddDays(14), // Policy Constraint: Standard 14-day allocation timeline
                Status = "Issued"
            });
            return true;
        }

        [cite_start]// Method Purpose: Reverses stock deduction and evaluates financial fine balances chronologically 
        public static bool ReturnBook(int transId, out string error)
        {
            error = "";
            var t = Transactions.FirstOrDefault(x => x.TransId == transId);
            if (t == null || t.Status == "Returned") { error = "Transaction not found or already returned."; return false; }
            var book = Books.FirstOrDefault(b => b.BookId == t.BookId);
            if (book != null) book.AvailableCopies++;

            t.ReturnDate = DateTime.Today;
            t.Status = "Returned";

            [cite_start]// Complex Logic: Calculates accumulation fee based on day intervals surpassed past target due date 
            if (DateTime.Today > t.DueDate)
                t.FineAmount = (decimal)(DateTime.Today - t.DueDate).Days * 5m; // Penalty Assessment: Rs.5 per overdue day
            return true;
        }

        [cite_start]// Processing Engine: Re-evaluates states to sync overdue collections during program startup pipelines 
        public static void RefreshOverdueStatus()
        {
            foreach (var t in Transactions.Where(x => x.Status == "Issued" && DateTime.Today > x.DueDate))
            {
                t.Status = "Overdue";
                t.FineAmount = (decimal)(DateTime.Today - t.DueDate).Days * 5m;
            }
        }

        [cite_start]// Security Service: Validates match criteria against internal credential directory profiles [cite: 16]
        public static User Authenticate(string username, string password)
            => Users.FirstOrDefault(u => u.Username == username && u.Password == password);

        [cite_start]// ── Dashboard Metrics Properties (Analytical Interface View Summaries) ── [cite: 18]
        public static int TotalBooks => Books.Sum(b => b.TotalCopies);
        public static int TotalMembers => Members.Count(m => m.IsActive);
        public static int BooksIssued => Transactions.Count(t => t.Status != "Returned");
        public static int OverdueCount => Transactions.Count(t => t.Status == "Overdue");
    }
}