using System;
using System.ComponentModel.DataAnnotations;

namespace _2025Grp005.Models
{
    public class JobApplication
    {
        public int Id { get; set; }

        [Required]
        public int JobVacancyId { get; set; }
        public virtual JobVacancy JobVacancy { get; set; }

        [Required]
        [StringLength(200)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Phone { get; set; }

        public string ResumeFile { get; set; }   // store filename

        public DateTime AppliedDate { get; set; } = DateTime.Now;

        public string Status { get; set; } = "Pending"; // Pending, Shortlisted, Rejected
        public int QuizScore { get; set; }
        public string VideoFile { get; set; }
        public DateTime? InterviewDate { get; set; }
        public string InterviewLink { get; set; } // optional (Zoom/Teams/Google Meet)

        public string Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string LicenseFile { get; set; }


    }
}

