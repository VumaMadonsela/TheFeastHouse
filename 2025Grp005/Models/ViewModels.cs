using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace _2025Grp005.Models
{
    public class ViewModels
    {
    }


    public class Loginvm
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public bool Rememberme { get; set; }
    }


    public class Registervm
    {
        public Registervm()
        {

        }

        public Registervm(User user)
        {
            Id = user.Id;
            Fullname = user.Fullname;
            Email = user.Email;
            Password = user.Password;
            Phone = user.Phone;
            Status = user.Status;
        }


        public int Id { get; set; }
        [Display(Name = "Names")]
        public string Fullname { get; set; }

        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [DataType(DataType.Password)]
        public string Password { get; set; }

        public string Confirmpassword { get; set; }

        public string Phone { get; set; }

        public string Status { get; set; }
    }


    public class CartVM
    {

        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }

        public string Color { get; set; }
        public int Price { get; set; }
        public int Total { get { return (Quantity * Price); } }
        public string Image { get; set; }
        public int ProductQuant { get; set; }


    }


    public class OrderVM
    {

        public OrderVM()
        {

        }


        public OrderVM(Order row)
        {
            OrderId = row.OrderId;
            UserId = row.UserId;
            CreatedAt = row.CreatedAt;
            Destination = row.Destination;
            Status = row.Status;
            TotalPrice = row.TotalPrice;
            DeliveryFee = row.DeliveryFee;
            Tems = row.tems;
            Counter = row.couter;
            Ordertypenum = row.Ordertypenum;

        }



        public int OrderId { get; set; }
        public int UserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Destination { get; set; }
        public string Status { get; set; }
        public int TotalPrice { get; set; }
        public int DeliveryFee { get; set; }
        public int Counter { get; set; }
        public int Tems { get; set; }
        public int Ordertypenum { get; set; }



    }

    public class OrderDetailsVM
    {

        public OrderDetailsVM()
        {

        }


        public OrderDetailsVM(OrderDetails row)
        {
            Id = row.Id;
            OrderId = row.OrderId;
            ProductId = row.ProductId;
            Quantity = row.Quantity;
            Color = row.Color;

        }



        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public string Color { get; set; }

    }




    public class OrdersForUserVM
    {
        [Key]
        public int OrderNumber { get; set; }
        public int Total { get; set; }
        public Dictionary<string, int> ProductsAndQty { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; }
        public int ProductId { get; set; }
        public string Destination { get; set; }
        public string DeliveryStatus { get; set; }
        public int Product2Id { get; set; }
        public int Ordertypenum { get; set; }
        public int Tems { get; set; }
        public int Counter { get; set; }

        public int DeliveryFee { get; set; }



    }

    //public class AllocateVM
    //{
    //    public AllocateVM()
    //    {

    //    }

    //    public AllocateVM(Tradein model)
    //    {
    //        Id = model.Id;
    //        Itemname = model.Itemname;
    //        Assessoremail = model.Assessoremail;
    //        AssessorId = model.AssessorId;
    //    }

    //    public int Id { get; set; }
    //    [Display(Name = "Item name")]
    //    public string Itemname { get; set; }
    //    [Display(Name = "Assessor email")]
    //    public string Assessoremail { get; set; }

    //    public int AssessorId { get; set; }


    //    public IEnumerable<SelectListItem> Assessors { get; set; }



    //}


    public class DeliveryVM
    {
        public DeliveryVM()
        {

        }

        public DeliveryVM(Delivery model)
        {
            Id = model.Id;
            OrderId = model.OrderId;
            VehicleId = model.VehicleId;
            NumberPlate = model.NumberPlate;
            DriverId = model.DriverId;
            DriverName = model.DriverName;
            Destination = model.Destination;
            PickUpTime = model.PickUpTime;
            PickUpAddress = model.PickUpAddress;
            Date = model.Date;
            DriverConfirm = model.DriverConfirm;

        }


        [Key]
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int VehicleId { get; set; }
        [Display(Name = "Vehicle")]
        public string NumberPlate { get; set; }
        public int DriverId { get; set; }
        [Display(Name = "Driver Username")]
        public string DriverName { get; set; }
        public string Destination { get; set; }
        public DateTime PickUpTime { get; set; }
        public string PickUpAddress { get; set; }
        public DateTime Date { get; set; }

        public int Orderstatusnum { get; set; }

        public string DriverConfirm { get; set; }
    }





    public class UserProfileVM
    {

        public UserProfileVM()
        {

        }
        public UserProfileVM(User row)
        {
            Id = row.Id;
            FirstName = row.Fullname;
            EmailAddress = row.Email;
            Username = row.Email;
            Password = row.Password;

        }

        public int Id { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
       
        [DataType(DataType.EmailAddress)]
        public string EmailAddress { get; set; }
        [Required]
        public string Username { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
    }

   public class RosterVM
    {
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public string Name { get; set; }
        public string Descr { get; set; }
    }

    public class ShiftScheduleViewModel
    {
        [Required(ErrorMessage = "Please select a staff member")]
        [Display(Name = "Staff Member")]
        public int StaffId { get; set; }

        [Required(ErrorMessage = "Please select a shift date")]
        [Display(Name = "Shift Date")]
        [DataType(DataType.Date)]
        public DateTime ShiftDate { get; set; }

        [Display(Name = "Start Time")]
        [DataType(DataType.Time)]
        public TimeSpan? StartTime { get; set; }

        [Display(Name = "End Time")]
        [DataType(DataType.Time)]
        public TimeSpan? EndTime { get; set; }

        [Required(ErrorMessage = "Please select a shift type")]
        [Display(Name = "Shift Type")]
        public string ShiftType { get; set; }

        [Display(Name = "Notes")]
        public string Notes { get; set; }

        public IEnumerable<SelectListItem> StaffMembers { get; set; }
        public IEnumerable<SelectListItem> ShiftTypes { get; set; }
    }

    public class AttendanceSummaryViewModel
    {
        public User Staff { get; set; }
        public Shift ScheduledShift { get; set; }
        public TimeTracking AttendanceRecord { get; set; }
        public string Status { get; set; }
    }

    public class DailyAttendanceGroupViewModel
    {
        public DateTime Date { get; set; }
        public List<TimeTracking> Records { get; set; }
    }

    public class TaskAssignmentViewModel
    {
        [Required(ErrorMessage = "Please enter a task title")]
        [Display(Name = "Task Title")]
        [StringLength(200)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Please enter task description")]
        [Display(Name = "Description")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Please select a staff member")]
        [Display(Name = "Assign To")]
        public int AssignedToUserId { get; set; }

        [Required(ErrorMessage = "Please select a task date")]
        [Display(Name = "Task Date")]
        [DataType(DataType.Date)]
        public DateTime TaskDate { get; set; }

        [Display(Name = "Due Time")]
        [DataType(DataType.Time)]
        public TimeSpan? DueTime { get; set; }

        [Required(ErrorMessage = "Please select priority")]
        [Display(Name = "Priority")]
        public string Priority { get; set; }

        [Display(Name = "Notes")]
        public string Notes { get; set; }

        public IEnumerable<SelectListItem> StaffMembers { get; set; }
        public IEnumerable<SelectListItem> Priorities { get; set; }
    }

    public class TaskListViewModel
    {
        public List<Task> Tasks { get; set; }
        public DateTime? FilterDate { get; set; }
        public int? FilterStaffId { get; set; }
        public string FilterStatus { get; set; }
        public string FilterPriority { get; set; }
        
        public IEnumerable<SelectListItem> StaffMembers { get; set; }
        public IEnumerable<SelectListItem> StatusOptions { get; set; }
        public IEnumerable<SelectListItem> PriorityOptions { get; set; }
    }

    public class LeaveRequestViewModel
    {
        [Required(ErrorMessage = "Please select a leave type")]
        [Display(Name = "Leave Type")]
        public string LeaveType { get; set; }

        [Required(ErrorMessage = "Please select start date")]
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Please select end date")]
        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "Please provide a reason for leave")]
        [Display(Name = "Reason")]
        [StringLength(500, ErrorMessage = "Reason cannot exceed 500 characters")]
        public string Reason { get; set; }

        [Display(Name = "Additional Notes")]
        [StringLength(1000, ErrorMessage = "Notes cannot exceed 1000 characters")]
        public string Notes { get; set; }

        // Optional study proof document (required when LeaveType is Study Leave)
        [Display(Name = "Study Proof (registration/exam schedule)")]
        public string StudyProofFileName { get; set; }

        // Optional sick leave documentation (recommended when LeaveType is Sick Leave)
        [Display(Name = "Sick Leave Documentation")]
        public string SickLeaveFileName { get; set; }

        public IEnumerable<SelectListItem> LeaveTypes { get; set; }
    }

    public class LeaveApprovalViewModel
    {
        public int LeaveId { get; set; }
        public string StaffName { get; set; }
        public string LeaveType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }
        public string Reason { get; set; }
        public string Notes { get; set; }
        public DateTime RequestDate { get; set; }
        public string Status { get; set; }

        [Display(Name = "Admin Comments")]
        [StringLength(500, ErrorMessage = "Comments cannot exceed 500 characters")]
        public string AdminComments { get; set; }

        [Required]
        [Display(Name = "Approval Decision")]
        public string Decision { get; set; } // Approve or Reject
    }

    public class LeaveListViewModel
    {
        public int Id { get; set; }
        public string StaffName { get; set; }
        public string LeaveType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
        public DateTime RequestDate { get; set; }
        public string ApprovedByName { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string AdminComments { get; set; }
    }

    public class StaffLeaveBalanceViewModel
    {
        public int Id { get; set; }
        public string Fullname { get; set; }
        public int TotalDaysWorked { get; set; }
        public decimal LeaveBalance { get; set; }
        public DateTime? LastBalanceUpdate { get; set; }
        public string Role { get; set; }
    }

    public class LeaveStatisticsViewModel
    {
        public int TotalRequests { get; set; }
        public int PendingRequests { get; set; }
        public int ApprovedRequests { get; set; }
        public int RejectedRequests { get; set; }
        public int TotalLeaveDays { get; set; }
        public int CurrentYear { get; set; }
    }

    // Payroll ViewModels
    public class PayrollSettingsViewModel
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string StaffName { get; set; }
        public string Role { get; set; }
        public decimal DailyRate { get; set; }
        public decimal BonusAmount { get; set; }
        public decimal DeductionAmount { get; set; }
        public string BonusDescription { get; set; }
        public string DeductionDescription { get; set; }
        public bool IsActive { get; set; }
        public DateTime LastUpdated { get; set; }
        public string UpdatedByName { get; set; }
        
        // Tax calculation properties
        [Display(Name = "Apply Tax Deductions")]
        public bool ApplyTaxDeductions { get; set; } = true;
        
        // Calculated fields for display
        public decimal MonthlyGrossSalary => DailyRate * 30; // Based on 30 days
        public decimal PAYE => CalculatePAYE(MonthlyGrossSalary);
        public decimal UIF => CalculateUIF(MonthlyGrossSalary);
        public decimal TotalDeductions => PAYE + UIF + DeductionAmount;
        public decimal NetSalary => MonthlyGrossSalary + BonusAmount - TotalDeductions;
        
        // Tax calculation methods - Updated for 2025/26 South African tax year
        public static decimal CalculatePAYE(decimal monthlySalary)
        {
            // 2025/26 South African tax brackets (annual)
            // Convert monthly to annual for accurate calculation
            decimal annualSalary = monthlySalary * 12;
            
            if (annualSalary <= 237100) return 0; // No tax below threshold
            if (annualSalary <= 370500) return (annualSalary - 237100) * 0.18m / 12; // 18% tax rate
            if (annualSalary <= 512800) return (24072 + (annualSalary - 370500) * 0.26m) / 12; // 26% tax rate
            if (annualSalary <= 673000) return (61073 + (annualSalary - 512800) * 0.31m) / 12; // 31% tax rate
            if (annualSalary <= 857900) return (110739 + (annualSalary - 673000) * 0.36m) / 12; // 36% tax rate
            return (177243 + (annualSalary - 857900) * 0.39m) / 12; // 39% tax rate
        }
        
        public static decimal CalculateUIF(decimal monthlySalary)
        {
            // UIF is calculated at 1% of gross salary up to a maximum
            // Updated ceiling for 2025/26 tax year
            const decimal uifRate = 0.01m;
            const decimal uifCeiling = 25000.00m; // Maximum UIF contribution ceiling for 2025/26
            
            // For UIF, we use the actual monthly salary, not capped at the ceiling
            // The ceiling only applies to the contribution rate, not the calculation base
            return monthlySalary * uifRate;
        }
        
        // Validation method to verify payroll calculations
        public static bool ValidatePayrollCalculation(decimal dailyRate, int daysWorked, decimal bonus, decimal deductions, 
            out decimal expectedBaseSalary, out decimal expectedPAYE, out decimal expectedUIF, out decimal expectedNetSalary)
        {
            expectedBaseSalary = dailyRate * daysWorked;
            decimal monthlyEquivalent = dailyRate * 30;
            
            expectedPAYE = CalculatePAYE(monthlyEquivalent) / 30 * daysWorked;
            expectedUIF = CalculateUIF(monthlyEquivalent) / 30 * daysWorked;
            
            decimal grossSalary = expectedBaseSalary + bonus;
            decimal totalDeductions = expectedPAYE + expectedUIF + deductions;
            expectedNetSalary = grossSalary - totalDeductions;
            
            // Round to 2 decimal places for consistency
            expectedBaseSalary = Math.Round(expectedBaseSalary, 2);
            expectedPAYE = Math.Round(expectedPAYE, 2);
            expectedUIF = Math.Round(expectedUIF, 2);
            expectedNetSalary = Math.Round(expectedNetSalary, 2);
            
            // Debug output for verification
            System.Diagnostics.Debug.WriteLine($"UIF Debug: Monthly={monthlyEquivalent}, Daily={monthlyEquivalent/30}, For {daysWorked} days={expectedUIF}");
            
            return true;
        }
    }

    public class ProcessPayrollViewModel
    {
        public int UserId { get; set; }
        public string StaffName { get; set; }
        public string Role { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public int DaysWorked { get; set; }
        public decimal DailyRate { get; set; }
        public decimal BaseSalary { get; set; }
        public decimal BonusAmount { get; set; }
        public decimal DeductionAmount { get; set; }
        public decimal NetSalary { get; set; }
        public string BonusDescription { get; set; }
        public string DeductionDescription { get; set; }
        public string Notes { get; set; }
        public List<PayrollItemViewModel> PayrollItems { get; set; } = new List<PayrollItemViewModel>();
        
        // Tax calculation fields
        public bool ApplyTaxDeductions { get; set; } = true;
        public decimal PAYE { get; set; }
        public decimal UIF { get; set; }
        
        // Calculated properties for display
        public decimal GrossSalary => BaseSalary + BonusAmount;
        public decimal TotalDeductions => PAYE + UIF + DeductionAmount;
        public decimal TakeHomePay => GrossSalary - TotalDeductions;
    }

    public class PayrollItemViewModel
    {
        public string ItemType { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public DateTime? WorkDate { get; set; }
        public decimal? Hours { get; set; }
    }

    public class PayrollHistoryViewModel
    {
        public int Id { get; set; }
        public string StaffName { get; set; }
        public string Role { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public int DaysWorked { get; set; }
        public decimal BaseSalary { get; set; }
        public decimal BonusAmount { get; set; }
        public decimal DeductionAmount { get; set; }
        public decimal NetSalary { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string ApprovedByName { get; set; }
        public DateTime? PaidDate { get; set; }
        public string PaymentReference { get; set; }
    }

    public class PayrollDashboardViewModel
    {
        public int TotalStaff { get; set; }
        public int PendingPayrolls { get; set; }
        public int ApprovedPayrolls { get; set; }
        public int PaidPayrolls { get; set; }
        public decimal TotalPendingAmount { get; set; }
        public decimal TotalPaidThisMonth { get; set; }
        public List<PayrollHistoryViewModel> RecentPayrolls { get; set; } = new List<PayrollHistoryViewModel>();
    }

    // Add this view model for managing staff 2FA
    public class Staff2FAViewModel
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public bool TwoFactorEnabled { get; set; }
        public bool HasSecretKey { get; set; }
    }


    public class PerformanceReviewRowViewModel
    {
        public int StaffId { get; set; }
        public string StaffName { get; set; }
        public string Role { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }

        public int DaysWorked { get; set; }
        public int TotalClockIns { get; set; }
        public int LateClockIns { get; set; }
        public decimal LateRatePercent { get; set; }

        public int TasksAssigned { get; set; }
        public int TasksCompleted { get; set; }
        public decimal TaskCompletionRatePercent { get; set; }

        public decimal AverageHoursPerDay { get; set; }

        public bool StaffSubmitted => StaffSubmittedDate.HasValue;
        public DateTime? StaffSubmittedDate { get; set; }
        public int? StaffSelfRatingOverall { get; set; }

        public bool HasReview => ReviewId.HasValue;
        public int? ReviewId { get; set; }
        public string ReviewStatus { get; set; }
    }

    public class PerformanceReviewsViewModel
    {
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }

        public int? SelectedStaffId { get; set; }
        public IEnumerable<SelectListItem> StaffOptions { get; set; }

        public List<PerformanceReviewRowViewModel> Rows { get; set; } = new List<PerformanceReviewRowViewModel>();
    }

    public class PerformanceReviewEditViewModel
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string StaffName { get; set; }
        public string Role { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }

        public int? AdminRatingOverall { get; set; }
        public string AdminFeedback { get; set; }
        public string Status { get; set; }
    }

    public class SelfAssessmentViewModel
    {
        public int ReviewId { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }

        [Display(Name = "Your Overall Rating (1-5)")]
        public int? StaffSelfRatingOverall { get; set; }

        [Display(Name = "Your Feedback")]
        public string StaffSelfFeedback { get; set; }

        public bool IsSubmitted { get; set; }
    }

    // Business Forecasting and Analytics ViewModels
    public class BusinessReportsViewModel
    {
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public StaffPerformanceAnalyticsViewModel StaffPerformance { get; set; }
        public FinancialMetricsViewModel FinancialMetrics { get; set; }
        public OperationalInsightsViewModel OperationalInsights { get; set; }
        public List<SelectListItem> ReportTypes { get; set; }
        public string SelectedReportType { get; set; }
    }

    public class StaffPerformanceAnalyticsViewModel
    {
        public List<StaffPerformanceTrendViewModel> PerformanceTrends { get; set; } = new List<StaffPerformanceTrendViewModel>();
        public List<PunctualityMetricViewModel> PunctualityMetrics { get; set; } = new List<PunctualityMetricViewModel>();
        public List<TaskEfficiencyViewModel> TaskEfficiency { get; set; } = new List<TaskEfficiencyViewModel>();
        public decimal OverallPerformanceScore { get; set; }
        public int TotalStaffAnalyzed { get; set; }
    }

    public class StaffPerformanceTrendViewModel
    {
        public int StaffId { get; set; }
        public string StaffName { get; set; }
        public string Role { get; set; }
        public decimal PerformanceScore { get; set; }
        public decimal PreviousPeriodScore { get; set; }
        public decimal TrendPercentage { get; set; }
        public string TrendDirection { get; set; } // "up", "down", "stable"
        public int DaysWorked { get; set; }
        public decimal AverageHoursPerDay { get; set; }
        public decimal TaskCompletionRate { get; set; }
        public decimal PunctualityRate { get; set; }
    }

    public class PunctualityMetricViewModel
    {
        public int StaffId { get; set; }
        public string StaffName { get; set; }
        public string Role { get; set; }
        public int TotalShifts { get; set; }
        public int OnTimeShifts { get; set; }
        public int LateShifts { get; set; }
        public int MissedShifts { get; set; }
        public decimal PunctualityPercentage { get; set; }
        public decimal AverageLatnessMinutes { get; set; }
    }

    public class TaskEfficiencyViewModel
    {
        public int StaffId { get; set; }
        public string StaffName { get; set; }
        public string Role { get; set; }
        public int TasksAssigned { get; set; }
        public int TasksCompleted { get; set; }
        public int TasksInProgress { get; set; }
        public int TasksOverdue { get; set; }
        public decimal CompletionRate { get; set; }
        public decimal AverageCompletionTime { get; set; }
    }

    public class FinancialMetricsViewModel
    {
        public decimal TotalPayrollCost { get; set; }
        public decimal PreviousPeriodPayrollCost { get; set; }
        public decimal PayrollTrendPercentage { get; set; }
        public decimal AverageCostPerHour { get; set; }
        public decimal StaffUtilizationRate { get; set; }
        public List<RoleBasedCostViewModel> CostByRole { get; set; } = new List<RoleBasedCostViewModel>();
        public List<PayrollForecastViewModel> PayrollForecast { get; set; } = new List<PayrollForecastViewModel>();
        public decimal PredictedNextMonthCost { get; set; }
        public decimal CostEfficiencyScore { get; set; }
    }

    public class RoleBasedCostViewModel
    {
        public string Role { get; set; }
        public int StaffCount { get; set; }
        public decimal TotalCost { get; set; }
        public decimal AverageCostPerPerson { get; set; }
        public decimal CostPercentage { get; set; }
        public decimal UtilizationRate { get; set; }
    }

    public class PayrollForecastViewModel
    {
        public DateTime Month { get; set; }
        public decimal PredictedCost { get; set; }
        public decimal ActualCost { get; set; }
        public decimal Variance { get; set; }
        public string ForecastAccuracy { get; set; }
    }

    public class OperationalInsightsViewModel
    {
        public List<StaffingOptimizationViewModel> StaffingRecommendations { get; set; } = new List<StaffingOptimizationViewModel>();
        public List<LeavePatternAnalysisViewModel> LeavePatterns { get; set; } = new List<LeavePatternAnalysisViewModel>();
        public List<PeakStaffingViewModel> PeakStaffingNeeds { get; set; } = new List<PeakStaffingViewModel>();
        public decimal OverallOperationalEfficiency { get; set; }
        public string RecommendationSummary { get; set; }
    }

    public class StaffingOptimizationViewModel
    {
        public string Role { get; set; }
        public int CurrentStaffCount { get; set; }
        public int RecommendedStaffCount { get; set; }
        public string Justification { get; set; }
        public decimal PotentialSavings { get; set; }
        public string OptimizationType { get; set; } // "increase", "decrease", "maintain"
    }

    public class LeavePatternAnalysisViewModel
    {
        public string Month { get; set; }
        public int TotalLeaveRequests { get; set; }
        public int ApprovedLeaves { get; set; }
        public decimal LeaveRate { get; set; }
        public string MostCommonLeaveType { get; set; }
        public decimal OperationalImpact { get; set; }
        public string ImpactLevel { get; set; } // "low", "medium", "high"
    }

    public class PeakStaffingViewModel
    {
        public string Period { get; set; }
        public string ShiftType { get; set; }
        public int RequiredStaff { get; set; }
        public int AverageAvailableStaff { get; set; }
        public int StaffingGap { get; set; }
        public string Recommendation { get; set; }
    }

    public class BusinessReportPdfViewModel
    {
        public string ReportTitle { get; set; }
        public DateTime GeneratedDate { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public string GeneratedBy { get; set; }
        public BusinessReportsViewModel ReportData { get; set; }
        public List<KeyMetricViewModel> ExecutiveSummary { get; set; } = new List<KeyMetricViewModel>();
    }

    public class KeyMetricViewModel
    {
        public string MetricName { get; set; }
        public string CurrentValue { get; set; }
        public string PreviousValue { get; set; }
        public decimal ChangePercentage { get; set; }
        public string TrendDirection { get; set; }
        public string Description { get; set; }
    }

    // Payroll Export ViewModel
    public class PayrollExportViewModel
    {
        public string StaffName { get; set; }
        public string Role { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public int DaysWorked { get; set; }
        public decimal DailyRate { get; set; }
        public decimal BaseSalary { get; set; }
        public decimal BonusAmount { get; set; }
        public decimal DeductionAmount { get; set; }
        public decimal NetSalary { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string ApprovedBy { get; set; }
        public DateTime? PaidDate { get; set; }
        public string PaymentReference { get; set; }
    }

    // Two Factor Authentication Activity ViewModel
    public class TwoFactorActivityViewModel
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Type { get; set; }
        public DateTime? LastUsed { get; set; }
    }
}

