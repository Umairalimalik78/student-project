# 🎓 Student Management System

A fully functional **Student Management System** built as a Windows Forms desktop application using C# and SQL Server. It allows administrators to add, view, update, search, and delete student records through a clean multi-form GUI — all backed by a local SQL Server database (`DSULMS`).

---

## 📸 Preview

> <img width="1002" height="560" alt="image" src="https://github.com/user-attachments/assets/1e5ba4a2-c2e0-4b0e-bcd7-abd21d50e0bf" />

---

## ✨ Features

- ➕ **Add New Student** — Register students with Name, Phone, Address, Email, Semester & GPA via a dedicated form (Form2)
- 📋 **View All Students** — Display all student records in a live DataGridView on load
- 🔍 **Real-Time Search** — Instantly filter students by Name or Phone number as you type
- ✏️ **Update Student Record** — Enter a Student ID to auto-populate their data and update any field via a dedicated Update form (`FormUpdateStudent`)
- 🗑️ **Delete Student** — Double-click any row in the grid to delete that student with a confirmation dialog
- 🔄 **Auto Grid Refresh** — DataGridView automatically reloads after every add, update, or delete operation
- ✅ **Error Handling** — All database operations wrapped in try/catch with user-friendly error messages
- 🖥️ **Multi-Form Architecture** — Three separate forms for viewing, adding, and updating records

---

## 🛠️ Built With

| Technology | Purpose |
|---|---|
| **C# (.NET)** | Core application logic & Windows Forms UI |
| **Windows Forms (WinForms)** | Desktop GUI framework |
| **SQL Server (LocalDB)** | Database for storing student records |
| **ADO.NET (SqlConnection / SqlCommand)** | Database connectivity & parameterized queries |
| **Visual Studio** | IDE & project management |

---

## 🗄️ Database Schema

**Database:** `DSULMS`
**Table:** `Student`

```sql
CREATE TABLE Student (
    ID       INT PRIMARY KEY IDENTITY(1,1),
    Name     VARCHAR(100),
    Phone    VARCHAR(20),
    Address  VARCHAR(200),
    Email    VARCHAR(100),
    Semester VARCHAR(20),
    GPA      VARCHAR(10)
);
```

---

## 📁 Project Structure

```
student-project/
│
├── Form1.cs                  # Main form — DataGridView, search & delete logic
├── Form1.Designer.cs         # Auto-generated UI layout for Form1
├── Form1.resx                # Resources for Form1
├── Form2.cs                  # Add Student form — input fields & save logic
├── Form2.Designer.cs         # Auto-generated UI layout for Form2
├── Form2.resx                # Resources for Form2
├── FormUpdateStudent.cs      # Update Student form — fetch by ID & update record
├── FormUpdateStudent.resx    # Resources for FormUpdateStudent
├── Program.cs                # Application entry point
├── SQLQuery1.sql             # Database schema & queries
├── SQLQuery2.sql             # Additional SQL queries
├── student project.csproj    # Project file
├── student project.sln       # Solution file
├── Properties/               # Assembly & application properties
├── Resources/                # Embedded resources
└── bin/                      # Compiled output
```

---

## ⚙️ How It Works

**Form 1 — Dashboard:**
- Loads all student records into a DataGridView on startup
- Real-time search filters by Name or Phone as you type
- Double-clicking a row triggers a delete confirmation

**Form 2 — Add Student:**
- Opens from the "New Student" button on Form 1
- Accepts Name, Phone, Address, Email, Semester, and GPA
- Saves to SQL Server and auto-refreshes the main grid on close

**FormUpdateStudent — Update Record:**
- Opens from the "Update" button on Form 1
- Enter a Student ID to auto-populate all fields from the database
- Edit any field and click Update to save changes back to SQL Server

---

## 🚀 Getting Started

### Prerequisites

- [Visual Studio 2019 or later](https://visualstudio.microsoft.com/)
- .NET Framework (Windows Forms support)
- SQL Server LocalDB (included with Visual Studio)

### Run Locally

1. **Clone the repository**

```bash
git clone https://github.com/Umairalimalik78/student-project.git
```

2. **Open the solution in Visual Studio**

```
Open: student project.sln
```

3. **Set up the database**

- Open **SQL Server Object Explorer** in Visual Studio
- Connect to `(localdb)\MSSQLLocalDB`
- Create a new database named `DSULMS`
- Run `SQLQuery1.sql` to create the `Student` table

4. **Build & Run**

- Press `F5` or click **Start** in Visual Studio
- The application will launch as a Windows desktop app

---

## 👨‍💻 Author

**Umair Ali**

- GitHub: [@Umairalimalik78](https://github.com/Umairalimalik78)

---

<p align="center">Made with ❤️ by Umair Ali</p>
