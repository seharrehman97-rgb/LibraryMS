using System;

namespace LibraryMS.Models
{
    public class Book
    {
        public int    BookId          { get; set; }
        public string Title           { get; set; }
        public string Author          { get; set; }
        public string ISBN            { get; set; }
        public string Genre           { get; set; }
        public int    TotalCopies     { get; set; }
        public int    AvailableCopies { get; set; }
        public int    PublishedYear   { get; set; }
        public string Publisher       { get; set; }
    }

    public class Member
    {
        public int    MemberId  { get; set; }
        public string Name      { get; set; }
        public string Email     { get; set; }
        public string Phone     { get; set; }
        public DateTime JoinDate { get; set; }
        public bool   IsActive  { get; set; }
    }

    public class Transaction
    {
        public int      TransId      { get; set; }
        public int      BookId       { get; set; }
        public int      MemberId     { get; set; }
        public string   BookTitle    { get; set; }
        public string   MemberName   { get; set; }
        public DateTime IssueDate    { get; set; }
        public DateTime DueDate      { get; set; }
        public DateTime? ReturnDate  { get; set; }
        public string   Status       { get; set; }  // "Issued" | "Returned" | "Overdue"
        public decimal  FineAmount   { get; set; }
    }

    public class User
    {
        public int    UserId   { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }  // plain-text for demo; hash in production
        public string Role     { get; set; }  // "Admin" | "Staff"
    }
}
