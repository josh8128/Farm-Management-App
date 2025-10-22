namespace TSEProject.Models
{
    public class Crop
    {
        public int CropId { get; set; }
        public string CropName { get; set; }
        public int WaterFrequency { get; set; }
        public bool IsReplantable { get; set; }
        public int GrowthDuration { get; set; }
        public int HarvestDuration { get; set; }
        public string Description { get; set; }
    }
}
