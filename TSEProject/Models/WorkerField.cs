namespace TSEProject.Models
{
    public class WorkerField
    {
        public int WorkerId { get; set; }
        public Worker Worker { get; set; }

        public int FieldId { get; set; }
        public Field Field { get; set; }
    }
}
