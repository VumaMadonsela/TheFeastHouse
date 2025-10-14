using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace _2025Grp005.Models
{
    public class Models
    {
    }

    public class Role
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class Userrole
    {
        [Key, Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }
        [Key, Column(Order = 1)]
        public int RoleId { get; set; }
        [ForeignKey("RoleId")]
        public virtual Role Role { get; set; }
    }


    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }
        [Display(Name = "Names")]
        public string Fullname { get; set; }

        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [DataType(DataType.Password)]
        public string Password { get; set; }

        public string Phone { get; set; }

        public string Status { get; set; }

        public string Type { get; set; }

        public bool isBooked { get; set; }

        [Display(Name = "Leave Balance")]
        public decimal LeaveBalance { get; set; } = 0;

        [Display(Name = "Total Days Worked")]
        public int TotalDaysWorked { get; set; } = 0;

        [Display(Name = "Last Balance Update")]
        public DateTime? LastBalanceUpdate { get; set; }
        
        // Two-factor authentication properties
        public bool TwoFactorEnabled { get; set; } = false;
        
        // Navigation property to TwoFactorAuth collection
        public virtual ICollection<TwoFactorAuth> TwoFactorAuths { get; set; }
        
        // Method to get user type display name
        public string GetUserTypeDisplay()
        {
            switch (Type)
            {
                case "W": return "Waiter";
                case "D": return "Driver";
                case "C": return "Chef";
                case "CL": return "Cleaner";
                case "A": return "Admin";
                default: return Type;
            }
        }
    }

    // Two-factor authentication model
    public class TwoFactorAuth
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public int UserId { get; set; }
        
        [Required]
        [StringLength(32)]
        public string SecretKey { get; set; }
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        public DateTime? LastUsedDate { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        // Navigation property to User
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }


    public class Category
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

    }


    public class Product
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public int Price { get; set; }
        public string Description { get; set; }
        public int Quantity { get; set; }
        public string Image { get; set; }

        public IEnumerable<SelectListItem> Categories { get; set; }
        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }
    }



    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public int DeliveryFee { get; set; }
        [Display(Name = "Date")]

        public DateTime CreatedAt { get; set; }
        public string Destination { get; set; }
        public string Status { get; set; }
        [Display(Name = "Order code")]

        public string OrderCode { get; set; }

        [Display(Name = "Total price")]
        public int Statusnum { get; set; }
        public int TotalPrice { get; set; }

        public int Ordertypenum { get; set; }

        public string Ordertype { get; set; }
        public int Due { get; set; }

        public Nullable<DateTime> Expierdate { get; set; }

        public int tems { get; set; }

        public int couter { get; set; }

        public int DeliveryId { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }


    public class OrderDetails
    {
        [Key]
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Product2Id { get; set; }
        public int Quantity { get; set; }
        public string Color { get; set; }
        public int Producttypenum { get; set; }
        [ForeignKey("OrderId")]
        public virtual Order Orders { get; set; }
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

    }


    public class Booking
    {
        [Key]
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Qr { get; set; }
        public string Email { get; set; }
        public int PhoneNumber { get; set; }
        public string Address { get; set; }
        public string SUrbace { get; set; }
        public int ZipCode { get; set; }
        public string Servicetype { get; set; }
        public DateTime InspectionDate { get; set; }
        public DateTime ServicingDate { get; set; }
        public string Satatus { get; set; }
        public string Constractor { get; set; }
        public string InspectinStatus { get; set; }
        public string ServiceStatus { get; set; }
        public int Total { get; set; }

        public int StatusNum { get; set; }
    }

    public class Vehicle
    {
        [Key]
        public int Id { get; set; }
        [Display(Name = "Registration")]
        public string NumberPlate { get; set; }
        [Display(Name = "Driver email")]
        public string DriverEmail { get; set; }
        public string Status { get; set; }
    }

    public class Delivery
    {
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

        public string DriverConfirm { get; set; }

        [ForeignKey("DriverId")]
        public virtual User Driver { get; set; }

        [ForeignKey("VehicleId")]
        public virtual Vehicle Vehicle { get; set; }
    }


    public class PickPoint
    {
        [Key]
        public int Id { get; set; }
        public string PointAddress { get; set; }
        public string DriverEmail { get; set; }
        public string PickUpPhone { get; set; }
        public int PickVehId { get; set; }
        public string NumberPlate { get; set; }
    }

    public class Refund
    {
        [Key]
        public int Id { get; set; }
        public string Reason { get; set; }
        public string Destination { get; set; }
        public int statusnum { get; set; }
        public string PickupAddress { get; set; }
        public int OrderNum { get; set; }
        public string CustomerEmail { get; set; }
        public string Status { get; set; }
        public DateTime Date { get; set; }

    }


    public class Address
    {
        [Key]

        public int Id { get; set; }
        public string City { get; set; }
        public string Province { get; set; }
        public int Zip { get; set; }
        public string Addres { get; set; }
        public string Username { get; set; }
    }

    public class Partrequest
    {
        [Key]
        public int Id { get; set; }
        [Display(Name = "User email")]
        public string Useremail { get; set; }

        [Display(Name = "Part name")]
        public string Partnumber { get; set; }
        [Display(Name = "Part image")]

        public string Partimage { get; set; }
        [Display(Name = "Vehicle name")]

        public string Partcarmodel { get; set; }
        [AllowHtml]
        [Display(Name = "Request Feedback message")]
        public string Feedback { get; set; }
        public DateTime Date { get; set; }
        public int Price { get; set; }
        public string Status { get; set; }
        public int Statusnum { get; set; }

        public int Orderid { get; set; }

        public string Condition { get; set; }
    }






    public class Servicerating
    {
        [Key]
        public int Id { get; set; }
        [DisplayName("Service name")]
        public string Servicename { get; set; }

        public string Comment { get; set; }

        public int Rating { get; set; }

        public DateTime Date { get; set; }
        [DisplayName("User email")]
        public string Usereamil { get; set; }
    }


    public class Ratingoverview
    {
        [Key]
        public int Id { get; set; }

        public string Servicename { get; set; }

        public double Ratingscore { get; set; }
    }

    [DataContract]
    public class RatingOverView
    {
        public RatingOverView(string label, double y)
        {
            this.Label = label;
            this.Y = y;
        }

        //Explicitly setting the name to be used while serializing to JSON.
        [DataMember(Name = "label")]
        public string Label = "";

        //Explicitly setting the name to be used while serializing to JSON.
        [DataMember(Name = "y")]
        public Nullable<double> Y = null;
    }




    public class GetQuery
    {

        public string Main()
        {
            int length = 20;

            // creating a StringBuilder object()
            StringBuilder str_build = new StringBuilder();
            Random random = new Random();

            char letter;

            for (int i = 0; i < length; i++)
            {
                double flt = random.NextDouble();
                int shift = Convert.ToInt32(Math.Floor(25 * flt));
                letter = Convert.ToChar(shift + 65);
                str_build.Append(letter);
            }
            return str_build.ToString();
        }
    }



    public class Ingredient
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }

        public int Quantity { get; set; }

        public string Barcode { get; set; }

        public string Description { get; set; }

        public string BarcodeImage { get; set; }

        public int Price { get; set; }

        public int? SupplierId { get; set; }


        public IEnumerable<SelectListItem> Suppliers { get; set; }

        [ForeignKey("SupplierId")]
        public virtual Supplier Supplier { get; set; }

    }


    public class Supplier
    {
        [Key]
        public int Id { get; set; }
        public string Email { get; set; }

        public string Name { get; set; }

        public string Address { get; set; }

        public string PhoneNumber { get; set; }

        public bool IsActive { get; set; }
    }



    public class ProductIngredient
    {
        [Key]
        public int Id { get; set; }

        public int IngredientId { get; set; }

        public int ProductId { get; set; }

        public bool isActive { get; set; }

        public bool isOptional { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

        [ForeignKey("IngredientId")]
        public virtual Ingredient Ingredient { get; set; }

    }



    public class Shift
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [Display(Name = "Staff Member")]
        public int StaffId { get; set; }
        
        [Required]
        [Display(Name = "Shift Date")]
        [DataType(DataType.Date)]
        public DateTime ShiftDate { get; set; }
        
        [Required]
        [Display(Name = "Start Time")]
        [DataType(DataType.Time)]
        public TimeSpan StartTime { get; set; }
        
        [Required]
        [Display(Name = "End Time")]
        [DataType(DataType.Time)]
        public TimeSpan EndTime { get; set; }
        
        [Required]
        [Display(Name = "Shift Type")]
        public string ShiftType { get; set; } // Morning, Afternoon, Evening, Night
        
        [Display(Name = "Notes")]
        public string Notes { get; set; }
        
        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; }
        
        [Display(Name = "Created By")]
        public string CreatedBy { get; set; }
        
        // Navigation properties
        [ForeignKey("StaffId")]
        public virtual User Staff { get; set; }
    }

    public class TimeTracking
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [Display(Name = "Staff Member")]
        public int UserId { get; set; }
        
        [Required]
        [Display(Name = "Clock In Time")]
        public DateTime ClockInTime { get; set; }
        
        [Display(Name = "Clock Out Time")]
        public DateTime? ClockOutTime { get; set; }
        
        [Display(Name = "Total Hours")]
        public decimal? TotalHours { get; set; }
        
        [Display(Name = "Date")]
        [DataType(DataType.Date)]
        public DateTime WorkDate { get; set; }
        
        [Display(Name = "Notes")]
        public string Notes { get; set; }
        
        [Display(Name = "Status")]
        public string Status { get; set; } // "Clocked In", "Clocked Out"
        
        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }

    public class SystemSetting
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [Display(Name = "Setting Key")]
        public string SettingKey { get; set; }
        
        [Required]
        [Display(Name = "Setting Value")]
        public string SettingValue { get; set; }
        
        [Display(Name = "Description")]
        public string Description { get; set; }
        
        [Display(Name = "Last Updated")]
        public DateTime LastUpdated { get; set; }
        
        [Display(Name = "Updated By")]
        public string UpdatedBy { get; set; }
    }

    public class Task
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [Display(Name = "Task Title")]
        [StringLength(200)]
        public string Title { get; set; }
        
        [Required]
        [Display(Name = "Description")]
        public string Description { get; set; }
        
        [Required]
        [Display(Name = "Assigned To")]
        public int AssignedToUserId { get; set; }
        
        [Required]
        [Display(Name = "Assigned By")]
        public int AssignedByUserId { get; set; }
        
        [Required]
        [Display(Name = "Task Date")]
        [DataType(DataType.Date)]
        public DateTime TaskDate { get; set; }
        
        [Display(Name = "Due Time")]
        [DataType(DataType.Time)]
        public TimeSpan? DueTime { get; set; }
        
        [Required]
        [Display(Name = "Priority")]
        public string Priority { get; set; } // "Low", "Medium", "High", "Urgent"
        
        [Required]
        [Display(Name = "Status")]
        public string Status { get; set; } // "Assigned", "In Progress", "Completed", "Cancelled"
        
        [Display(Name = "Notes")]
        public string Notes { get; set; }
        
        [Display(Name = "Completion Notes")]
        public string CompletionNotes { get; set; }
        
        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; }
        
        [Display(Name = "Completed Date")]
        public DateTime? CompletedDate { get; set; }

        // Navigation properties
        [ForeignKey("AssignedToUserId")]
        public virtual User AssignedToUser { get; set; }
        
        [ForeignKey("AssignedByUserId")]
        public virtual User AssignedByUser { get; set; }
    }

    public class Leave
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [Display(Name = "Staff Member")]
        public int UserId { get; set; }
        
        [Required]
        [Display(Name = "Leave Type")]
        [StringLength(50)]
        public string LeaveType { get; set; }
        
        [Required]
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }
        
        [Required]
        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }
        
        [Required]
        [Display(Name = "Reason")]
        [StringLength(500)]
        public string Reason { get; set; }
        
        [Display(Name = "Additional Notes")]
        [StringLength(1000)]
        public string Notes { get; set; }
        
        [Required]
        [Display(Name = "Status")]
        [StringLength(20)]
        public string Status { get; set; } // Pending, Approved, Rejected
        
        [Display(Name = "Approved/Rejected By")]
        public int? ApprovedByUserId { get; set; }
        
        [Display(Name = "Approval Date")]
        public DateTime? ApprovalDate { get; set; }
        
        [Display(Name = "Admin Comments")]
        [StringLength(500)]
        public string AdminComments { get; set; }
        
        [Required]
        [Display(Name = "Request Date")]
        public DateTime RequestDate { get; set; }
        
        [Display(Name = "Total Days")]
        public int TotalDays { get; set; }
        
        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
        
        [ForeignKey("ApprovedByUserId")]
        public virtual User ApprovedByUser { get; set; }
    }

    public class PerformanceReview
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Staff Member")]
        public int UserId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime PeriodStart { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime PeriodEnd { get; set; }

        [StringLength(20)]
        public string Status { get; set; } // Not Started, In Progress, Review Complete

        // Admin inputs
        public int? AdminRatingOverall { get; set; } // 1-5 scale

        [StringLength(2000)]
        public string AdminFeedback { get; set; }

        // Staff self-assessment
        public int? StaffSelfRatingOverall { get; set; }

        [StringLength(2000)]
        public string StaffSelfFeedback { get; set; }

        public DateTime? StaffSubmittedDate { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }

        [ForeignKey("UserId")]
        public virtual User Staff { get; set; }
    }

    public class EventBooking
    {
        [Key]
        public int Id { get; set; }
        
        public string Email { get; set; }
        [DisplayName("Number of Guest")]
        public int NumberofGuests { get; set; }

        public DateTime Date { get; set; }
        [DisplayName("Event Date")]

        public DateTime Eventdatetime { get; set; }

        public DateTime Eventtime { get; set; }

        public DateTime End { get; set; }
        [DisplayName("Theme Color")]

        public String ThemeColor { get; set; }

        public string Status { get; set; }

        public bool IsFullDay { get; set; }

        public String Description { get; set; }

        public int Statusnum { get; set; }
        [DisplayName("Tracking Status")]

        public string Trackingstatus { get; set; }
        [DisplayName("Menu Cost")]

        public int MenuCost { get; set; }
        [DisplayName("Event Cost")]

        public int EventCost { get; set; }

        [DisplayName("Booking Fee")]

        public int BookingFee { get; set; }
        [DisplayName("Event Theme")]

        public string Eventtheme { get; set; }

        public string Music { get; set; }
        [DisplayName("Special Request")]

        public string SpecialRequets { get; set; }
        [DisplayName("Approval Signature")]

        public string ApprovalSignature { get; set; }

        [DisplayName("Cancelation Reason")]

        public string CancelationReason { get; set; }

        [DisplayName("Reason For Declining")]

        public string DeclineReason { get; set; }

        public string Language { get; set; }

        [DisplayName("Amount To Refunded")]

        public int AmounttobeRefunded { get; set; }

        [DisplayName("Is Eligible for Refund")]

        public bool IsEligibleforRefung { get; set; }

        public bool isPaymentReceived { get; set; }

        [DisplayName("Extras Fee")]

        public int ExtrasFee { get; set; }

        public IEnumerable<SelectListItem> Languages { get; set; }


    }


    public class BookingRefund
    {
        [Key]
        public int Id { get; set; }
        [DisplayName("Bank")]

        public string RefundBank { get; set; }
        [DisplayName("Bank Account Number")]

        public string RefundAccountNumber { get; set; }
        [DisplayName("Branch Code")]

        public string RefundBranchcode { get; set; }
        [DisplayName("Amount To Refunded")]

        public int RefundAmound { get; set; }

        [DisplayName("Is Refunded")]

        public bool IsRefunded { get; set; }
        [DisplayName("Is Processed")]

        public bool IsProcessed { get; set; }

        [DisplayName("Cancelation Reason")]

        public string CancelationReason { get; set; }
        public int EventId { get; set; }

        [ForeignKey("EventId")]
        public virtual EventBooking EventBooking { get; set; }
    }

    public class GuestList
    {
        [Key]
        public int Id { get; set; }

        public string Email { get; set; }
        public string  Name { get; set; }
        [DisplayName("WhatsApp number")]
        public string WhatsAppnumber { get; set; }

        public string ThicketCode { get; set; }

        public bool IsCheckedIn { get; set; }

        public int EventId { get; set; }
        [ForeignKey("EventId")]
        public virtual EventBooking EventBooking { get; set; }
    }


    public class EventMenu
    {
        [Key]
        public int Id { get; set; }

        public int ProductId { get; set; }

        public int EventId { get; set; }

        public int Qty { get; set; }

        public int Price { get; set; }

        public string Moreinfo { get; set; }
        [DisplayName("Apply to All?")]
        public bool doesItApplyToAll { get; set; }

        [DisplayName("Apply to (x) Items")]
        public int ApplyToQty { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }
        [ForeignKey("EventId")]
        public virtual EventBooking Event { get; set; }

    }


    public class CustomMenuItemIngre
    {
        [Key]
        public int Id { get; set; }

        public int IngredientId { get; set; }
        public int EventMenuId { get; set; }
        public bool IsRemoved { get; set; }

        [ForeignKey("EventMenuId")]
        public virtual EventMenu EventMenu { get; set; }
        [ForeignKey("IngredientId")]
        public virtual Ingredient Ingredient { get; set; }

    }




    public class EventIngr
    {
        
        public int productingrid { get; set; }
        public int quantity { get; set; }

        [ForeignKey("productingrid")]
        public virtual ProductIngredient ProductIngredient { get; set; }
    }



    public static  class Global
    {
        static Db db = new Db();

        public static string GetcanameById(int cid)
        {

           var C =  db.Categories.Find(cid);

            return C.Name;
        }
        public static string GetingrideintnamebyprigrId(int pringid)
        {
            ProductIngredient pr = db.ProductIngredients.Find(pringid);

            return pr.Ingredient.Name;
        }
        public static int GetingrideintquantitybyprigrId(int pringid)
        {
            ProductIngredient pr = db.ProductIngredients.Find(pringid);

            return pr.Ingredient.Quantity;
        }
    }


    public class Waitressprofile
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]

        public string Surname { get; set; }

        [Required]
        [Display(Name = "Email Address")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        public int Ratting { get; set; }
        [DisplayName("Number of Orders")]
        public int Numberoforders { get; set; }

        [DisplayName("Image")]

        public string Img { get; set; }
        [Required]

        public string Language { get; set; }

    }


    public class Language
    {
        [Key]
        public int Id { get; set; }

        [Display(Name ="Language")]
        public string Languagename { get; set; }
    }



    public class EventWaitress
    {
        [Key]
        public int Id { get; set; }

        public int WaitressId { get; set; }

        public int EventId { get; set; }

        [ForeignKey("WaitressId")]
        public virtual Waitressprofile Waitressprofile { get; set; }

        [ForeignKey("EventId")]
        public virtual EventBooking EventBooking { get; set; }
    }


    public class EventExtra
    {
        [Key]
        public int Id { get; set; }

        public int EventId { get; set; }
        [DisplayName("Custom Sitting Layout")]
        public bool WantsCustomSitting { get; set; }


        #region Music

        [DisplayName("Custom Music (Play list link will be required)")]

        public bool WantsMusic { get; set; }

        [DisplayName("Play list or Music Genre, Or Artist")]

        public string PlaylistorGenreorArtist { get; set; }

        [DisplayName("Book Event Trasport to Pick Up Your Guests (Specific Location)")]

        #endregion


        #region Transport
        public bool WantsTransport { get; set; }

        [DisplayName("PickUp loaction or Address")]

        public string PickUploactionorAddress { get; set; }

        public int Numberofguesttopickup { get; set; }

        [DisplayName("Transport Packages (Select 1) (We will Give you the pickup date and time based on locationand event time)")]
        public IEnumerable<SelectListItem> Trasportpackages { get; set; }

        public DateTime? Transportpickuptime { get; set; }

        [DisplayName("Would You Like The Pickup Vehicle To Be Decorated (Event Theme)")]
        public bool Eventthemevehicledecoration { get; set; }

        public int TransportPackegeId { get; set; }
        [DisplayName("Transport Fee")]

        public int Transportfee { get; set; }

        #endregion


        #region Theme and costume

        [DisplayName("Custome Waitress Custume (You might Need to Provide Custume Color (Or Event Theme))")]

        public bool WantsCustomWaitressCustumeColor { get; set; }

        #endregion


        #region Extraorders

        [DisplayName("Allow You Guests (To Order Something Not On You Menu) (Budget is Required For Extra Items)")]

        public bool EnableExtraOrders { get; set; }

        [DisplayName("Maximum Budget for Extra Orders To Be Used By Your Guests")]

        public int ExtraOrdersMaxBudget { get; set; }

        #endregion

        [ForeignKey("EventId")]
        public virtual EventBooking EventBooking { get; set; }
    }

    // Payroll System Models
    public class PayrollSettings
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Staff Member")]
        public int UserId { get; set; }

        [Required]
        [Display(Name = "Daily Rate")]
        public decimal DailyRate { get; set; }

        [Display(Name = "Bonus Amount")]
        public decimal BonusAmount { get; set; } = 0;

        [Display(Name = "Deduction Amount")]
        public decimal DeductionAmount { get; set; } = 0;

        [Display(Name = "Bonus Description")]
        [StringLength(500)]
        public string BonusDescription { get; set; }

        [Display(Name = "Deduction Description")]
        [StringLength(500)]
        public string DeductionDescription { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Last Updated")]
        public DateTime LastUpdated { get; set; } = DateTime.Now;

        [Display(Name = "Updated By")]
        public int UpdatedByUserId { get; set; }

        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User Staff { get; set; }

        [ForeignKey("UpdatedByUserId")]
        public virtual User UpdatedByUser { get; set; }
    }

    public class Payroll
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Staff Member")]
        public int UserId { get; set; }

        [Required]
        [Display(Name = "Payroll Period Start")]
        [DataType(DataType.Date)]
        public DateTime PeriodStart { get; set; }

        [Required]
        [Display(Name = "Payroll Period End")]
        [DataType(DataType.Date)]
        public DateTime PeriodEnd { get; set; }

        [Required]
        [Display(Name = "Days Worked")]
        public int DaysWorked { get; set; }

        [Required]
        [Display(Name = "Daily Rate")]
        public decimal DailyRate { get; set; }

        [Required]
        [Display(Name = "Base Salary")]
        public decimal BaseSalary { get; set; }

        [Display(Name = "Bonus Amount")]
        public decimal BonusAmount { get; set; } = 0;

        [Display(Name = "Deduction Amount")]
        public decimal DeductionAmount { get; set; } = 0;
        
        [Display(Name = "PAYE Tax")]
        public decimal PAYE { get; set; } = 0;
        
        [Display(Name = "UIF Contribution")]
        public decimal UIF { get; set; } = 0;

        [Required]
        [Display(Name = "Net Salary")]
        public decimal NetSalary { get; set; }

        [Display(Name = "Bonus Description")]
        [StringLength(500)]
        public string BonusDescription { get; set; }

        [Display(Name = "Deduction Description")]
        [StringLength(500)]
        public string DeductionDescription { get; set; }

        [Display(Name = "Status")]
        [StringLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, Approved, Paid

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Display(Name = "Created By")]
        public int CreatedByUserId { get; set; }

        [Display(Name = "Approved Date")]
        public DateTime? ApprovedDate { get; set; }

        [Display(Name = "Approved By")]
        public int? ApprovedByUserId { get; set; }

        [Display(Name = "Paid Date")]
        public DateTime? PaidDate { get; set; }

        [Display(Name = "Payment Reference")]
        [StringLength(100)]
        public string PaymentReference { get; set; }

        [Display(Name = "Notes")]
        [StringLength(1000)]
        public string Notes { get; set; }

        [Display(Name = "Processed Date")]
        public DateTime? ProcessedDate { get; set; }

        [Display(Name = "Processed By")]
        public int? ProcessedByUserId { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; } = true;

        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User Staff { get; set; }

        [ForeignKey("CreatedByUserId")]
        public virtual User CreatedByUser { get; set; }

        [ForeignKey("ApprovedByUserId")]
        public virtual User ApprovedByUser { get; set; }

        [ForeignKey("ProcessedByUserId")]
        public virtual User ProcessedByUser { get; set; }

        // Collection navigation property
        public virtual ICollection<PayrollItem> PayrollItems { get; set; }
    }

    public class PayrollItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Payroll")]
        public int PayrollId { get; set; }

        [Required]
        [Display(Name = "Item Type")]
        [StringLength(50)]
        public string ItemType { get; set; } // Salary, Bonus, Deduction

        [Required]
        [Display(Name = "Description")]
        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        [Display(Name = "Amount")]
        public decimal Amount { get; set; }

        [Display(Name = "Work Date")]
        [DataType(DataType.Date)]
        public DateTime? WorkDate { get; set; }

        [Display(Name = "Hours")]
        public decimal? Hours { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; } = true;

        // Navigation property
        [ForeignKey("PayrollId")]
        public virtual Payroll Payroll { get; set; }
    }

    // Notification system models (Use Case 10: Manage Communication)
    public class Notification
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        public string Body { get; set; }

        // Message property for compatibility with updated views
        public string Message 
        { 
            get { return Body; } 
            set { Body = value; } 
        }

        // All | Role | Emails
        [Required]
        [StringLength(20)]
        public string RecipientType { get; set; }

        // When RecipientType == Role
        public int? RoleId { get; set; }

        // Role name (e.g. "Waiter", "Driver") when RecipientType == Role
        public string RecipientRole { get; set; }

        // Comma or newline separated list of emails when RecipientType == Emails
        public string RecipientEmails { get; set; }

        // Comma-separated user Ids when RecipientType == Users (select individuals by name; emails not shown)
        public string RecipientUserIds { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Required]
        public int CreatedByUserId { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Draft"; // Draft | Sent | PartiallySent | Failed

        public int TotalRecipients { get; set; }
        public int TotalSent { get; set; }
        public int TotalFailed { get; set; }

        [NotMapped]
        public bool SaveAsDraft { get; set; } = true;

        [ForeignKey("CreatedByUserId")]
        public virtual User CreatedByUser { get; set; }

        public virtual ICollection<NotificationDelivery> Deliveries { get; set; }
    }

    public class NotificationDelivery
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int NotificationId { get; set; }

        [Required]
        [StringLength(255)]
        public string RecipientEmail { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // Pending | Sent | Failed

        public int AttemptCount { get; set; } = 0;
        public DateTime? LastAttemptAt { get; set; }
        public string ErrorMessage { get; set; }

        [ForeignKey("NotificationId")]
        public virtual Notification Notification { get; set; }
    }

}