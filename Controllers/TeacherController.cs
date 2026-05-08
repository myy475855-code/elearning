using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ELearning.Data;
using ELearning.Models;

namespace ELearning.Controllers
{
    [Authorize]
    public class TeacherController : Controller
    {
        private readonly ELearningContext _context = new ELearningContext();

        private bool IsTeacher()
        {
            return Session["UserRole"] != null && Session["UserRole"].ToString() == "Teacher";
        }

        public ActionResult Dashboard()
        {
            if (!IsTeacher())
                return RedirectToAction("Index", "Home");

            var teacherId = (int)Session["UserId"];
            var lectures = _context.VideoLectures.Where(l => l.TeacherId == teacherId).Count();
            var materials = _context.StudyMaterials.Where(m => m.TeacherId == teacherId).Count();
            var quizzes = _context.Quizzes.Where(q => q.TeacherId == teacherId).Count();

            ViewBag.LectureCount = lectures;
            ViewBag.MaterialCount = materials;
            ViewBag.QuizCount = quizzes;

            return View();
        }

        public ActionResult UploadLecture()
        {
            if (!IsTeacher())
                return RedirectToAction("Index", "Home");

            ViewBag.Subjects = _context.Subjects.OrderBy(s => s.SubjectName).ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UploadLecture(int subjectId, string title, string videoUrl, bool isYouTubeLink, string description)
        {
            if (!IsTeacher())
                return RedirectToAction("Index", "Home");

            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(videoUrl))
            {
                ModelState.AddModelError("", "Title and video URL are required.");
                ViewBag.Subjects = _context.Subjects.OrderBy(s => s.SubjectName).ToList();
                return View();
            }

            var teacherId = (int)Session["UserId"];
            var lecture = new VideoLecture
            {
                Title = title,
                SubjectId = subjectId,
                TeacherId = teacherId,
                VideoUrl = videoUrl,
                IsYouTubeLink = isYouTubeLink,
                Description = description,
                CreatedDate = DateTime.Now
            };

            _context.VideoLectures.Add(lecture);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Lecture uploaded successfully!";
            return RedirectToAction("Dashboard");
        }

        public ActionResult UploadMaterial()
        {
            if (!IsTeacher())
                return RedirectToAction("Index", "Home");

            ViewBag.Subjects = _context.Subjects.OrderBy(s => s.SubjectName).ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UploadMaterial(int subjectId, string title, string description, HttpPostedFileBase file)
        {
            if (!IsTeacher())
                return RedirectToAction("Index", "Home");

            if (file == null || file.ContentLength == 0)
            {
                ModelState.AddModelError("", "Please select a file.");
                ViewBag.Subjects = _context.Subjects.OrderBy(s => s.SubjectName).ToList();
                return View();
            }

            string[] allowedExtensions = { "pdf", "doc", "docx" };
            string fileExtension = System.IO.Path.GetExtension(file.FileName).TrimStart('.').ToLower();

            if (!allowedExtensions.Contains(fileExtension))
            {
                ModelState.AddModelError("", "Only PDF, DOC, and DOCX files are allowed.");
                ViewBag.Subjects = _context.Subjects.OrderBy(s => s.SubjectName).ToList();
                return View();
            }

            string fileName = System.IO.Path.GetRandomFileName() + "." + fileExtension;
            string filePath = Server.MapPath("~/Materials/") + fileName;

            if (!System.IO.Directory.Exists(Server.MapPath("~/Materials/")))
                System.IO.Directory.CreateDirectory(Server.MapPath("~/Materials/"));

            file.SaveAs(filePath);

            var teacherId = (int)Session["UserId"];
            var material = new StudyMaterial
            {
                Title = title,
                SubjectId = subjectId,
                TeacherId = teacherId,
                FilePath = "~/Materials/" + fileName,
                FileType = fileExtension.ToUpper(),
                Description = description,
                CreatedDate = DateTime.Now
            };

            _context.StudyMaterials.Add(material);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Material uploaded successfully!";
            return RedirectToAction("Dashboard");
        }

        public ActionResult CreateQuiz()
        {
            if (!IsTeacher())
                return RedirectToAction("Index", "Home");

            ViewBag.Subjects = _context.Subjects.OrderBy(s => s.SubjectName).ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateQuiz(int subjectId, string title, int totalQuestions, int passingScore, string description)
        {
            if (!IsTeacher())
                return RedirectToAction("Index", "Home");

            var teacherId = (int)Session["UserId"];
            var quiz = new Quiz
            {
                Title = title,
                SubjectId = subjectId,
                TeacherId = teacherId,
                TotalQuestions = totalQuestions,
                PassingScore = passingScore,
                Description = description,
                CreatedDate = DateTime.Now
            };

            _context.Quizzes.Add(quiz);
            _context.SaveChanges();

            return RedirectToAction("AddQuestion", new { quizId = quiz.QuizId });
        }

        public ActionResult AddQuestion(int quizId)
        {
            if (!IsTeacher())
                return RedirectToAction("Index", "Home");

            var quiz = _context.Quizzes.Find(quizId);
            if (quiz == null)
                return HttpNotFound();

            ViewBag.Quiz = quiz;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddQuestion(int quizId, string questionText, string optionA, string optionB, string optionC, string optionD, string correctAnswer)
        {
            if (!IsTeacher())
                return RedirectToAction("Index", "Home");

            var question = new Question
            {
                QuizId = quizId,
                QuestionText = questionText,
                OptionA = optionA,
                OptionB = optionB,
                OptionC = optionC,
                OptionD = optionD,
                CorrectAnswer = correctAnswer,
                CreatedDate = DateTime.Now
            };

            _context.Questions.Add(question);
            _context.SaveChanges();

            var quiz = _context.Quizzes.Find(quizId);
            if (quiz.Questions.Count < quiz.TotalQuestions)
                return RedirectToAction("AddQuestion", new { quizId });

            TempData["SuccessMessage"] = "Quiz created successfully!";
            return RedirectToAction("Dashboard");
        }

        public ActionResult EditLecture(int id)
        {
            if (!IsTeacher())
                return RedirectToAction("Index", "Home");

            var lecture = _context.VideoLectures.Find(id);
            if (lecture == null || lecture.TeacherId != (int)Session["UserId"])
                return HttpNotFound();

            ViewBag.Subjects = _context.Subjects.OrderBy(s => s.SubjectName).ToList();
            return View(lecture);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditLecture(int id, int subjectId, string title, string videoUrl, bool isYouTubeLink, string description)
        {
            if (!IsTeacher())
                return RedirectToAction("Index", "Home");

            var lecture = _context.VideoLectures.Find(id);
            if (lecture == null || lecture.TeacherId != (int)Session["UserId"])
                return HttpNotFound();

            lecture.Title = title;
            lecture.SubjectId = subjectId;
            lecture.VideoUrl = videoUrl;
            lecture.IsYouTubeLink = isYouTubeLink;
            lecture.Description = description;
            lecture.UpdatedDate = DateTime.Now;

            _context.SaveChanges();

            TempData["SuccessMessage"] = "Lecture updated successfully!";
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public ActionResult DeleteLecture(int id)
        {
            if (!IsTeacher())
                return RedirectToAction("Index", "Home");

            var lecture = _context.VideoLectures.Find(id);
            if (lecture == null || lecture.TeacherId != (int)Session["UserId"])
                return HttpNotFound();

            _context.VideoLectures.Remove(lecture);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Lecture deleted successfully!";
            return RedirectToAction("Dashboard");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
