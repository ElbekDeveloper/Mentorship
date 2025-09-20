using Mentorship.Models;

namespace Mentorship.Repositories
{
    public interface IStudentRepository
    {
        Task<Student> AddStudentAsync(Student student);
        Task<Student> UpdateStudentAsync(Student student);
        IQueryable<Student> SelectAllStudents();
    }
}
