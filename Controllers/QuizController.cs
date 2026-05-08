using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ELearning.Data;
using ELearning.Models;

namespace ELearning.Controllers
{
    public class QuizController : Controller
    {
        private readonly ELearningContext _context = new ELearningContext();

        [Authorize]
        public ActionResult Index(int? subjectId)
        {
            var quizzes = _context.Quizzes.AsQueryable();
            
            if (subjectId.HasValue)
                quizzes = quizzes.Where(q => q.SubjectId == subjectId);

            var quizList = quizzes.OrderBy(q => q.Subject.SubjectName).ToList();

            ViewBag.Subjects = _context.Subjects.OrderBy(s => s.SubjectName).ToList();
            ViewBag.SelectedSubjectId = subjectId;

            return View(quizList);
        }

        [Authorize]
        public ActionResult Attempt(int id)
        {
            var quiz = _context.Quizzes.Find(id);
            if (quiz == null)
                return HttpNotFound();

            quiz.Questions = quiz.Questions.ToList();
            return View(quiz);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult Submit(int quizId, Dictionary<int, string> answers)
        {
            var userId = (int)Session["UserId"];
            var quiz = _context.Quizzes.Find(quizId);
            
            if (quiz == null)
                return HttpNotFound();

            int score = 0;
            int totalQuestions = quiz.Questions.Count;

            foreach (var question in quiz.Questions)
            {
                if (answers.ContainsKey(question.QuestionId) && 
                    answers[question.QuestionId] == question.CorrectAnswer)
                {
                    score++;
                }
            }

            decimal percentage = (decimal)score / totalQuestions * 100;
            bool isPassed = percentage >= quiz.PassingScore;

            var result = new Result
            {
                StudentId = userId,
                QuizId = quizId,
                Score = score,
                TotalQuestions = totalQuestions,
                Percentage = percentage,
                IsPassed = isPassed,
                AttemptDate = DateTime.Now
            };

            _context.Results.Add(result);
            _context.SaveChanges();

            return RedirectToAction("Results", new { id = result.ResultId });
        }

        [Authorize]
        public ActionResult Results(int id)
        {
            var result = _context.Results.Find(id);
            if (result == null)
                return HttpNotFound();

            return View(result);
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
