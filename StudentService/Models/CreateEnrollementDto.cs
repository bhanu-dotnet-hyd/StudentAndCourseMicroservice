namespace StudentService.Models
{
    public class CreateEnrollementDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int CourseId { get; set; }
    }
}
