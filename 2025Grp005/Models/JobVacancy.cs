using System;
using System.ComponentModel.DataAnnotations;

namespace _2025Grp005.Models
{
    public class JobVacancy
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        [StringLength(2000)]
        public string Description { get; set; }

        [Required]
        [StringLength(100)]
        public string Department { get; set; }

        [Required]
        public string Location { get; set; }

        public DateTime PostedDate { get; set; } = DateTime.Now;

        public DateTime ClosingDate { get; set; }

        public bool IsActive { get; set; } = true;
        public bool RequiresDriverLicense { get; set; }

    }
}
