using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace NewsBlog.Pages
{
    public class NewsModel : PageModel
    {
        public int Articleid { get; set; }

        public void OnGet(int id)
        {
            Articleid = id;
        }
    }
}
