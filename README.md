# 🎓 E-Learning System (.NET C#)

A simple web-based E-Learning platform built with ASP.NET MVC where students can learn online and teachers can upload educational content.

## 📋 Features

- **Video Lectures** - Subject-wise organized video content
- **Study Materials** - Download notes and resources
- **Quiz System** - Create and attempt quizzes
- **Role-based Access** - Student and Teacher roles
- **Responsive Design** - Bootstrap-powered UI
- **User Authentication** - Login/Register system

## 🏗️ Technology Stack

- **Framework**: ASP.NET MVC (.NET Framework)
- **Language**: C#
- **Database**: SQL Server
- **ORM**: Entity Framework
- **Frontend**: HTML, CSS, Bootstrap, JavaScript
- **Authentication**: ASP.NET Identity

## 📁 Project Structure

```
elearning/
├── Models/
│   ├── User.cs
│   ├── Role.cs
│   ├── Subject.cs
│   ├── VideoLecture.cs
│   ├── StudyMaterial.cs
│   ├── Quiz.cs
│   ├── Question.cs
│   └── Result.cs
├── Controllers/
│   ├── HomeController.cs
│   ├── AuthController.cs
│   ├── LectureController.cs
│   ├── MaterialController.cs
│   ├── QuizController.cs
│   └── TeacherController.cs
├── Views/
│   ├── Shared/
│   │   ├── _Layout.cshtml
│   │   └── _Footer.cshtml
│   ├── Home/
│   ├── Auth/
│   └── [Other Views]
├── App_Data/
├── Content/
├── Scripts/
└── Web.config
```

## 🚀 Getting Started

### Prerequisites
- Visual Studio 2019 or later
- .NET Framework 4.7.2+
- SQL Server Express
- NuGet Package Manager

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/myy475855-code/elearning.git
   cd elearning
   ```

2. **Open in Visual Studio**
   - Open `elearning.sln` in Visual Studio

3. **Configure Database**
   - Update connection string in `Web.config`
   - Run migrations: `Update-Database` in Package Manager Console

4. **Run Application**
   - Press `F5` or click Run

## 🎨 Layout Structure

### Navbar
- **Left**: Institute Logo
- **Right**: Home | Video Lectures | Study Material | Get Started

### Footer
- Institute name
- Contact information
- Copyright

## 👥 User Roles

### Student
- ✅ View video lectures
- ✅ Download study materials
- ✅ Attempt quizzes
- ✅ View results

### Teacher
- ✅ Upload video lectures
- ✅ Upload study materials
- ✅ Create quizzes
- ✅ Manage content

## 📚 Main Pages

| Page | Description |
|------|-------------|
| Home | Welcome intro, quick access blocks |
| Video Lectures | Subject-wise lectures with player |
| Study Material | Download notes/resources |
| Quiz | Attempt and view results |
| Teacher Dashboard | Upload & manage content |
| Login/Register | Authentication |

## 🔒 Access Control

| User Type | Permissions |
|-----------|-------------|
| Guest | View home page only |
| Student | View & attempt learning content |
| Teacher | Upload & manage content |

## 📧 Contact

For issues or questions, please create an issue on GitHub.

---

**Version**: 1.0  
**License**: MIT
