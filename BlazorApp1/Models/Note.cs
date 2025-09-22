namespace BlazorApp1.Models
{
    public enum Priority
    {
        Low,
        Medium,
        High
    }

    public class Note
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Priority Priority { get; set; }
    }
}
