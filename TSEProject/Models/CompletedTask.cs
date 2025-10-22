using System;
using System.ComponentModel.DataAnnotations;

namespace TSEProject.Models
{
    public class CompletedTask
    {
        [Key]
        public int Id { get; set; }

        public string TaskName { get; set; }
        public string TaskDescription { get; set; }
        public string CompletedBy { get; set; }

        public int FieldId { get; set; }
        public string FieldLocation { get; set; }

        public DateTime? DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime CompletedAt { get; set; } = DateTime.Now;
    }
}
