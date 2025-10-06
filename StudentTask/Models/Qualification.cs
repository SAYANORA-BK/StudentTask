namespace StudentTask.Models
{
    public class Qualification
    {
        public int QualificationId { get; set; }
        public int StudentId { get; set; }
        public string CourseName { get; set; }
        public string University { get; set; }
        public int YearOfPassing { get; set; }
        public decimal Percentage { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
