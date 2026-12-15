using System.ComponentModel.DataAnnotations;

namespace ProjektServerApp.Data
{
    public class TaskComment
    {
        public int Id { get; set; }
        public int TaskItemId { get; set; }
        public TaskItem? TaskItem { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

        [Required] public string Text { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}