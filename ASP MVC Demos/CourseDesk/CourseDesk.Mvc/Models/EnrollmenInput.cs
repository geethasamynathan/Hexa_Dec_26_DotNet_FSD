using System.ComponentModel.DataAnnotations;

namespace CourseDesk.Mvc.Models
{
    public class EnrollmenInput
    {
        public int CourseId { get; set; }
        [Required(ErrorMessage ="Participant name is required")]
        [StringLength(100)]
        [Display(Name="Participant Name")]
        public string ParticipantName { get; set; } = string.Empty;

        [Required(ErrorMessage ="Email is required")]
        [EmailAddress(ErrorMessage ="Enter a valid email address")]
        public string Email { get; set; } = string.Empty;
        [Range(1,5,ErrorMessage ="Seats must be between 1 and 5")]
        [Display(Name="Number of Seats")]
        public int Seats { get; set; }
    }
}
