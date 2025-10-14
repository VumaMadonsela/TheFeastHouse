using _2025Grp005.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace _2025Grp005.Controllers
{
    [Authorize(Roles = "Admin")]
    public class JobVacanciesController : Controller
    {
        private Db db = new Db();

        // LIST ALL JOBS
        public ActionResult Index()
        {
            var jobs = db.JobVacancies.ToList();

            // Get the logged-in user's email (or username)
            var userEmail = User.Identity.Name;

            // Find all job IDs the user has applied for
            var appliedJobIds = db.JobApplications
                .Where(a => a.Email == userEmail)
                .Select(a => a.JobVacancyId)
                .ToList();

            // Pass to view
            ViewBag.AppliedJobIds = appliedJobIds;

            return View(jobs);
        }

        // VIEW JOB DETAILS
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var job = db.JobVacancies.Find(id);
            if (job == null)
                return HttpNotFound();

            return View(job);
        }

        // CREATE JOB (GET)
        public ActionResult Create()
        {
            PopulateDropdowns();
            var jobVacancy = new JobVacancy();
            return View(jobVacancy);
        }

        // CREATE JOB (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(JobVacancy jobVacancy)
        {
            if (jobVacancy.ClosingDate < DateTime.Now)
            {
                ModelState.AddModelError("ClosingDate", "Closing date must be in the future.");
            }
            if (ModelState.IsValid)
            {
                db.JobVacancies.Add(jobVacancy);
                db.SaveChanges();
                TempData["Message"] = "Job vacancy created successfully.";
                return RedirectToAction("Index");
            }

            // Repopulate dropdowns if validation fails
            PopulateDropdowns();
            return View(jobVacancy);
        }

        // EDIT JOB (GET)
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var job = db.JobVacancies.Find(id);
            if (job == null)
                return HttpNotFound();

            PopulateDropdowns();
            return View(job);
        }

        // EDIT JOB (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(JobVacancy jobVacancy)
        {
            if (ModelState.IsValid)
            {
                db.Entry(jobVacancy).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Message"] = "Job vacancy updated successfully.";
                return RedirectToAction("Index");
            }

            PopulateDropdowns();
            return View(jobVacancy);
        }

        // DELETE JOB (GET)
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var jobVacancy = db.JobVacancies.Find(id);
            if (jobVacancy == null)
                return HttpNotFound();

            return View(jobVacancy);
        }

        // DELETE JOB (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var jobVacancy = db.JobVacancies.Find(id);
            if (jobVacancy != null)
            {
                db.JobVacancies.Remove(jobVacancy);
                db.SaveChanges();
                TempData["Message"] = "Job vacancy deleted successfully.";
            }
            return RedirectToAction("Index");
        }

        // POPULATE DROPDOWNS
        private void PopulateDropdowns()
        {
            // Departments
            ViewBag.Departments = new List<SelectListItem>
            {
                new SelectListItem { Text = "Logistic", Value = "Logistic" },
                new SelectListItem { Text = "Front of House", Value = "Front of House" },
                new SelectListItem { Text = "Hospitality", Value = "Hospitality" },
                new SelectListItem { Text = "Food Service", Value = "Food Service" },
                
            };

            // Job Types
            ViewBag.JobTypes = new List<SelectListItem>
            {
                new SelectListItem { Text = "Full-Time", Value = "Full-Time" },
                new SelectListItem { Text = "Part-Time", Value = "Part-Time" },
                new SelectListItem { Text = "Temporary", Value = "Temporary" },
               
            };

            // Locations
            ViewBag.Locations = new List<SelectListItem>
            {
                new SelectListItem { Text = "Cape Town", Value = "Cape Town" },
                new SelectListItem { Text = "Johannesburg", Value = "Johannesburg" },
                new SelectListItem { Text = "Durban", Value = "Durban" },
                new SelectListItem { Text = "Pretoria", Value = "Pretoria" },
                new SelectListItem { Text = "Port Elizabeth", Value = "Port Elizabeth" }
            };
        }

        // CLEANUP
        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
