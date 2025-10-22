using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TSEProject.Models
{
    public class FarmTask
    {
        [Key]
        public int TaskId { get; set; }

        [Required]
        public string TaskName { get; set; }

        public string TaskDescription { get; set; }

        public string Status { get; set; } = "In Progress"; 

        // Foreign key to Field
        public int FieldId { get; set; }
        public Field? Field { get; set; }

        // Foreign key to Worker
        public int WorkerId { get; set; }
        public Worker? Worker { get; set; }

      
        public DateTime? DueDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
