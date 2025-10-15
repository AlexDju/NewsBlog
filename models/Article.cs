namespace NewsBlog.models
{
    public class Article
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public DateTime PublishDate { get; set; }
        public bool IsPublished { get; set; }
    }
}
