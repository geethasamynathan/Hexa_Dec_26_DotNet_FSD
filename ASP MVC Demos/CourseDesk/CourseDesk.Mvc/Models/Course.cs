namespace CourseDesk.Mvc.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public int Duration { get; set; }

        public decimal Fee { get; set; }

    }
}
