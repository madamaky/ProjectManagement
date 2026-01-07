namespace TaskFlow.Application.DTOs.Projects
{
    public class CreateProjectDto
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int OwnerId { get; set; }
    }
}
