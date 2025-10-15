using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace NewsBlog.Pages
{
    public class FeedbackModel : PageModel
    {
        [BindProperty]
        public string Name { get; set; } = "";

        [BindProperty]
        public string Email { get; set; } = "";

        [BindProperty]
        public string Message { get; set; } = "";

        public string NameError { get; set; } = "";
        public string EmailError { get; set; } = "";
        public string MessageError { get; set; } = "";

        public bool ShowSuccessMessage { get; set; }

        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (string.IsNullOrEmpty(Name))
                NameError = "¬ведите им€";

            if (string.IsNullOrEmpty(Email))
                EmailError = "¬ведите email";
            else if (!IsValidEmail(Email))
                EmailError = "¬ведите корректный email (пример: user@gmail.com)";

            if (string.IsNullOrEmpty(Message))
                MessageError = "ѕусто";

            if (string.IsNullOrEmpty(NameError) &&
                string.IsNullOrEmpty(EmailError) &&
                string.IsNullOrEmpty(MessageError))
            {
                ShowSuccessMessage = true;
            }
        }

        private bool IsValidEmail(string email)
        {
            return email.Contains("@") &&
                   email.Contains(".") &&
                   email.IndexOf("@") < email.LastIndexOf(".") &&
                   email.Length - email.LastIndexOf(".") > 2;
        }
    }
}