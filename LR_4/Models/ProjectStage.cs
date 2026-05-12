namespace LR_4.Models
{
    public class ProjectStage
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime DateStart { get; set; }
        public DateTime DateEnd { get; set; }
        public DateTime? ActualEndDate { get; set; }
        public StageStatus Status { get; set; } = StageStatus.NotStarted;

        public int ProjectId { get; set; }
        public Project? Project { get; set; }

        public int? AssignedUserId { get; set; }
        public User? AssignedUser { get; set; }

        public enum StageStatus
        {
            NotStarted,
            InProgress,
            Completed,
            Overdue
        }
    }
}