# 🎓 E-Learning System - ASP.NET MVC (.NET C#)

A comprehensive web-based E-Learning platform where students can access educational content and teachers can manage courses, lectures, study materials, and quizzes.

## 📋 Table of Contents

- [Features](#features)
- [Technology Stack](#technology-stack)
- [Project Structure](#project-structure)
- [Database Schema](#database-schema)
- [Setup Instructions](#setup-instructions)
- [User Roles & Permissions](#user-roles--permissions)
- [API & Controller Overview](#api--controller-overview)

---

## ✨ Features

### 🏠 **Home Page**
- Institute introduction video
- Welcome message
- Quick access blocks (Lectures, Materials, Quiz)

### 🎥 **Video Lectures Module**
- Subject-wise organized lectures
- Video player integration
- YouTube link support
- Teacher information display
- Student view-only access

### 📚 **Study Materials Module**
- Subject-wise notes organization
- PDF/DOC file downloads
- File management and descriptions

### ❓ **Quiz Module**
- Multiple-choice questions
- Subject-based organization
- Quiz attempts and results tracking
- Score calculation

### 🔐 **Authentication System**
- Student registration & login
- Teacher registration & login
- Role-based access control
- Secure password handling

### 👨‍🏫 **Teacher Dashboard**
- Upload video lectures
- Upload study materials
- Create quizzes with questions
- Manage content (edit/delete)
- Content analytics

### 📊 **Subject Management**
- Centralized subject administration
- Example subjects: Programming Fundamentals, Database Systems, Web Development

---

## 🛠️ Technology Stack

| Component | Technology |
|-----------|-----------|
| **Framework** | ASP.NET MVC 5 (.NET Framework 4.7.2+) |
| **Language** | C# |
| **Database** | SQL Server 2019+ |
| **ORM** | Entity Framework 6 |
| **Frontend** | HTML5, CSS3, Bootstrap 4 |
| **Scripting** | JavaScript (Vanilla JS) |
| **Authentication** | ASP.NET Identity |

---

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
│   ├── QuizAttempt.cs
│   └── Result.cs
│
├── Controllers/
│   ├── HomeController.cs
│   ├── AuthController.cs
│   ├── LectureController.cs
│   ├── MaterialController.cs
│   ├── QuizController.cs
│   └── TeacherController.cs
│
├── Views/
│   ├── Shared/
│   │   ├── _Layout.cshtml          (Navbar & Footer)
│   │   ├── _LoginLayout.cshtml     (Auth pages layout)
│   │   └── _Footer.cshtml
│   ├── Home/
│   │   └── Index.cshtml
│   ├── Auth/
│   │   ├── Login.cshtml
│   │   ├── RegisterStudent.cshtml
│   │   └── RegisterTeacher.cshtml
│   ├── Lecture/
│   │   ├── Index.cshtml
│   │   └── Details.cshtml
│   ├── Material/
│   │   └── Index.cshtml
│   ├── Quiz/
│   │   ├── Index.cshtml
│   │   ├── Attempt.cshtml
│   │   └── Results.cshtml
│   └── Teacher/
│       ├── Dashboard.cshtml
│       ├── UploadLecture.cshtml
│       ├── UploadMaterial.cshtml
│       └── CreateQuiz.cshtml
│
├── Data/
│   ├── ELearningContext.cs         (DbContext)
│   └── Migrations/
│
├── Content/
│   ├── css/
│   │   └── style.css
│   ├── js/
│   │   └── main.js
│   └── bootstrap/
│
├── Web.config
├── Global.asax
└── packages.config
```

---

## 🗄️ Database Schema

### **Users Table**
```sql
Users
├── UserId (PK)
├── FirstName
├── LastName
├── Email (Unique)
├── PasswordHash
├── RoleId (FK)
├── IsActive
├── CreatedDate
└── UpdatedDate
```

### **Roles Table**
```sql
Roles
├── RoleId (PK)
├── RoleName (Student, Teacher)
└── Description
```

### **Subjects Table**
```sql
Subjects
├── SubjectId (PK)
├── SubjectName
├── Description
└── CreatedDate
```

### **VideoLectures Table**
```sql
VideoLectures
├── LectureId (PK)
├── Title
├── SubjectId (FK)
├── TeacherId (FK)
├── VideoUrl
├── IsYouTubeLink
├── Description
├── CreatedDate
└── UpdatedDate
```

### **StudyMaterials Table**
```sql
StudyMaterials
├── MaterialId (PK)
├── Title
├── SubjectId (FK)
├── TeacherId (FK)
├── FilePath
├── FileType (PDF, DOC, DOCX)
├── Description
├── CreatedDate
└── UpdatedDate
```

### **Quizzes Table**
```sql
Quizzes
├── QuizId (PK)
├── Title
├── SubjectId (FK)
├── TeacherId (FK)
├── TotalQuestions
├── PassingScore
├── CreatedDate
└── UpdatedDate
```

### **Questions Table**
```sql
Questions
├── QuestionId (PK)
├── QuizId (FK)
├── QuestionText
├── OptionA
├── OptionB
├── OptionC
├── OptionD
├── CorrectAnswer (A, B, C, D)
└── CreatedDate
```

### **QuizAttempts & Results Table**
```sql
Results
├── ResultId (PK)
├── StudentId (FK)
├── QuizId (FK)
├── Score
├── TotalQuestions
├── Percentage
├── IsPassed
├── AttemptDate
└── UpdatedDate
```

---

## 🔧 Setup Instructions

### **Prerequisites**
- Visual Studio 2019 or later
- .NET Framework 4.7.2 or higher
- SQL Server 2019 or later
- NuGet Package Manager

### **Installation Steps**

1. **Clone Repository**
   ```bash
   git clone https://github.com/myy475855-code/elearning.git
   cd elearning
   ```

2. **Create Web Project**
   - Open Visual Studio
   - File → New → Project → ASP.NET Web Application (.NET Framework)
   - Select MVC template

3. **Install NuGet Packages**
   ```bash
   Install-Package EntityFramework -Version 6.4.4
   Install-Package Microsoft.AspNet.Identity.EntityFramework
   Install-Package Microsoft.AspNet.Identity.Owin
   Install-Package Microsoft.Owin.Host.SystemWeb
   ```

4. **Configure Database Connection**
   - Update `Web.config` connection string
   ```xml
   <connectionStrings>
     <add name="ELearningContext" 
          connectionString="Server=YOUR_SERVER;Database=ELearningDB;Integrated Security=true;" 
          providerName="System.Data.SqlClient" />
   </connectionStrings>
   ```

5. **Create Database & Run Migrations**
   ```bash
   Enable-Migrations
   Add-Migration InitialCreate
   Update-Database
   ```

6. **Run Application**
   - Press `F5` or click Run

---

## 👥 User Roles & Permissions

### **Guest User**
- ✅ View Home Page
- ✅ View navbar with Login/Register link
- ❌ Access Learning Content
- ❌ Upload Content

### **Student**
- ✅ Login/Register
- ✅ Watch Video Lectures
- ✅ Download Study Materials
- ✅ Attempt Quizzes
- ✅ View Quiz Results
- ❌ Upload/Delete Content
- ❌ Access Teacher Dashboard

### **Teacher**
- ✅ Login/Register as Teacher
- ✅ Upload Video Lectures
- ✅ Upload Study Materials
- ✅ Create Quizzes & Questions
- ✅ Manage Content (Edit/Delete)
- ✅ Access Teacher Dashboard
- ✅ View Upload Analytics
- ❌ Take Quizzes (different role)

---

## 🎮 API & Controller Overview

### **HomeController**
- `Index()` - Display home page with institute video

### **AuthController**
- `Login()` - Login page & authentication
- `RegisterStudent()` - Student registration
- `RegisterTeacher()` - Teacher registration
- `Logout()` - User logout

### **LectureController**
- `Index()` - List all lectures (subject-wise)
- `Details(id)` - Display lecture details with video player

### **MaterialController**
- `Index()` - List all study materials (subject-wise)
- `Download(id)` - Download file

### **QuizController**
- `Index()` - List available quizzes
- `Attempt(id)` - Start quiz attempt
- `Submit()` - Submit quiz answers
- `Results(id)` - View quiz results

### **TeacherController**
- `Dashboard()` - Teacher dashboard
- `UploadLecture()` - Upload new lecture
- `UploadMaterial()` - Upload study material
- `CreateQuiz()` - Create new quiz
- `AddQuestion(quizId)` - Add questions to quiz
- `EditLecture(id)` - Edit lecture
- `DeleteLecture(id)` - Delete lecture
- `ManageContent()` - View/manage all content

---

## 📐 Navbar Layout

```
┌─────────────────────────────────────────────────────────┐
│  [Institute Logo]    Home | Lectures | Materials | ...   │
└─────────────────────────────────────────────────────────┘
```

**Left Side:**
- Institute Logo/Name

**Right Side Menu (Before Login):**
- Home
- Video Lectures
- Study Material
- Get Started (Login/Register)

**Right Side Menu (After Login - Student):**
- Home
- Video Lectures
- Study Material
- Quiz
- Profile
- Logout

**Right Side Menu (After Login - Teacher):**
- Home
- Video Lectures
- Study Material
- Dashboard ⭐
- Upload Lecture
- Upload Notes
- Create Quiz
- Profile
- Logout

---

## 📝 License

This project is open source and available under the MIT License.

---

## 👨‍💻 Author

**MyY475855-Code**  
GitHub: [@myy475855-code](https://github.com/myy475855-code)

---

## 📧 Support

For issues or questions, please open an issue on GitHub or contact the development team.

---

**Happy Learning! 🚀**
