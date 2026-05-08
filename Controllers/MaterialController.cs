using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ELearning.Data;
using ELearning.Models;

namespace ELearning.Controllers
{
    public class MaterialController : Controller
    {
        private readonly ELearningContext _context = new ELearningContext();

        public ActionResult Index(int? subjectId)
        {
            var materials = _context.StudyMaterials.AsQueryable();
            
            if (subjectId.HasValue)
                materials = materials.Where(m => m.SubjectId == subjectId);

            var materialList = materials.OrderBy(m => m.Subject.SubjectName)
                                        .ToList();

            ViewBag.Subjects = _context.Subjects.OrderBy(s => s.SubjectName).ToList();
            ViewBag.SelectedSubjectId = subjectId;

            return View(materialList);
        }

        public ActionResult Download(int id)
        {
            var material = _context.StudyMaterials.Find(id);
            if (material == null)
                return HttpNotFound();

            string filePath = Server.MapPath(material.FilePath);
            if (!System.IO.File.Exists(filePath))
                return HttpNotFound();

            byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, material.Title + "." + material.FileType.ToLower());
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
