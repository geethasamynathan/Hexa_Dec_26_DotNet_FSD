using Microsoft.AspNetCore.Mvc.RazorPages;
namespace CourseDesk.Mvc.Pages
{
    public class HelpModel:PageModel
    {
        public string SupportEmail { get; set; } = string.Empty;

        public string WorkingHours { get; set; } = string.Empty;
        public void OnGet()
        {
            SupportEmail = "training@info.com";
            WorkingHours = "Monday  - Friday 9AM to 6PM";
        }

    }
}
