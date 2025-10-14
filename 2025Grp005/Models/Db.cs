using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace _2025Grp005.Models
{
    public class Db : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Userrole> Userroles { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetails> OrderDetails { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Delivery> Deliveries { get; set; }
        public DbSet<PickPoint> PickPoints { get; set; }
        public DbSet<Refund> Refunds { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Partrequest> Partrequests { get; set; }
        public DbSet<Servicerating> Serviceratings { get; set; }
        public DbSet<Ratingoverview> Ratingoverviews { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<ProductIngredient> ProductIngredients { get; set; }
        public DbSet<EventBooking> EventBookings { get; set; }
        public DbSet<BookingRefund> BookingRefunds { get; set; }
        public DbSet<GuestList> GuestLists { get; set; }
        public DbSet<EventMenu> EventMenus { get; set; }
        public DbSet<CustomMenuItemIngre> CustomMenuItemIngres { get; set; }
        public DbSet<Waitressprofile> Waitressprofiles { get; set; }
        public DbSet<Language> Languages { get; set; }
        public DbSet<EventWaitress> EventWaitresses { get; set; }
        public DbSet<EventExtra> EventExtras { get; set; }
        public DbSet<Shift> Shifts { get; set; }
        public DbSet<TimeTracking> TimeTrackings { get; set; }
        public DbSet<SystemSetting> SystemSettings { get; set; }
        public DbSet<Task> Tasks { get; set; }
        public DbSet<Leave> Leaves { get; set; }
        public DbSet<PayrollSettings> PayrollSettings { get; set; }
        public DbSet<Payroll> Payrolls { get; set; }
        public DbSet<PayrollItem> PayrollItems { get; set; }
        public DbSet<TwoFactorAuth> TwoFactorAuth { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<NotificationDelivery> NotificationDeliveries { get; set; }
        public DbSet<PerformanceReview> PerformanceReviews { get; set; }
        public DbSet<JobVacancy> JobVacancies { get; set; }
        public DbSet<JobApplication> JobApplications { get; set; }



        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Notification FK relationships
            modelBuilder.Entity<NotificationDelivery>()
                .HasRequired(nd => nd.Notification)
                .WithMany(n => n.Deliveries)
                .HasForeignKey(nd => nd.NotificationId)
                .WillCascadeOnDelete(true);

            // Configure Task foreign keys to prevent cascade delete cycles
            modelBuilder.Entity<Task>()
                .HasRequired(t => t.AssignedToUser)
                .WithMany()
                .HasForeignKey(t => t.AssignedToUserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Task>()
                .HasRequired(t => t.AssignedByUser)
                .WithMany()
                .HasForeignKey(t => t.AssignedByUserId)
                .WillCascadeOnDelete(false);

            // Configure Leave foreign keys to prevent cascade delete cycles
            modelBuilder.Entity<Leave>()
                .HasRequired(l => l.User)
                .WithMany()
                .HasForeignKey(l => l.UserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Leave>()
                .HasOptional(l => l.ApprovedByUser)
                .WithMany()
                .HasForeignKey(l => l.ApprovedByUserId)
                .WillCascadeOnDelete(false);

            // Configure PayrollSettings foreign keys to prevent cascade delete cycles
            modelBuilder.Entity<PayrollSettings>()
                .HasRequired(ps => ps.Staff)
                .WithMany()
                .HasForeignKey(ps => ps.UserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<PayrollSettings>()
                .HasRequired(ps => ps.UpdatedByUser)
                .WithMany()
                .HasForeignKey(ps => ps.UpdatedByUserId)
                .WillCascadeOnDelete(false);

            // Configure Payroll foreign keys to prevent cascade delete cycles
            modelBuilder.Entity<Payroll>()
                .HasRequired(p => p.Staff)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Payroll>()
                .HasRequired(p => p.CreatedByUser)
                .WithMany()
                .HasForeignKey(p => p.CreatedByUserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Payroll>()
                .HasOptional(p => p.ApprovedByUser)
                .WithMany()
                .HasForeignKey(p => p.ApprovedByUserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Payroll>()
                .HasOptional(p => p.ProcessedByUser)
                .WithMany()
                .HasForeignKey(p => p.ProcessedByUserId)
                .WillCascadeOnDelete(false);
            
            // Configure relationship between User and TwoFactorAuth
            modelBuilder.Entity<TwoFactorAuth>()
                .HasRequired(t => t.User)
                .WithMany(u => u.TwoFactorAuths)
                .HasForeignKey(t => t.UserId)
                .WillCascadeOnDelete(false);
            
            base.OnModelCreating(modelBuilder);
        }
    }
}