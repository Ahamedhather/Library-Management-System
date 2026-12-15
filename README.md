 
# 📚 Library Management System (C# & MySQL)

## 📖 Project Overview

The **Library Management System (LMS)** is a desktop application developed using C#, Windows Forms, MySQL, and Guna.UI2.WinForms.

This system helps librarians manage books, issue books to users, and process returned books efficiently. It provides a user-friendly interface and simplifies daily library operations.

## ✨ Features

### 🔐 Login Management
- Secure user login.
- Username and password validation.
- Show/Hide password functionality.

### 📚 Book Management
- Add new books.
- Update existing book details.
- Delete books.
- View all available books.
- Display book information using DataGridView.
- Select records using DataGridView CellClick.

### 📕 Issue Book Management
- Issue books to library members.
- Enter member information.
- Select available books.
- Record issue dates.
- Update issue records.
- Delete issue records.
- View issued book details.

### 📗 Return Book Management
- Return issued books.
- Update return dates.
- View returned book records.
- Delete return records.
- Manage book return status.

### 📊 Dashboard
- Display total books.
- Display total registered users.
- Display total issued books.
- Navigate between management forms.

## 🛠️ Technologies Used

| Technology | Description |
|---|---|
| C# | Programming language |
| Windows Forms | Desktop application development |
| MySQL | Database management |
| Guna.UI2.WinForms | Modern UI components |
| Visual Studio 2022 | Development environment |
| XAMPP | MySQL database server |

## 📋 Project Forms

1. LoginForm
2. Dashboard
3. AddBooksForm
4. IssueBooksForm
5. ReturnBooksForm

## 🗄️ Database Structure

Database Name: `library_db`

### Tables

- `users` – Stores login and user information.
- `books` – Stores book details and availability status.
- `issues` – Stores book issuing and returning transactions.

## ⚙️ Prerequisites

Before running this project, install:

1. Visual Studio 2022.
2. .NET Framework compatible with your project.
3. XAMPP.
4. MySQL Server.
5. MySQL Connector/NET.
6. Guna.UI2.WinForms NuGet package.

## 🚀 Installation and Setup

### Step 1: Clone the Repository

```bash
git clone https://github.com/your-username/Library-Management-System.git
```

### Step 2: Open the Project

- Open Visual Studio 2022.
- Open the downloaded `.sln` file.
- Restore the required NuGet packages.

### Step 3: Configure MySQL Database

- Open XAMPP Control Panel.
- Start Apache and MySQL.
- Open phpMyAdmin.
- Create a database named `library_db`.
- Execute the SQL queries to create the required tables.

### Step 4: Configure Database Connection

Update the connection string in your C# code:

```csharp
string connectionString =
"server=localhost;database=library_db;uid=root;pwd=;";
```

Change the username and password according to your MySQL configuration.

### Step 5: Install Guna.UI2.WinForms

Open the Visual Studio NuGet Package Manager and install:

```powershell
Install-Package Guna.UI2.WinForms
```

### Step 6: Run the Application

- Build the solution.
- Start the application.
- Login using an existing account in the `users` table.
- Start managing library records.

## 🎥 YouTube Tutorial

Watch the Library Management System project tutorial:

[▶️ Library Management System – C# Project Tutorial](https://youtu.be/covp4_wPI0Y?si=pLAs3RNEovaThtu4)

## 📸 Screenshots

Add your project screenshots here:

- Login Form
- Dashboard
- Add Books Form
- Issue Books Form
- Return Books Form

## 🔮 Future Enhancements

- Student/member management.
- Book search functionality.
- Overdue book tracking.
- Automatic fine calculation.
- Reports and Excel export.
- Password hashing and improved authentication.
- Book availability notifications.

## 👨‍💻 Developer

**Project:** Library Management System  
**Language:** C#  
**Database:** MySQL  
**UI Framework:** Guna.UI2.WinForms

## 📄 License

This project is developed for educational purposes. You are welcome to use and modify it for learning and academic projects.
