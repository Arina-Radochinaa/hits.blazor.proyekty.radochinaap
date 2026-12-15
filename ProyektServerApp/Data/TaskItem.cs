using System.ComponentModel.DataAnnotations;

namespace ProjektServerApp.Data
{
    public class TaskItem
    {
        public int Id { get; set; }
        [Required] public string Title { get; set; } = "";
        public string? Description { get; set; }
        public WorkStatus Status { get; set; } = WorkStatus.Новая;
        public TaskPriority Priority { get; set; } = TaskPriority.Средний;
        public DateTime? DueDate { get; set; }
        public int Progress { get; set; }

        public int? ProjectId { get; set; }
        public Project? Project { get; set; }

        public int? AssigneeId { get; set; }
        public Participant? Assignee { get; set; }

        public event Action<TaskItem>? StatusChanged;

        public void SetStatus(WorkStatus newStatus)
        {
            Status = newStatus;
            StatusChanged?.Invoke(this);
        }
    }

    public enum WorkStatus { Новая, ВРаботе, НаПроверке, Завершена }
    public enum TaskPriority { Низкий, Средний, Высокий, Критический }
}