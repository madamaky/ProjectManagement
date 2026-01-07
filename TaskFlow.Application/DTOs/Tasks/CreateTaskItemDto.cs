namespace TaskFlow.Application.DTOs.Tasks
{
    public class CreateTaskItemDto
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int ProjectId { get; set; }
    }
}
