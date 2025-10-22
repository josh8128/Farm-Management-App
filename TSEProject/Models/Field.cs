namespace TSEProject.Models
{
    public class Field
    {
        public int FieldId { get; set; }
        public string Location { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public string Description { get; set; }
        public int? CropId { get; set; }
        public Crop? Crop { get; set; }
        public List<WorkerField>? WorkerFields { get; set; }
    }
}
