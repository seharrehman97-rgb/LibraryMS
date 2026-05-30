# 📚 Library Management System
### Built with C# · WinForms · .NET 8 · Visual Studio 2022

---

## 🎨 UI Preview

A beautiful **deep plum + lavender + soft violet** themed desktop app with:
- Custom rounded panels, styled buttons & inputs
- Gradient login screen with decorative circles
- Sidebar navigation with hover effects
- Colour-coded status badges (green/amber/red)
- Alternating row colours in all grids

---

## 🚀 How to Open in Visual Studio

1. **Open Visual Studio 2022**
2. Go to **File → Open → Project/Solution**
3. Browse to the `LibraryMS` folder and select **`LibraryMS.csproj`**
4. Press **F5** to build and run

> **Requirements:** .NET 8 SDK + Windows (WinForms is Windows-only)

---

## 🔑 Demo Login Credentials

| Username | Password  | Role  |
|----------|-----------|-------|
| admin    | admin123  | Admin |
| staff    | staff123  | Staff |

---

## 📂 Project Structure

```
LibraryMS/
│
├── Program.cs                  ← Entry point
│
├── Models/
│   └── Models.cs               ← Book, Member, Transaction, User
│
├── Data/
│   └── DataStore.cs            ← In-memory store + business logic
│                                 (swap for EF Core + SQLite later)
│
├── Helpers/
│   ├── Theme.cs                ← All colours and fonts in one place
│   └── UIControls.cs           ← RoundedPanel, StyledButton, StyledTextBox, StatCard
│
├── Forms/
│   ├── LoginForm.cs            ← Beautiful gradient login screen
│   ├── MainForm.cs             ← Shell with sidebar navigation
│   ├── DashboardPage.cs        ← Stat cards + recent transactions
│   ├── BooksPage.cs            ← Full CRUD for books
│   ├── MembersPage.cs          ← Full CRUD for members
│   ├── IssuePage.cs            ← Issue & return workflow
│   └── TransactionsPage.cs     ← Transaction history with filter
│
└── LibraryMS.csproj
```

---

## ✨ Features

| Module            | Features                                                      |
|-------------------|---------------------------------------------------------------|
| 🔐 Login          | Username + password auth, role-based (Admin/Staff)           |
| 🏠 Dashboard      | Live stat cards, recent transactions grid                     |
| 📖 Books          | Add / Edit / Delete / Search books, availability tracking     |
| 👥 Members        | Add / Edit / Delete / Search members, active/inactive toggle  |
| 🔄 Issue/Return   | Issue book by ID, return by transaction ID, auto fine calc    |
| 📋 Transactions   | Full history, filter by status, fine summary                  |

---

## 🗄 Adding a Real Database (Optional Upgrade)

1. Install packages:
   ```
   dotnet add package Microsoft.EntityFrameworkCore.Sqlite
   dotnet add package Microsoft.EntityFrameworkCore.Tools
   ```

2. Create `Data/LibraryContext.cs`:
   ```csharp
   public class LibraryContext : DbContext
   {
       public DbSet<Book>        Books        { get; set; }
       public DbSet<Member>      Members      { get; set; }
       public DbSet<Transaction> Transactions { get; set; }
       public DbSet<User>        Users        { get; set; }

       protected override void OnConfiguring(DbContextOptionsBuilder o)
           => o.UseSqlite("Data Source=library.db");
   }
   ```

3. Replace calls to `DataStore.*` with `LibraryContext` queries.

---

## 🎨 Changing the Colour Theme

All colours are in **`Helpers/Theme.cs`** — just change the values:

```csharp
public static Color SidebarBg  = Color.FromArgb(58, 30, 90);   // deep plum
public static Color Accent      = Color.FromArgb(180, 120, 255); // soft violet
public static Color Success     = Color.FromArgb(100, 200, 150); // mint green
```

---

## 👥 Partner Task Split

| Partner A (Backend)             | Partner B (Frontend/UI)              |
|---------------------------------|--------------------------------------|
| DataStore.cs — business logic   | Theme.cs — colours & fonts           |
| Models.cs — data classes        | UIControls.cs — custom controls      |
| Add EF Core / SQLite later      | LoginForm, MainForm layout           |
| Authentication logic            | BooksPage, MembersPage forms         |
| Fine calculation                | IssuePage, TransactionsPage UI       |

---

## 📋 Fine Rules

- **14 days** lending period
- **Rs. 5 per day** overdue fine
- Fine shown in orange on return, highlighted red in transactions

---

*Built with ❤ using C# WinForms — swap the in-memory DataStore for EF Core when ready for production.*
