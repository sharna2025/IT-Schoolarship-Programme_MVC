using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ITS_Programme.Models.ViewModels;
using ITS_Programme.Models;
using PagedList;

namespace ITS_Programme.Controllers
{

   // [Authorize]
    public class CandidateController : Controller
    {
        CandidateDbContext db = new CandidateDbContext();
        public ActionResult Index(string search, int? page)
        {
            int pageSize = 3;
            int pageNumber = (page ?? 1);

            
            ViewBag.CurrentFilter = search;

            var candidates = db.Candidates
                               .Include("CourseEnrollments.Course")
                               .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                candidates = candidates.Where(c => c.CandidateName.Contains(search));
            }

            candidates = candidates.OrderByDescending(c => c.CandidateId);

            return View(candidates.ToPagedList(pageNumber, pageSize));
        }
         
        public ActionResult Create()
        {
           // ViewBag.Courses = new SelectList(db.Courses, "CourseId", "CourseName");
            return View();
        }

       
        [HttpPost]
        public ActionResult Create(CandidateVM vmodel, int[] courseIds)
        {
            if (ModelState.IsValid)
            {
                Candidate candidate = new Candidate()
                {
                    CandidateName = vmodel.CandidateName,
                    Age = vmodel.Age,
                    DateOfBirth = vmodel.DateOfBirth,
                    IsQualified = vmodel.IsQualified,
                    Gender = vmodel.Gender,
                    MaritalStatus = vmodel.MaritalStatus,
                    Contact = vmodel.Contact,
                    Email = vmodel.Email,
                    
                    EducationalQualification = string.Join(",", Request.Form.GetValues("EducationalQualification"))

                };

                // Picture upload
                HttpPostedFileBase file = vmodel.Picturefile;
                if (file != null)
                {
                    string fileName = Path.Combine("/Images/" + DateTime.Now.Ticks.ToString() + Path.GetExtension(file.FileName));
                    file.SaveAs(Server.MapPath(fileName));
                    candidate.Picture = fileName;
                }

                // Assign courses
                if (courseIds != null)
                {
                    foreach (var cid in courseIds)
                    {
                        var course = db.Courses.FirstOrDefault(c => c.CourseId == cid);
                        if (course != null)
                        {
                            CourseEnrollment enrollment = new CourseEnrollment()
                            {
                                Candidate = candidate,
                                CandidateId = candidate.CandidateId,
                                CourseId = course.CourseId
                            };
                            db.CourseEnrollments.Add(enrollment);
                        }
                    }
                }

                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(vmodel);
        }
        public ActionResult AddNewCourse(int? id)
        {
            ViewBag.Courses = new SelectList(db.Courses, "CourseId", "CourseName", id);
            return PartialView("_addNewCourse");
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return HttpNotFound();

            var candidate = db.Candidates
                              .Include("CourseEnrollments")
                              .FirstOrDefault(c => c.CandidateId == id);

            if (candidate == null) return HttpNotFound();

            CandidateVM vmodel = new CandidateVM()
            {
                CandidateId = candidate.CandidateId,
                CandidateName = candidate.CandidateName,
                Age = candidate.Age,
                DateOfBirth = candidate.DateOfBirth,
                IsQualified = candidate.IsQualified,
                Gender = candidate.Gender,
                MaritalStatus = candidate.MaritalStatus,
                Contact = candidate.Contact,
                Email = candidate.Email,
                EducationalQualification = candidate.EducationalQualification,
                Picture = candidate.Picture,
                EnrolledCourses = candidate.CourseEnrollments.ToList() // load assigned courses
            };

            ViewBag.AllCourses = db.Courses.ToList();

            return View(vmodel);
        }

        [HttpPost]
        public ActionResult Edit(CandidateVM cvm, int[] courseIds)
        {
            if (ModelState.IsValid)
            {
               
                var candidate = db.Candidates.Find(cvm.CandidateId);
                if (candidate == null) return HttpNotFound();

               
                candidate.CandidateName = cvm.CandidateName;
                candidate.Age = cvm.Age;
                candidate.DateOfBirth = cvm.DateOfBirth;
                candidate.IsQualified = cvm.IsQualified;
                candidate.Gender = cvm.Gender;
                candidate.MaritalStatus = cvm.MaritalStatus;
                candidate.Contact = cvm.Contact;
                candidate.Email = cvm.Email;
                candidate.EducationalQualification = string.Join(",", Request.Form.GetValues("EducationalQualification"));

              
                if (cvm.Picturefile != null)
                {
                    string fileName = Path.Combine("/Images/" + DateTime.Now.Ticks.ToString() +
                        Path.GetExtension(cvm.Picturefile.FileName));
                    cvm.Picturefile.SaveAs(Server.MapPath(fileName));
                    candidate.Picture = fileName;
                }

               
                var oldEnrollments = db.CourseEnrollments
                                       .Where(e => e.CandidateId == candidate.CandidateId)
                                       .ToList();
                foreach (var e in oldEnrollments)
                {
                    db.CourseEnrollments.Remove(e);
                }

                
                if (courseIds != null && courseIds.Length > 0)
                {
                    foreach (var cid in courseIds)
                    {
                        var course = db.Courses.FirstOrDefault(c => c.CourseId == cid);
                        if (course != null)
                        {
                            var enrollment = new CourseEnrollment()
                            {
                                CandidateId = candidate.CandidateId,
                                CourseId = course.CourseId
                            };
                            db.CourseEnrollments.Add(enrollment);
                        }
                    }
                }

                
                db.SaveChanges();

               
                return RedirectToAction("Index");
            }

           
            return View(cvm);
        }



        public ActionResult Delete(int? id)
        {
            if (id == null) return HttpNotFound();

            var candidate = db.Candidates
                              .Include("CourseEnrollments.Course")
                              .FirstOrDefault(c => c.CandidateId == id);

            if (candidate == null) return HttpNotFound();

            return View(candidate);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var candidate = db.Candidates
                              .Include("CourseEnrollments")
                              .FirstOrDefault(c => c.CandidateId == id);

            if (candidate != null)
            {
                var enrollments = db.CourseEnrollments.Where(e => e.CandidateId == candidate.CandidateId).ToList();
                foreach (var e in enrollments)
                {
                    db.CourseEnrollments.Remove(e);
                }

                db.Candidates.Remove(candidate);
                db.SaveChanges();

                
                TempData["SuccessMessage"] = "Candidate deleted successfully!";
            }

            return RedirectToAction("Index");
        }

    }


}




