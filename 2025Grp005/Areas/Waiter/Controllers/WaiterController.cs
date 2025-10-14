using _2025Grp005.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using System.IO; // Added for file handling
using System.Web; // Added for HttpPostedFileBase

namespace _2025Grp005.Areas.Waiter.Controllers
{
    [Authorize(Roles = "Waiter")]
    public class WaiterController : Controller
    {
        private Db db = new Db();

        // GET: Waiter/Waiter
        public ActionResult Index()
        {
            // Get current user
            var currentUser = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            // Check if user is currently clocked in
            var activeTimeTracking = db.TimeTrackings.FirstOrDefault(x => 
                x.UserId == currentUser.Id && 
                x.Status == "Clocked In" && 
                x.WorkDate.Day == DateTime.Today.Day &&
                x.WorkDate.Month == DateTime.Today.Month &&
                x.WorkDate.Year == DateTime.Today.Year);

            ViewBag.IsCurrentlyClockedIn = activeTimeTracking != null;
            ViewBag.ClockInTime = activeTimeTracking != null ? activeTimeTracking.ClockInTime : (DateTime?)null;
            ViewBag.CurrentUser = currentUser;

            // Get today's time tracking records
            var todaysRecords = db.TimeTrackings
                .Where(x => x.UserId == currentUser.Id && 
                           x.WorkDate.Day == DateTime.Today.Day &&
                           x.WorkDate.Month == DateTime.Today.Month &&
                           x.WorkDate.Year == DateTime.Today.Year)
                .OrderByDescending(x => x.ClockInTime)
                .ToList();

            ViewBag.TodaysRecords = todaysRecords;

            return View();
        }

        // POST: Clock In
        [HttpGet]
        public ActionResult ClockInForm()
        {
            // Get current user
            string email = User.Identity.Name;
            User user = db.Users.FirstOrDefault(u => u.Email == email);

            if (user == null)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            // Check if 2FA is required system-wide
            var requireSetting = db.SystemSettings.FirstOrDefault(s => s.SettingKey == "Require2FA");
            bool require2FA = requireSetting != null && requireSetting.SettingValue.ToLower() == "true";
            
            // If 2FA is required but not enabled for this user, redirect to setup
            if (require2FA && !user.TwoFactorEnabled)
            {
                TempData["Info"] = "Two-factor authentication is required for clock-in. Please set it up now.";
                return RedirectToAction("Setup", "TwoFactorAuth", new { area = "Waiter", returnUrl = Url.Action("ClockInForm", "Waiter", new { area = "Waiter" }) });
            }

            // If 2FA is enabled for this user but not validated
            if (user.TwoFactorEnabled)
            {
                // Check if 2FA has been validated recently (within the last hour)
                if (Session["2FAValidated"] != null && 
                    Session["2FAValidatedTime"] != null && 
                    (bool)Session["2FAValidated"] &&
                    (DateTime)Session["2FAValidatedTime"] > DateTime.Now.AddHours(-1))
                {
                    // 2FA is already validated, proceed with clock-in
                    return View("ClockIn");
                }
                else
                {
                    // Redirect to 2FA validation
                    return RedirectToAction("Validate", "TwoFactorAuth", 
                        new { area = "Waiter", returnUrl = Url.Action("ClockInForm", "Waiter", new { area = "Waiter" }) });
                }
            }
            
            // No 2FA required, proceed with clock-in
            return View("ClockIn");
        }

        // POST: Clock In
        [HttpPost]
        public ActionResult ClockIn()
        {
            var currentUser = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);
            if (currentUser == null)
            {
                TempData["Error"] = "User not found. Please log in again.";
                return RedirectToAction("Index");
            }

            // Check if 2FA is required system-wide
            var requireSetting = db.SystemSettings.FirstOrDefault(s => s.SettingKey == "Require2FA");
            bool require2FA = requireSetting != null && requireSetting.SettingValue.ToLower() == "true";
            
            // If 2FA is required but not enabled for this user, redirect to setup
            if (require2FA && !currentUser.TwoFactorEnabled)
            {
                TempData["Error"] = "Two-factor authentication is required for clock-in. Please set it up first.";
                return RedirectToAction("Setup", "TwoFactorAuth", new { area = "Waiter", returnUrl = Url.Action("ClockInForm", "Waiter", new { area = "Waiter" }) });
            }

            // Check if 2FA is enabled and validated
            if (currentUser.TwoFactorEnabled)
            {
                bool is2FAValidated = Session["2FAValidated"] != null && 
                                      Session["2FAValidatedTime"] != null && 
                                      (bool)Session["2FAValidated"] &&
                                      (DateTime)Session["2FAValidatedTime"] > DateTime.Now.AddHours(-1);

                if (!is2FAValidated)
                {
                    TempData["Error"] = "Two-factor authentication is required before clocking in.";
                    return RedirectToAction("Validate", "TwoFactorAuth", 
                        new { area = "Waiter", returnUrl = Url.Action("ClockIn", "Waiter", new { area = "Waiter" }) });
                }
            }

            // Check if already clocked in
            var existingClockIn = db.TimeTrackings.FirstOrDefault(x => 
                x.UserId == currentUser.Id && 
                x.Status == "Clocked In" && 
                x.WorkDate.Day == DateTime.Today.Day &&
                x.WorkDate.Month == DateTime.Today.Month &&
                x.WorkDate.Year == DateTime.Today.Year);

            if (existingClockIn != null)
            {
                TempData["Error"] = "You are already clocked in for today.";
                return RedirectToAction("Index");
            }

            // Create new time tracking record
            TimeTracking timeTracking = new TimeTracking
            {
                UserId = currentUser.Id,
                WorkDate = DateTime.Today,
                ClockInTime = DateTime.Now,
                Status = "Clocked In"
            };

            db.TimeTrackings.Add(timeTracking);
            db.SaveChanges();

            TempData["Success"] = "You have successfully clocked in at " + timeTracking.ClockInTime.ToString("hh:mm tt") + ".";
            return RedirectToAction("Index");
        }

        // GET: Clock Out Form (enforces 2FA)
        [HttpGet]
        public ActionResult ClockOutForm()
        {
            // Get current user
            string email = User.Identity.Name;
            User user = db.Users.FirstOrDefault(u => u.Email == email);

            if (user == null)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            // Check if 2FA is required system-wide
            var requireSetting = db.SystemSettings.FirstOrDefault(s => s.SettingKey == "Require2FA");
            bool require2FA = requireSetting != null && requireSetting.SettingValue.ToLower() == "true";
            
            // If 2FA is required but not enabled for this user, redirect to setup
            if (require2FA && !user.TwoFactorEnabled)
            {
                TempData["Info"] = "Two-factor authentication is required for clock-out. Please set it up now.";
                return RedirectToAction("Setup", "TwoFactorAuth", new { area = "Waiter", returnUrl = Url.Action("ClockOutForm", "Waiter", new { area = "Waiter" }) });
            }

            // If 2FA is enabled for this user but not validated
            if (user.TwoFactorEnabled)
            {
                // Check if 2FA has been validated recently (within the last hour)
                if (Session["2FAValidated"] != null && 
                    Session["2FAValidatedTime"] != null && 
                    (bool)Session["2FAValidated"] &&
                    (DateTime)Session["2FAValidatedTime"] > DateTime.Now.AddHours(-1))
                {
                    // 2FA is already validated, proceed with clock-out
                    return View("ClockOut");
                }
                else
                {
                    // Redirect to 2FA validation
                    return RedirectToAction("Validate", "TwoFactorAuth", 
                        new { area = "Waiter", returnUrl = Url.Action("ClockOutForm", "Waiter", new { area = "Waiter" }) });
                }
            }
            
            // No 2FA required, proceed with clock-out
            return View("ClockOut");
        }

        // POST: Clock Out
        [HttpPost]
        public ActionResult ClockOut()
        {
            var currentUser = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);
            if (currentUser == null)
            {
                TempData["Error"] = "User not found. Please log in again.";
                return RedirectToAction("Index");
            }

            // Find active clock in record
            var activeTimeTracking = db.TimeTrackings.FirstOrDefault(x => 
                x.UserId == currentUser.Id && 
                x.Status == "Clocked In" && 
                x.WorkDate.Day == DateTime.Today.Day &&
                x.WorkDate.Month == DateTime.Today.Month &&
                x.WorkDate.Year == DateTime.Today.Year);

            if (activeTimeTracking == null)
            {
                TempData["Error"] = "No active clock-in record found for today!";
                return RedirectToAction("Index");
            }

            // Update the record with clock out time
            activeTimeTracking.ClockOutTime = DateTime.Now;
            activeTimeTracking.Status = "Clocked Out";
            
            // Calculate total hours
            var timeSpan = activeTimeTracking.ClockOutTime.Value - activeTimeTracking.ClockInTime;
            activeTimeTracking.TotalHours = (decimal)timeSpan.TotalHours;

            db.SaveChanges();

            // Auto-update leave balance if enabled
            UpdateLeaveBalance(currentUser.Id);

            TempData["Success"] = $"Successfully clocked out at {DateTime.Now.ToString("hh:mm tt")}! Total hours worked: {activeTimeTracking.TotalHours:F2}";
            return RedirectToAction("Index");
        }

        // GET: Time Records
        public ActionResult TimeRecords()
        {
            var currentUser = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            // Get all time tracking records for current user
            var timeRecords = db.TimeTrackings
                .Where(x => x.UserId == currentUser.Id)
                .OrderByDescending(x => x.WorkDate)
                .ThenByDescending(x => x.ClockInTime)
                .ToList();

            ViewBag.CurrentUser = currentUser;
            return View(timeRecords);
        }

        // GET: My Schedule
        public ActionResult MySchedule()
        {
            var currentUser = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            // Get shifts for the current user, starting from today
            var today = DateTime.Today;
            var upcomingShifts = db.Shifts
                .Include(s => s.Staff)
                .Where(s => s.StaffId == currentUser.Id && s.ShiftDate >= today)
                .OrderBy(s => s.ShiftDate)
                .ThenBy(s => s.StartTime)
                .ToList();

            // Also get past shifts for the last 7 days for reference
            var pastWeek = today.AddDays(-7);
            var pastShifts = db.Shifts
                .Include(s => s.Staff)
                .Where(s => s.StaffId == currentUser.Id && s.ShiftDate >= pastWeek && s.ShiftDate < today)
                .OrderByDescending(s => s.ShiftDate)
                .ThenBy(s => s.StartTime)
                .ToList();

            ViewBag.PastShifts = pastShifts;
            ViewBag.TodayDate = today;
            ViewBag.CurrentUser = currentUser;
            ViewBag.TotalUpcoming = upcomingShifts.Count;
            ViewBag.TotalPast = pastShifts.Count;

            return View(upcomingShifts);
        }

        // GET: My Tasks
        public ActionResult MyTasks(DateTime? filterDate)
        {
            var currentUser = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            // Get tasks assigned to current user
            var tasks = db.Tasks
                .Include(t => t.AssignedByUser)
                .Where(t => t.AssignedToUserId == currentUser.Id)
                .AsQueryable();

            // Apply date filter if provided
            if (filterDate.HasValue)
            {
                var targetDate = filterDate.Value.Date;
                var nextDay = targetDate.AddDays(1);
                tasks = tasks.Where(t => t.TaskDate >= targetDate && t.TaskDate < nextDay);
            }
            else
            {
                // Default to today's tasks and future tasks
                var today = DateTime.Today;
                tasks = tasks.Where(t => t.TaskDate >= today);
            }

            var taskList = tasks.OrderBy(t => t.TaskDate).ThenBy(t => t.DueTime).ToList();

            ViewBag.CurrentUser = currentUser;
            ViewBag.FilterDate = filterDate;
            ViewBag.TotalTasks = taskList.Count;
            ViewBag.PendingTasks = taskList.Count(t => t.Status == "Assigned");
            ViewBag.InProgressTasks = taskList.Count(t => t.Status == "In Progress");
            ViewBag.CompletedTasks = taskList.Count(t => t.Status == "Completed");

            return View(taskList);
        }

        // POST: Update Task Status
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateMyTaskStatus(int taskId, string status, string completionNotes = "")
        {
            var currentUser = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);
            if (currentUser == null)
            {
                TempData["Error"] = "User not found. Please log in again.";
                return RedirectToAction("MyTasks");
            }

            try
            {
                var task = db.Tasks.FirstOrDefault(t => t.Id == taskId && t.AssignedToUserId == currentUser.Id);
                if (task == null)
                {
                    TempData["Error"] = "Task not found or not assigned to you.";
                    return RedirectToAction("MyTasks");
                }

                // Only allow certain status transitions by staff
                if (status == "In Progress" || status == "Completed")
                {
                    task.Status = status;
                    
                    if (!string.IsNullOrEmpty(completionNotes))
                    {
                        task.CompletionNotes = completionNotes;
                    }

                    if (status == "Completed")
                    {
                        task.CompletedDate = DateTime.Now;
                    }

                    db.SaveChanges();
                    TempData["Success"] = $"Task '{task.Title}' status updated to '{status}'.";
                }
                else
                {
                    TempData["Error"] = "Invalid status update.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while updating task status: " + ex.Message;
            }

            return RedirectToAction("MyTasks");
        }

        // Helper method to get system settings
        private string GetSystemSetting(string key, string defaultValue)
        {
            var setting = db.SystemSettings.FirstOrDefault(x => x.SettingKey == key);
            return setting != null ? setting.SettingValue : defaultValue;
        }

        #region Leave Management

        // GET: Request Leave
        [Authorize(Roles = "Waiter")]
        public ActionResult RequestLeave()
        {
            var currentUser = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            var model = new LeaveRequestViewModel
            {
                StartDate = DateTime.Today.AddDays(1), // Default to tomorrow
                EndDate = DateTime.Today.AddDays(1)
            };

            PopulateLeaveTypes(model);
            
            // Ensure leave balance is calculated for this user
            EnsureLeaveBalanceCalculated(currentUser.Id);
            
            // Refresh user data after potential calculation
            currentUser = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);
            
            // Pass leave balance information to view
            ViewBag.LeaveBalance = currentUser != null ? currentUser.LeaveBalance : 0;
            ViewBag.TotalDaysWorked = currentUser != null ? currentUser.TotalDaysWorked : 0;
            ViewBag.LastBalanceUpdate = currentUser != null ? currentUser.LastBalanceUpdate : (DateTime?)null;
            ViewBag.DaysWorkedPerLeaveDay = GetSystemSetting("DaysWorkedPerLeaveDay", "20");
            
            return View(model);
        }

        // POST: Request Leave
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Waiter")]
        public ActionResult RequestLeave(LeaveRequestViewModel model)
        {
            // Debug information
            System.Diagnostics.Debug.WriteLine("RequestLeave POST called");
            System.Diagnostics.Debug.WriteLine($"Leave Type: {model.LeaveType}");
            System.Diagnostics.Debug.WriteLine($"Files Count: {Request.Files.Count}");
            
            if (Request.Files.Count > 0)
            {
                HttpPostedFileBase studyProof = Request.Files["studyProofFile"];
                HttpPostedFileBase sickLeaveFile = Request.Files["sickLeaveFile"];
                System.Diagnostics.Debug.WriteLine($"Study Proof File: {(studyProof != null ? studyProof.FileName : "null")}");
                System.Diagnostics.Debug.WriteLine($"Study Proof Content Length: {(studyProof != null ? studyProof.ContentLength.ToString() : "null")}");
                System.Diagnostics.Debug.WriteLine($"Sick Leave File: {(sickLeaveFile != null ? sickLeaveFile.FileName : "null")}");
                System.Diagnostics.Debug.WriteLine($"Sick Leave Content Length: {(sickLeaveFile != null ? sickLeaveFile.ContentLength.ToString() : "null")}");
            }
            
            if (ModelState.IsValid)
            {
                // Validation: End date should be >= Start date
                if (model.EndDate < model.StartDate)
                {
                    ModelState.AddModelError("EndDate", "End date must be on or after start date.");
                }

                // Validation: Cannot request leave for past dates
                if (model.StartDate < DateTime.Today)
                {
                    ModelState.AddModelError("StartDate", "Cannot request leave for past dates.");
                }

                // Enforce study proof when Study Leave selected
                HttpPostedFileBase studyProof = Request.Files["studyProofFile"];
                HttpPostedFileBase sickLeaveFile = Request.Files["sickLeaveFile"];
                string savedProofFileName = null;
                string savedSickLeaveFileName = null;
                
                if (model.LeaveType == "Study Leave")
                {
                    System.Diagnostics.Debug.WriteLine("Study Leave selected, checking for file");
                    
                    if (studyProof == null || studyProof.ContentLength == 0)
                    {
                        System.Diagnostics.Debug.WriteLine("No file uploaded");
                        ModelState.AddModelError("", "Please upload study proof (registration/exam schedule) for Study Leave.");
                    }
                    else
                    {
                        try
                        {
                            System.Diagnostics.Debug.WriteLine("Processing uploaded file");
                            var currentUserCheck = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);
                            int uid = currentUserCheck?.Id ?? 0;
                            
                            // Ensure the path exists
                            var root = Server.MapPath("~/Images/Uploads");
                            if (!Directory.Exists(root))
                            {
                                Directory.CreateDirectory(root);
                            }
                            
                            var folder = Path.Combine(root, $"LeaveProof/{uid}");
                            if (!Directory.Exists(folder))
                            {
                                Directory.CreateDirectory(root);
                            }
                            
                            var safeName = Path.GetFileName(studyProof.FileName);
                            var fullPath = Path.Combine(folder, safeName);
                            
                            System.Diagnostics.Debug.WriteLine($"Saving file to: {fullPath}");
                            studyProof.SaveAs(fullPath);
                            savedProofFileName = $"LeaveProof/{uid}/{safeName}";
                            System.Diagnostics.Debug.WriteLine($"File saved as: {savedProofFileName}");
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"Error saving file: {ex.Message}");
                            ModelState.AddModelError("", "Failed to save study proof: " + ex.Message);
                        }
                    }
                }
                
                // Handle sick leave documentation (optional)
                if (model.LeaveType == "Sick Leave" && sickLeaveFile != null && sickLeaveFile.ContentLength > 0)
                {
                    System.Diagnostics.Debug.WriteLine("Sick Leave selected with file, processing upload");
                    try
                    {
                        var currentUserCheck = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);
                        int uid = currentUserCheck?.Id ?? 0;
                        
                        // Ensure the path exists
                        var root = Server.MapPath("~/Images/Uploads");
                        if (!Directory.Exists(root))
                        {
                            Directory.CreateDirectory(root);
                        }
                        
                        var folder = Path.Combine(root, $"LeaveProof/{uid}");
                        if (!Directory.Exists(folder))
                        {
                            Directory.CreateDirectory(folder);
                        }
                        
                        var safeName = Path.GetFileName(sickLeaveFile.FileName);
                        var fullPath = Path.Combine(folder, safeName);
                        
                        System.Diagnostics.Debug.WriteLine($"Saving sick leave file to: {fullPath}");
                        sickLeaveFile.SaveAs(fullPath);
                        savedSickLeaveFileName = $"LeaveProof/{uid}/{safeName}";
                        System.Diagnostics.Debug.WriteLine($"Sick leave file saved as: {savedSickLeaveFileName}");
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error saving sick leave file: {ex.Message}");
                        ModelState.AddModelError("", "Failed to save sick leave documentation: " + ex.Message);
                    }
                }

                if (ModelState.IsValid)
                {
                    try
                    {
                        var currentUser = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);
                        if (currentUser == null)
                        {
                            TempData["Error"] = "User not found. Please log in again.";
                            PopulateLeaveTypes(model);
                            return View(model);
                        }

                        // Calculate total days
                        var totalDays = (model.EndDate - model.StartDate).Days + 1;

                        // Check leave balance
                        if (currentUser.LeaveBalance < totalDays)
                        {
                            TempData["Error"] = $"Insufficient leave balance. You have {currentUser.LeaveBalance:F1} days available, but requesting {totalDays} days. Please work more days to earn additional leave or reduce your request.";
                            PopulateLeaveTypes(model);
                            return View(model);
                        }

                                                    var leave = new Leave
                            {
                                UserId = currentUser.Id,
                                LeaveType = model.LeaveType,
                                StartDate = model.StartDate,
                                EndDate = model.EndDate,
                                Reason = model.Reason,
                                Notes = BuildLeaveNotes(savedProofFileName, savedSickLeaveFileName),
                                Status = "Pending",
                                RequestDate = DateTime.Now,
                                TotalDays = totalDays
                            };

                        db.Leaves.Add(leave);
                        db.SaveChanges();

                        TempData["Success"] = "Leave request submitted successfully. You will be notified once it's reviewed.";
                        return RedirectToAction("MyLeaveRequests");
                    }
                    catch (Exception ex)
                    {
                        TempData["Error"] = "An error occurred while submitting your leave request: " + ex.Message;
                    }
                }
            }

            PopulateLeaveTypes(model);
            return View(model);
        }

        // Helper method to build leave notes with documentation references
        private string BuildLeaveNotes(string studyProofFileName, string sickLeaveFileName)
        {
            var notes = new List<string>();
            
            if (!string.IsNullOrEmpty(studyProofFileName))
            {
                notes.Add($"StudyProof: {studyProofFileName}");
            }
            
            if (!string.IsNullOrEmpty(sickLeaveFileName))
            {
                notes.Add($"SickLeaveDoc: {sickLeaveFileName}");
            }
            
            return notes.Count > 0 ? string.Join("; ", notes) : null;
        }

        // GET: My Leave Requests
        [Authorize(Roles = "Waiter")]
        public ActionResult MyLeaveRequests()
        {
            var currentUser = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            var leaveRequests = db.Leaves
                .Include(l => l.ApprovedByUser)
                .Where(l => l.UserId == currentUser.Id)
                .OrderByDescending(l => l.RequestDate)
                .ToList()
                .Select(l => new LeaveListViewModel
                {
                    Id = l.Id,
                    StaffName = currentUser.Fullname,
                    LeaveType = l.LeaveType,
                    StartDate = l.StartDate,
                    EndDate = l.EndDate,
                    TotalDays = l.TotalDays,
                    Reason = l.Reason,
                    Status = l.Status,
                    RequestDate = l.RequestDate,
                    ApprovedByName = l.ApprovedByUser?.Fullname,
                    ApprovalDate = l.ApprovalDate,
                    AdminComments = l.AdminComments
                }).ToList();

            return View(leaveRequests);
        }

        // Helper method to populate leave types
        private void PopulateLeaveTypes(LeaveRequestViewModel model)
        {
            var leaveTypes = new List<SelectListItem>
            {
                new SelectListItem { Text = "Select Leave Type", Value = "", Selected = string.IsNullOrEmpty(model.LeaveType) },
                new SelectListItem { Text = "Annual Leave", Value = "Annual Leave", Selected = model.LeaveType == "Annual Leave" },
                new SelectListItem { Text = "Sick Leave", Value = "Sick Leave", Selected = model.LeaveType == "Sick Leave" },
                new SelectListItem { Text = "Emergency Leave", Value = "Emergency Leave", Selected = model.LeaveType == "Emergency Leave" },
                new SelectListItem { Text = "Personal Leave", Value = "Personal Leave", Selected = model.LeaveType == "Personal Leave" },
                new SelectListItem { Text = "Maternity Leave", Value = "Maternity Leave", Selected = model.LeaveType == "Maternity Leave" },
                new SelectListItem { Text = "Paternity Leave", Value = "Paternity Leave", Selected = model.LeaveType == "Paternity Leave" },
                new SelectListItem { Text = "Study Leave", Value = "Study Leave", Selected = model.LeaveType == "Study Leave" }
            };

            model.LeaveTypes = leaveTypes;
        }

        // Helper method to update leave balance after clock-out
        private void UpdateLeaveBalance(int userId)
        {
            try
            {
                var autoCalculate = GetSystemSetting("AutoCalculateLeaveBalance", "true").ToLower() == "true";
                if (!autoCalculate) return;

                var daysWorkedPerLeaveDay = int.Parse(GetSystemSetting("DaysWorkedPerLeaveDay", "20"));
                CalculateLeaveBalance(userId, daysWorkedPerLeaveDay);
            }
            catch (Exception)
            {
                // Silently fail to avoid affecting the main clock-out process
            }
        }

        // Ensure leave balance is calculated for a user
        private void EnsureLeaveBalanceCalculated(int userId)
        {
            try
            {
                var user = db.Users.Find(userId);
                if (user == null) return;

                // Check if balance was never calculated or is very old
                if (!user.LastBalanceUpdate.HasValue || 
                    user.LastBalanceUpdate.Value < DateTime.Now.AddDays(-7))
                {
                    var daysWorkedPerLeaveDay = int.Parse(GetSystemSetting("DaysWorkedPerLeaveDay", "20"));
                    CalculateLeaveBalance(userId, daysWorkedPerLeaveDay);
                }
            }
            catch (Exception)
            {
                // Silently fail to avoid breaking the page
            }
        }

        // Calculate leave balance for a specific staff member
        private void CalculateLeaveBalance(int userId, int daysWorkedPerLeaveDay)
        {
            var user = db.Users.Find(userId);
            if (user == null) return;

            // Count unique days worked (clock-ins with clock-outs)
            var completedRecords = db.TimeTrackings
                .Where(t => t.UserId == userId && t.ClockOutTime.HasValue)
                .ToList(); // Materialize to avoid multiple database calls

            var daysWorked = completedRecords
                .Select(t => t.WorkDate.Date)
                .Distinct()
                .Count();

            // Calculate total leave days earned
            var earnedLeaveDays = (decimal)daysWorked / daysWorkedPerLeaveDay;

            // Calculate used leave days (approved leave requests)
            var usedLeaveDays = db.Leaves
                .Where(l => l.UserId == userId && l.Status == "Approved")
                .Sum(l => (decimal?)l.TotalDays) ?? 0;

            // Update user's leave balance
            user.TotalDaysWorked = daysWorked;
            user.LeaveBalance = earnedLeaveDays - usedLeaveDays;
            user.LastBalanceUpdate = DateTime.Now;

            db.SaveChanges();
        }

        #endregion

        // GET: My Payroll History
        [Authorize(Roles = "Waiter")]
        public ActionResult MyPayrollHistory()
        {
            try
            {
                var currentUser = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);
                if (currentUser == null) { return RedirectToAction("Login", "Account", new { area = "" }); }

                // Get all payroll records for this user
                var payrollHistory = db.Payrolls
                    .Where(p => p.UserId == currentUser.Id)
                    .OrderByDescending(p => p.PeriodStart)
                    .Select(p => new PayrollHistoryViewModel
                    {
                        Id = p.Id,
                        StaffName = p.Staff.Fullname,
                        Role = "Waiter",
                        PeriodStart = p.PeriodStart,
                        PeriodEnd = p.PeriodEnd,
                        DaysWorked = p.DaysWorked,
                        BaseSalary = p.BaseSalary,
                        BonusAmount = p.BonusAmount,
                        DeductionAmount = p.DeductionAmount,
                        NetSalary = p.NetSalary,
                        Status = p.Status,
                        CreatedDate = p.CreatedDate,
                        CreatedByName = p.CreatedByUser.Fullname,
                        ApprovedDate = p.ApprovedDate,
                        ApprovedByName = p.ApprovedByUser != null ? p.ApprovedByUser.Fullname : null,
                        PaidDate = p.PaidDate,
                        PaymentReference = p.PaymentReference
                    }).ToList();

                ViewBag.TotalPayrolls = payrollHistory.Count;
                ViewBag.PaidPayrolls = payrollHistory.Count(p => p.Status == "Paid");
                ViewBag.PendingPayrolls = payrollHistory.Count(p => p.Status == "Pending");
                ViewBag.ApprovedPayrolls = payrollHistory.Count(p => p.Status == "Approved");
                ViewBag.TotalEarned = payrollHistory.Where(p => p.Status == "Paid").Sum(p => p.NetSalary);

                return View(payrollHistory);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading payroll history: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // GET: Current Month Payroll Status
        [Authorize(Roles = "Waiter")]
        public ActionResult CurrentMonthPayroll()
        {
            try
            {
                var currentUser = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);
                if (currentUser == null) { return RedirectToAction("Login", "Account", new { area = "" }); }

                var currentMonth = DateTime.Now.Month;
                var currentYear = DateTime.Now.Year;
                var startOfMonth = new DateTime(currentYear, currentMonth, 1);
                var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);

                // Check if payroll exists for current month
                var currentMonthPayroll = db.Payrolls
                    .Where(p => p.UserId == currentUser.Id && 
                               p.PeriodStart >= startOfMonth && 
                               p.PeriodEnd <= endOfMonth)
                    .FirstOrDefault();

                if (currentMonthPayroll != null)
                {
                    var payrollViewModel = new PayrollHistoryViewModel
                    {
                        Id = currentMonthPayroll.Id,
                        StaffName = currentMonthPayroll.Staff.Fullname,
                        Role = "Waiter",
                        PeriodStart = currentMonthPayroll.PeriodStart,
                        PeriodEnd = currentMonthPayroll.PeriodEnd,
                        DaysWorked = currentMonthPayroll.DaysWorked,
                        BaseSalary = currentMonthPayroll.BaseSalary,
                        BonusAmount = currentMonthPayroll.BonusAmount,
                        DeductionAmount = currentMonthPayroll.DeductionAmount,
                        NetSalary = currentMonthPayroll.NetSalary,
                        Status = currentMonthPayroll.Status,
                        CreatedDate = currentMonthPayroll.CreatedDate,
                        CreatedByName = currentMonthPayroll.CreatedByUser.Fullname,
                        ApprovedDate = currentMonthPayroll.ApprovedDate,
                        ApprovedByName = currentMonthPayroll.ApprovedByUser != null ? currentMonthPayroll.ApprovedByUser.Fullname : null,
                        PaidDate = currentMonthPayroll.PaidDate,
                        PaymentReference = currentMonthPayroll.PaymentReference
                    };

                    ViewBag.HasPayroll = true;
                    ViewBag.Payroll = payrollViewModel;
                }
                else
                {
                    ViewBag.HasPayroll = false;
                    ViewBag.Message = "No payroll has been processed for the current month yet.";
                }

                // Get current month's time tracking summary
                var timeRecords = db.TimeTrackings
                    .Where(t => t.UserId == currentUser.Id && 
                               t.WorkDate >= startOfMonth && 
                               t.WorkDate <= endOfMonth &&
                               t.ClockOutTime.HasValue)
                    .ToList();

                var daysWorked = timeRecords.Select(t => t.WorkDate.Date).Distinct().Count();
                var totalHours = timeRecords.Sum(t => t.TotalHours ?? 0);

                ViewBag.DaysWorked = daysWorked;
                ViewBag.TotalHours = totalHours;
                ViewBag.StartOfMonth = startOfMonth;
                ViewBag.EndOfMonth = endOfMonth;

                return View();
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading current month payroll: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // GET: Self Assessments
        public ActionResult SelfAssessments()
        {
            var currentUser = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);
            if (currentUser == null) return RedirectToAction("Login", "Account", new { area = "" });

            var reviews = db.PerformanceReviews
                .Where(r => r.UserId == currentUser.Id)
                .OrderByDescending(r => r.PeriodEnd)
                .ToList();

            return View(reviews);
        }

        // GET: Fill Self Assessment
        public ActionResult FillSelfAssessment(int id)
        {
            var currentUser = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);
            if (currentUser == null) return RedirectToAction("Login", "Account", new { area = "" });

            var review = db.PerformanceReviews.FirstOrDefault(r => r.Id == id && r.UserId == currentUser.Id);
            if (review == null) { TempData["Error"] = "Review not found"; return RedirectToAction("SelfAssessments"); }

            var model = new SelfAssessmentViewModel
            {
                ReviewId = review.Id,
                PeriodStart = review.PeriodStart,
                PeriodEnd = review.PeriodEnd,
                StaffSelfRatingOverall = review.StaffSelfRatingOverall,
                StaffSelfFeedback = review.StaffSelfFeedback,
                IsSubmitted = review.StaffSubmittedDate.HasValue
            };
            return View(model);
        }

        // POST: Fill Self Assessment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult FillSelfAssessment(SelfAssessmentViewModel model, string submit = null)
        {
            var currentUser = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);
            if (currentUser == null) return RedirectToAction("Login", "Account", new { area = "" });

            var review = db.PerformanceReviews.FirstOrDefault(r => r.Id == model.ReviewId && r.UserId == currentUser.Id);
            if (review == null) { TempData["Error"] = "Review not found"; return RedirectToAction("SelfAssessments"); }

            review.StaffSelfRatingOverall = model.StaffSelfRatingOverall;
            review.StaffSelfFeedback = model.StaffSelfFeedback;
            if (!string.IsNullOrEmpty(submit))
            {
                review.StaffSubmittedDate = DateTime.Now;
                if (string.IsNullOrEmpty(review.Status) || review.Status == "Not Started")
                {
                    review.Status = "In Progress"; // Admin can later set Review Complete
                }
            }
            db.SaveChanges();
            TempData["Success"] = string.IsNullOrEmpty(submit) ? "Draft saved." : "Self-assessment submitted.";
            return RedirectToAction("SelfAssessments");
        }

        // POST: Create Self Assessment (staff-initiated)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateSelfAssessment(DateTime start, DateTime end)
        {
            var currentUser = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);
            if (currentUser == null) return RedirectToAction("Login", "Account", new { area = "" });

            if (end < start)
            {
                TempData["Error"] = "End date must be on or after start date.";
                return RedirectToAction("SelfAssessments");
            }

            // Reuse existing review for same period if present
            var existing = db.PerformanceReviews.FirstOrDefault(r => r.UserId == currentUser.Id && r.PeriodStart == start && r.PeriodEnd == end);
            if (existing != null)
            {
                TempData["Success"] = "Opened existing self-assessment for the selected period.";
                return RedirectToAction("FillSelfAssessment", new { id = existing.Id });
            }

            var review = new PerformanceReview
            {
                UserId = currentUser.Id,
                PeriodStart = start,
                PeriodEnd = end,
                Status = "Not Started"
            };
            db.PerformanceReviews.Add(review);
            db.SaveChanges();

            TempData["Success"] = "Self-assessment created. You can complete it now.";
            return RedirectToAction("FillSelfAssessment", new { id = review.Id });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}