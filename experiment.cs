namespace LabTrack.Models
{
    public class Experiment
    {
        public string Scientist {  get; set; }
        public int id {  get; set; }
        public string Name {  get; set; }
        public bool IsHighRisk {  get; set; }
        public DateTime DateCreated {  get; set; } = DateTime.Now;
    }

}