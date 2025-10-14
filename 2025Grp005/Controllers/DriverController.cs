using _2025Grp005.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.Mvc;

namespace _2025Grp005.Controllers
{
    public class DriverController : Controller
    {
        // GET: Driver
        Db db = new Db();


        [Authorize]
        public ActionResult NewDeliveries()
        {
            List<DeliveryVM> de = new List<DeliveryVM>();

            // Materialize the query first to avoid DataReader conflicts
            var deliveries = db.Deliveries.Where(x => x.DriverName == User.Identity.Name).ToList();

            foreach (var delivery in deliveries)
            {
                // Get the order in a separate query
                var order = db.Orders.Find(delivery.OrderId);

                de.Add(new DeliveryVM
                {
                    Id = delivery.Id,
                    OrderId = delivery.OrderId,
                    VehicleId = delivery.VehicleId,
                    NumberPlate = delivery.NumberPlate,
                    DriverId = delivery.DriverId,
                    DriverName = delivery.DriverName,
                    Destination = delivery.Destination,
                    PickUpTime = delivery.PickUpTime,
                    PickUpAddress = delivery.PickUpAddress,
                    Date = delivery.Date,
                    DriverConfirm = delivery.DriverConfirm,
                    Orderstatusnum = order != null ? order.Statusnum : 0
                });
            }

            return View(de);
        }

        public ActionResult StartDelivery(int id)
        {
            Delivery del = db.Deliveries.Find(id);

            Order ord = db.Orders.Find(del.OrderId);
            ord.Statusnum = 4;
            ord.Status = "OUT FOR DELIVERY";
            db.SaveChanges();


            string _sender = "zuzokuhlembhele1@gmail.com";
            string _password = "vyaomayninzrmxej";

            SmtpClient client = new SmtpClient("smtp.gmail.com");

            client.Port = 587;

           

            string recipient = ord.User.Email;

            client.DeliveryMethod = SmtpDeliveryMethod.Network;
            client.UseDefaultCredentials = false;
            System.Net.NetworkCredential credentials =
            new System.Net.NetworkCredential(_sender, _password);
            client.EnableSsl = true;
            client.Credentials = credentials;
            try
            {
                var mail = new MailMessage(_sender.Trim(), recipient.Trim());
                mail.Subject = "ORDER OUT FOR DELIVERY";
                mail.Body = "<HTML><BODY><p>Plese NOTE: Your Order is out for Delivery</p><br><br>" + "<br />DATE and TIME: " + "</ div > " + " <br></BODY></HTML>";
                mail.IsBodyHtml = true;
                //client.Send(mail);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw ex;
            }



            return View(del);
        }

        [HttpGet]
        public ActionResult SignDelivery(int id)
        {
            Delivery del = db.Deliveries.Find(id);

            return View(del);
        }





        public ActionResult SignDeliveryPost(string email, int delid, int id)
        {

            var orders = db.Orders.Where(x => x.OrderId == id && x.User.Email == email && x.OrderId == id).FirstOrDefault();
            Delivery del = db.Deliveries.Find(delid);
            if (orders != null)
            {
                int ordidd = orders.OrderId;

                Order order = db.Orders.Find(ordidd);
                order.Status = "DELIVERED";
                order.Statusnum = 5;
                db.SaveChanges();

                Vehicle vh = db.Vehicles.Find(del.VehicleId);
                vh.Status = "AVAILABLE";
                db.SaveChanges();

                User d = db.Users.Find(del.DriverId);
                d.isBooked = false;
                db.SaveChanges();




                return Redirect("/Driver/SignResult?id=" + id);
            }
            else
            {
                return Redirect("/Driver/Signfailed?id=" + id);
            }


        }



        public ActionResult SignResult(int id)
        {
            return View();
        }


        public ActionResult Signfailed(int id)
        {
            return View();
        }


        public ActionResult PickUpOrder(int id)
        {
            Delivery del = db.Deliveries.Find(id);
            return View(del);
        }



        public ActionResult ScanQr(int id)
        {
            ViewBag.Id = id;
            return View();
        }



        public ActionResult Scan()
        {
            return View();
        }


        public ActionResult VerifyScan(string qr)
        {
            int id = 0;
            var orders = db.Orders.Where(x => x.OrderCode == qr).FirstOrDefault();
            if (orders != null)
            {
                if (orders.DeliveryId !=  null && orders.DeliveryId != 0)
                {
                    Delivery del = db.Deliveries.Find(orders.DeliveryId);
                    if (orders != null && del != null)
                    {
                        int ordidd = orders.OrderId;

                        Order order = db.Orders.Find(ordidd);
                        order.Status = "DELIVERED";
                        order.Statusnum = 5;
                        db.SaveChanges();

                        Vehicle vh = db.Vehicles.Find(del.VehicleId);
                        vh.Status = "AVAILABLE";
                        db.SaveChanges();

                        User d = db.Users.Find(del.DriverId);
                        d.isBooked = false;
                        db.SaveChanges();


                        id = del.Id;

                        return Redirect("/Driver/SignResult?id=" + id);
                    }
                    else
                    {
                        return Redirect("/Driver/Signfailed?id=" + id);
                    }
                }
                else
                {
                    return Redirect("/Driver/Signfailed?id=" + id);
                }

            }
            else
            {
                return Redirect("/Driver/Signfailed?id=" + id);
            }


        }

        // GET: My Tasks (for drivers)
        [Authorize]
        public ActionResult MyTasks(DateTime? filterDate)
        {
            var currentUser = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Get tasks assigned to current user (driver)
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

        // POST: Update Task Status (for drivers)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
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

        // GET: Driver Dashboard/Index
        [Authorize(Roles = "Driver")]
        public ActionResult Index()
        {
            var currentUser = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            // Get current time tracking status
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);
            var currentTimeRecord = db.TimeTrackings
                .FirstOrDefault(t => t.UserId == currentUser.Id && 
                                   t.WorkDate >= today && 
                                   t.WorkDate < tomorrow && 
                                   t.ClockOutTime == null);

            ViewBag.CurrentUser = currentUser;
            ViewBag.IsCurrentlyClockedIn = currentTimeRecord != null;
            ViewBag.ClockInTime = currentTimeRecord != null ? currentTimeRecord.ClockInTime : (DateTime?)null;

            // Get today's tasks
            var todaysTasks = db.Tasks
                .Include(t => t.AssignedByUser)
                .Where(t => t.AssignedToUserId == currentUser.Id && 
                           t.TaskDate >= today && 
                           t.TaskDate < tomorrow)
                .OrderBy(t => t.DueTime)
                .ToList();

            ViewBag.TodaysTasks = todaysTasks;

            // Get today's shifts
            var todaysShifts = db.Shifts
                .Where(s => s.StaffId == currentUser.Id && 
                           s.ShiftDate >= today && 
                           s.ShiftDate < tomorrow)
                .OrderBy(s => s.StartTime)
                .ToList();

            ViewBag.TodaysShifts = todaysShifts;

            return View();
        }

        // GET: Clock In/Out
        [Authorize(Roles = "Driver")]
        public ActionResult ClockIn()
        {
            var currentUser = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);
            if (currentUser == null)
            {
                TempData["Error"] = "User not found. Please log in again.";
                return RedirectToAction("Index");
            }

            try
            {
                var today = DateTime.Today;
                var tomorrow = today.AddDays(1);
                var existingRecord = db.TimeTrackings
                    .FirstOrDefault(t => t.UserId == currentUser.Id && 
                                       t.WorkDate >= today && 
                                       t.WorkDate < tomorrow && 
                                       t.ClockOutTime == null);

                if (existingRecord != null)
                {
                    TempData["Error"] = "You are already clocked in!";
                    return RedirectToAction("Index");
                }

                // Check if shift validation is required
                var requireScheduledShift = GetSystemSetting("RequireScheduledShift", "false").ToLower() == "true";
                
                if (requireScheduledShift)
                {
                    var nextDay = today.AddDays(1);
                    var scheduledShift = db.Shifts.FirstOrDefault(s => 
                        s.StaffId == currentUser.Id && 
                        s.ShiftDate >= today && s.ShiftDate < nextDay);

                    if (scheduledShift == null)
                    {
                        TempData["Error"] = "You cannot clock in because you don't have a scheduled shift for today. Please contact your manager.";
                        return RedirectToAction("Index");
                    }
                }

                var timeRecord = new TimeTracking
                {
                    UserId = currentUser.Id,
                    ClockInTime = DateTime.Now,
                    WorkDate = DateTime.Now,
                    Status = "Active"
                };

                db.TimeTrackings.Add(timeRecord);
                db.SaveChanges();

                TempData["Success"] = "Successfully clocked in!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while clocking in: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

        // GET: Clock Out
        [Authorize(Roles = "Driver")]
        public ActionResult ClockOut()
        {
            var currentUser = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);
            if (currentUser == null)
            {
                TempData["Error"] = "User not found. Please log in again.";
                return RedirectToAction("Index");
            }

            try
            {
                var today = DateTime.Today;
                var tomorrow = today.AddDays(1);
                var timeRecord = db.TimeTrackings
                    .FirstOrDefault(t => t.UserId == currentUser.Id && 
                                       t.WorkDate >= today && 
                                       t.WorkDate < tomorrow && 
                                       t.ClockOutTime == null);

                if (timeRecord == null)
                {
                    TempData["Error"] = "No active clock-in record found!";
                    return RedirectToAction("Index");
                }

                timeRecord.ClockOutTime = DateTime.Now;
                timeRecord.Status = "Completed";
                
                // Calculate total hours
                var duration = timeRecord.ClockOutTime.Value - timeRecord.ClockInTime;
                timeRecord.TotalHours = (decimal)duration.TotalHours;

                db.SaveChanges();

                // Auto-update leave balance if enabled
                UpdateLeaveBalance(currentUser.Id);

                TempData["Success"] = "Successfully clocked out!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while clocking out: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

        // GET: Time Records
        [Authorize(Roles = "Driver")]
        public ActionResult TimeRecords()
        {
            var currentUser = db.Users.FirstOrDefault(x => x.Email == User.Identity.Name);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            var timeRecords = db.TimeTrackings
                .Where(t => t.UserId == currentUser.Id)
                .OrderByDescending(t => t.WorkDate)
                .ThenByDescending(t => t.ClockInTime)
                .ToList();

            ViewBag.CurrentUser = currentUser;
            return View(timeRecords);
        }

        // GET: My Schedule
        [Authorize(Roles = "Driver")]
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

        // Helper method to get system settings
        private string GetSystemSetting(string key, string defaultValue)
        {
            var setting = db.SystemSettings.FirstOrDefault(x => x.SettingKey == key);
            return setting != null ? setting.SettingValue : defaultValue;
        }

        #region Leave Management

        // GET: Request Leave
        [Authorize(Roles = "Driver")]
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
        [Authorize(Roles = "Driver")]
        public ActionResult RequestLeave(LeaveRequestViewModel model)
        {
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
                            Notes = model.Notes,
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

        // GET: My Leave Requests
        [Authorize(Roles = "Driver")]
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
        [Authorize(Roles = "Driver")]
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
                        Role = "Driver",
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
        [Authorize(Roles = "Driver")]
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
                        Role = "Driver",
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

        [Authorize(Roles = "Driver")]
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

        [Authorize(Roles = "Driver")]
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

        [Authorize(Roles = "Driver")]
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
                    review.Status = "In Progress";
                }
            }
            db.SaveChanges();
            TempData["Success"] = string.IsNullOrEmpty(submit) ? "Draft saved." : "Self-assessment submitted.";
            return RedirectToAction("SelfAssessments");
        }

    }
}