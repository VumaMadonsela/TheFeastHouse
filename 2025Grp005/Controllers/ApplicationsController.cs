using _2025Grp005.Models;
using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.Mvc;
using System.Net.Mail;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;// if you store SMTP in web.config

namespace _2025Grp005.Controllers
{
    public class ApplicationsController : Controller
    {
        private Db db = new Db();


        // GET: Applications/Apply?jobId=5
        public ActionResult Apply(int? jobId)
        {
            if (jobId == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var job = db.JobVacancies.Find(jobId);
            if (job == null)
                return HttpNotFound();

            ViewBag.RequiresLicense = job.RequiresDriverLicense;
            ViewBag.JobTitle = job.Title;

            return View(new JobApplication { JobVacancyId = job.Id });
        }



        public async Task<JsonResult> ParseResume(HttpPostedFileBase resume)
        {
            if (resume == null || resume.ContentLength == 0)
                return Json(new { success = false, message = "No file uploaded." }, JsonRequestBehavior.AllowGet);

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.affinda.com/v1/");
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", "aff_f31c2435ebae0a226d7dbbe3fa05225c8e48256c");//place your api keys here.

                var formData = new MultipartFormDataContent();
                formData.Add(new StreamContent(resume.InputStream), "file", resume.FileName);

                var response = await client.PostAsync("resumes", formData);
                if (!response.IsSuccessStatusCode)
                    return Json(new { success = false, message = "Failed to parse resume." }, JsonRequestBehavior.AllowGet);

                var json = await response.Content.ReadAsStringAsync();
                var parsed = JObject.Parse(json);

                // Extract useful fields
                string fullName = parsed["data"]?["name"]?["raw"]?.ToString();
                string email = parsed["data"]?["emails"]?.FirstOrDefault()?.ToString();
                string phone = parsed["data"]?["phoneNumbers"]?.FirstOrDefault()?.ToString();
                string dob = parsed["data"]?["dateOfBirth"]?.ToString();

                return Json(new
                {
                    success = true,
                    fullName,
                    email,
                    phone,
                    dob
                }, JsonRequestBehavior.AllowGet);
            }
        }


        // POST: Applications/Apply
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Apply(JobApplication application, HttpPostedFileBase resume, HttpPostedFileBase LicenseFile)
        {
            //AGE VALIDATION (must be 18 or older)
            if (application.DateOfBirth != null)
            {
                var age = DateTime.Today.Year - application.DateOfBirth.Value.Year;
                if (application.DateOfBirth.Value.Date > DateTime.Today.AddYears(-age)) age--;

                if (age < 18)
                {
                    ModelState.AddModelError("DateOfBirth", "You must be at least 18 years old to apply.");
                }
            }
            else
            {
                ModelState.AddModelError("DateOfBirth", "Date of Birth is required.");
            }

            if (!ModelState.IsValid)
            {
                // Log validation errors
                var errors = string.Join("; ",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                TempData["Error"] = $"Validation failed: {errors}";

                return View(application);
            }

            //Handle Resume Upload
            if (resume != null && resume.ContentLength > 0)
            {
                var allowedExtensions = new[] { ".pdf", ".doc", ".docx" };
                string ext = Path.GetExtension(resume.FileName).ToLower();

                if (!allowedExtensions.Contains(ext))
                {
                    ModelState.AddModelError("ResumeFile", "Only PDF or Word documents are allowed.");
                    return View(application);
                }

                if (resume.ContentLength > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError("ResumeFile", "File size must be less than 5 MB.");
                    return View(application);
                }

                string uploadDir = Server.MapPath("~/Uploads/Resumes/");
                if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);

                string uniqueName = $"{Path.GetFileNameWithoutExtension(resume.FileName).Replace(" ", "_")}_{Guid.NewGuid()}{ext}";
                string path = Path.Combine(uploadDir, uniqueName);

                resume.SaveAs(path);
                application.ResumeFile = uniqueName;
            }

            // Handle Driver’s License Upload
            if (LicenseFile != null && LicenseFile.ContentLength > 0)
            {
                var allowedLicenseExt = new[] { ".pdf", ".jpg", ".jpeg", ".png" };
                string ext = Path.GetExtension(LicenseFile.FileName).ToLower();

                if (!allowedLicenseExt.Contains(ext))
                {
                    ModelState.AddModelError("LicenseFile", "Only PDF or image files are allowed for the license.");
                    return View(application);
                }

                string licenseDir = Server.MapPath("~/Uploads/Licenses/");
                if (!Directory.Exists(licenseDir)) Directory.CreateDirectory(licenseDir);

                string uniqueLicense = $"{Path.GetFileNameWithoutExtension(LicenseFile.FileName).Replace(" ", "_")}_{Guid.NewGuid()}{ext}";
                string licensePath = Path.Combine(licenseDir, uniqueLicense);

                LicenseFile.SaveAs(licensePath);
                application.LicenseFile = uniqueLicense;
            }

            // Assign logged-in user’s email (if available)
            if (User.Identity.IsAuthenticated)
            {
                application.Email = User.Identity.Name;
            }

            application.AppliedDate = DateTime.Now;
            db.JobApplications.Add(application);
            db.SaveChanges();

            return RedirectToAction("ThankYou");
        }



        public ActionResult ThankYou()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        public ActionResult Index(string statusFilter = "All")
        {
            var apps = db.JobApplications.Include(a => a.JobVacancy).AsQueryable();

            if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "All")
            {
                apps = apps.Where(a => a.Status == statusFilter);
            }

            ViewBag.StatusFilter = statusFilter;

            return View(apps.ToList());
        }


        // GET: Applications/Shortlist/5
        [Authorize(Roles = "Admin")]
        public ActionResult Shortlist(int? id)
        {
        if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

        var app = db.JobApplications.Find(id);
        if (app == null) return HttpNotFound();

        // Mark as Shortlisted
        app.Status = "Shortlisted";
        db.Entry(app).State = EntityState.Modified;
        db.SaveChanges();

        // Redirect to quiz invitation page (next step)
        return RedirectToAction("InviteToQuiz", new { id = app.Id });
        }


        // GET: Applications/InviteToQuiz/5
        [Authorize(Roles = "Admin")]
        public ActionResult InviteToQuiz(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var app = db.JobApplications.Include(a => a.JobVacancy).FirstOrDefault(a => a.Id == id);
            if (app == null) return HttpNotFound();

            return View(app);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public ActionResult InviteToQuiz(int id)
        {
            var app = db.JobApplications.Include(a => a.JobVacancy).FirstOrDefault(a => a.Id == id);
            if (app == null) return HttpNotFound();

            app.Status = "Quiz Invited";
            db.Entry(app).State = EntityState.Modified;
            db.SaveChanges();

            string quizUrl = Url.Action("Start", "Quiz", new { applicationId = app.Id }, protocol: Request.Url.Scheme);

            try
            {
                string subject = $"Invitation to Quiz – {app.JobVacancy?.Title ?? "Job Position"}";

                string body = $@"
        <html>
        <body style='font-family:Segoe UI, sans-serif; color:#333; line-height:1.6;'>
            <h3 style='color:#2c3e50;'>Dear {app.FullName},</h3>

            <p>
                Thank you for your interest in joining <strong>The Feast House</strong>.
                You have been shortlisted for the <strong>{app.JobVacancy?.Title ?? "position"}</strong>.
            </p>

            <p>Please complete the quiz using the link below to proceed with your application:</p>

            <p style='text-align:center; margin:25px 0;'>
                <a href='{quizUrl}'
                   style='background-color:#0078D7; color:white; padding:12px 24px; border-radius:6px;
                          text-decoration:none; font-weight:bold;'>Take the Quiz</a>
            </p>

            <p>Make sure to complete it before the closing date to be considered for the next stage.</p>

            <p style='margin-top:30px;'>
                Best regards,<br/>
                <strong>Recruitment Team</strong><br/>
                The Feast House
            </p>
        </body>
        </html>";

                MailMessage mail = new MailMessage
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };
                mail.To.Add(app.Email);

                SmtpClient smtp = new SmtpClient();
                smtp.Send(mail);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error sending quiz invitation email: " + ex.Message;
            }

            TempData["Message"] = $"Quiz invitation sent to {app.FullName} for {app.JobVacancy?.Title ?? "the job"}.";
            return RedirectToAction("Index");
        }




        [Authorize(Roles = "Admin")]
        public ActionResult InviteToVideo(int id)
        {
            var app = db.JobApplications.Include(a => a.JobVacancy).FirstOrDefault(a => a.Id == id);
            if (app == null) return HttpNotFound();

            app.Status = "Video Requested";
            db.Entry(app).State = EntityState.Modified;
            db.SaveChanges();

            string uploadUrl = Url.Action("UploadVideo", "Applications", new { applicationId = app.Id }, protocol: Request.Url.Scheme);

            try
            {
                string subject = $"Video Interview Request – {app.JobVacancy?.Title ?? "Job Position"}";

                string body = $@"
        <html>
        <body style='font-family:Segoe UI, sans-serif; color:#333; line-height:1.6;'>
            <h3 style='color:#2c3e50;'>Dear {app.FullName},</h3>

            <p>Congratulations! You have passed the quiz for the <strong>{app.JobVacancy?.Title ?? "position"}</strong> at <strong>The Feast House</strong>.</p>

            <p>Please upload your video interview using the secure link below:</p>

            <p style='text-align:center; margin:25px 0;'>
                <a href='{uploadUrl}'
                   style='background-color:#28a745; color:white; padding:12px 24px; border-radius:6px;
                          text-decoration:none; font-weight:bold;'>Upload Video Interview</a>
            </p>

            <p>Make sure your video is clear, concise, and submitted before the deadline.</p>
            <p>Your video should cover:</p>
            <p>You telling us about yourself</p>
            <p>How your skills can contribute to The Feast House’s objectives.</p>
            <p>Examples of your previous work or experiences relevant to the role.</p>
            <p style='margin-top:30px;'>
                Best regards,<br/>
                <strong>Recruitment Team</strong><br/>
                The Feast House
            </p>
        </body>
        </html>";

                MailMessage mail = new MailMessage
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };
                mail.To.Add(app.Email);

                SmtpClient smtp = new SmtpClient();
                smtp.Send(mail);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error sending video request email: " + ex.Message;
            }

            TempData["Message"] = $"Video interview request sent to {app.FullName} for {app.JobVacancy?.Title ?? "the job"}.";
            return RedirectToAction("Index");
        }


        [HttpGet]
        [AllowAnonymous]
        public ActionResult UploadVideo(int applicationId)
        {
            var app = db.JobApplications.Find(applicationId);
            if (app == null) return HttpNotFound();

            var model = new VideoUploadViewModel
            {
                ApplicationId = applicationId
            };

            return View(model);
        }


        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult UploadVideo(VideoUploadViewModel model)
        {
            var app = db.JobApplications.Find(model.ApplicationId);
            if (app == null) return HttpNotFound();

            if (model.VideoFile != null && model.VideoFile.ContentLength > 0)
            {
                string folderPath = Server.MapPath("~/Uploads/Videos/");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string fileName = Path.GetFileName(model.VideoFile.FileName);
                string path = Path.Combine(folderPath, fileName);
                model.VideoFile.SaveAs(path);

                app.VideoFile = fileName;
                app.Status = "Video Uploaded";
                db.Entry(app).State = EntityState.Modified;
                db.SaveChanges();

                ViewBag.Message = "Your video has been uploaded successfully.";
            }
            else
            {
                ViewBag.Error = "Please select a video file to upload.";
            }

            return View(model);
        }


        // GET: Applications/ScheduleInterview/5
        [Authorize(Roles = "Admin")]
        public ActionResult ScheduleInterview(int id)
        {
            var app = db.JobApplications.Find(id);
            if (app == null) return HttpNotFound();

            ViewBag.ApplicationId = app.Id;
            return View(app);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public ActionResult ScheduleInterview(int id, DateTime interviewDate, string interviewLink)
        {
            var app = db.JobApplications.Include(a => a.JobVacancy).FirstOrDefault(a => a.Id == id);
            if (app == null) return HttpNotFound();

            app.InterviewDate = interviewDate;
            app.InterviewLink = interviewLink;
            app.Status = "Interview Scheduled";
            db.Entry(app).State = EntityState.Modified;
            db.SaveChanges();

            try
            {
                string subject = $"Interview Scheduled – {app.JobVacancy?.Title ?? "Job Position"}";

                string linkSection = !string.IsNullOrEmpty(interviewLink)
                    ? $"You can join the interview via this link: <a href='{interviewLink}'>Join Interview</a><br/><br/>"
                    : "";

                string body = $@"
        <html>
        <body style='font-family:Segoe UI, sans-serif; color:#333; line-height:1.6;'>
            <h3 style='color:#2c3e50;'>Dear {app.FullName},</h3>

            <p>We are pleased to inform you that you have been scheduled for an interview for the <strong>{app.JobVacancy?.Title ?? "position"}</strong> at <strong>The Feast House</strong>.</p>

            <p><strong>Interview Date:</strong> {interviewDate:f}</p>

            <p>{linkSection}</p>

            <p>Please ensure you are available and prepared at the scheduled time.</p>

            <p style='margin-top:30px;'>
                Best regards,<br/>
                <strong>Recruitment Team</strong><br/>
                The Feast House
            </p>
        </body>
        </html>";

                MailMessage mail = new MailMessage
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };
                mail.To.Add(app.Email);

                SmtpClient smtp = new SmtpClient();
                smtp.Send(mail);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error sending interview email: " + ex.Message;
            }

            TempData["Message"] = $"Interview scheduled for {app.FullName} on {interviewDate:f}";
            return RedirectToAction("Index");
        }


        [Authorize(Roles = "Admin")]
        public ActionResult Details(int id)
        {
            var app = db.JobApplications.Find(id);
            if (app == null) return HttpNotFound();
            return View(app);
        }


        [Authorize(Roles = "Admin")] //allows the admin to down;oad and view the video file uploaded by the candidate
        public ActionResult DownloadVideo(int id)
        {
            var app = db.JobApplications.Find(id);
            if (app == null || string.IsNullOrEmpty(app.VideoFile))
                return HttpNotFound();

            string filePath = Server.MapPath("~/Uploads/Videos/" + app.VideoFile);
            if (!System.IO.File.Exists(filePath))
                return HttpNotFound();

            string contentType = MimeMapping.GetMimeMapping(filePath);
            return File(filePath, contentType, app.VideoFile);
        }

        // GET: Applications/Interviews
        [Authorize(Roles = "Admin")]
        public ActionResult Interviews()
        {
            var interviews = db.JobApplications
                .Include(a => a.JobVacancy)
                .Where(a => a.InterviewDate != null)
                .OrderBy(a => a.InterviewDate)
                .ToList();

            return View(interviews);
        }

        [Authorize(Roles = "Admin")]
        public ActionResult Dashboard()
        {
            var applications = db.JobApplications.Include(a => a.JobVacancy).ToList();

            // Applications over time
            var groupedByMonth = applications
                .GroupBy(a => a.AppliedDate.ToString("MMM yyyy"))
                .Select(g => new { Month = g.Key, Count = g.Count() })
                .OrderBy(x => x.Month)
                .ToList();

            ViewBag.ApplicationMonths = groupedByMonth.Select(x => x.Month).ToList();
            ViewBag.ApplicationCounts = groupedByMonth.Select(x => x.Count).ToList();

            // Gender counts
            ViewBag.MaleCount = applications.Count(a => a.Gender == "Male");
            ViewBag.FemaleCount = applications.Count(a => a.Gender == "Female");
            ViewBag.OtherCount = applications.Count(a =>
                a.Gender != "Male" && a.Gender != "Female" && !string.IsNullOrEmpty(a.Gender));

            // Quiz results
            ViewBag.PassedCount = applications.Count(a => a.Status == "Passed Quiz");
            ViewBag.FailedCount = applications.Count(a => a.Status == "Failed Quiz");

            // Applications by Vacancy
            var byVacancy = applications
                .GroupBy(a => a.JobVacancy.Title)
                .Select(g => new { JobTitle = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToList();

            ViewBag.JobTitles = byVacancy.Select(x => x.JobTitle).ToList();
            ViewBag.JobCounts = byVacancy.Select(x => x.Count).ToList();

            return View();
        }

        // GET: Applications/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var application = db.JobApplications.Find(id);
            if (application == null)
                return HttpNotFound();

            return View(application);
        }

        // POST: Applications/DeleteConfirmed/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var application = db.JobApplications.Find(id);
            if (application != null)
            {
                application.Status = "Rejected"; // 💥 Marks as rejected for user
                db.Entry(application).State = EntityState.Modified;
                db.SaveChanges();
                db.JobApplications.Remove(application);
                db.SaveChanges();
                TempData["Message"] = "Application deleted successfully.";
            }
            else
            {
                TempData["Error"] = "Application not found.";
            }

            return RedirectToAction("Index");
        }


        [Authorize]
        [Authorize]
        public ActionResult Track(int jobId)
        {
            var userEmail = User.Identity.Name;

            var application = db.JobApplications
                .Include(a => a.JobVacancy)
                .FirstOrDefault(a => a.JobVacancyId == jobId && a.Email == userEmail);

            if (application == null)
                return RedirectToAction("Vacancies", "Home");

            return View(application);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public ActionResult Reject(int id)
        {
            var app = db.JobApplications.Find(id);
            if (app == null)
                return HttpNotFound();

            app.Status = "Rejected";
            db.Entry(app).State = EntityState.Modified;
            db.SaveChanges();

            TempData["Message"] = $"Application from {app.FullName} has been rejected.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [Authorize]
        public ActionResult MarkInterviewComplete(int id)
        {
            var app = db.JobApplications.Find(id);
            if (app == null) return HttpNotFound();

            app.Status = "Interview Completed";
            db.Entry(app).State = EntityState.Modified;
            db.SaveChanges();

            return new HttpStatusCodeResult(HttpStatusCode.OK);
        }



    }
}
