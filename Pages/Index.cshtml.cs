using Microsoft.AspNetCore.Mvc.RazorPages;
using NewsBlog.models;
using System.Collections.Generic;
using System.Linq;

namespace NewsBlog.Pages
{
    public class IndexModel : PageModel
    {
        public List<Article> Articles { get; set; } = new();

        public void OnGet()
        {
            // Временные данные для демонстрации
            Articles = new List<Article>
            {
                new Article { Id = 1, Title = "Первая новость", PublishDate = DateTime.Today, IsPublished = true },
                new Article { Id = 2, Title = "Вторая новость", PublishDate = DateTime.Today.AddDays(-1), IsPublished = true },
                new Article { Id = 3, Title = "Третья новость", PublishDate = DateTime.Today.AddDays(-5), IsPublished = true }
            };
        }
    }
}