namespace Mentorship.Models
{
    public class Student
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string  Email { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
    }
}
