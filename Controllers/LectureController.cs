using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ELearning.Data;
using ELearning.Models;

namespace ELearning.Controllers
{
    public class LectureController : Controller
    {
        private readonly ELearningContext _context = new ELearningContext();

        public ActionResult Index(int? subjectId)
        {
            var lectures = _context.VideoLectures.AsQueryable();
            
            if (subjectId.HasValue)
                lectures = lectures.Where(l => l.SubjectId == subjectId);

            var lectureList = lectures.OrderBy(l => l.Subject.SubjectName)
                                      .ToList();

            ViewBag.Subjects = _context.Subjects.OrderBy(s => s.SubjectName).ToList();
            ViewBag.SelectedSubjectId = subjectId;

            return View(lectureList);
        }

        public ActionResult Details(int id)
        {
            var lecture = _context.VideoLectures.Find(id);
            if (lecture == null)
                return HttpNotFound();

            return View(lecture);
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
