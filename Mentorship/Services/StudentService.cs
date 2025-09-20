using Mentorship.Exceptions;
using Mentorship.Models;
using Mentorship.Repositories;

namespace Mentorship.Services
{
    public class StudentService
    {
        private readonly IStudentRepository studentRepository;
        private readonly IDateTimeRepository dateTimeRepository;
        private readonly ILogger<StudentService> logger;

        public StudentService(
            IStudentRepository studentRepository,
            IDateTimeRepository dateTimeRepository,
            ILogger<StudentService> logger)
        {
            this.studentRepository = studentRepository;
            this.dateTimeRepository = dateTimeRepository;
            this.logger = logger;
        }

        public async Task<Student> AddStudentAsync(Student student)
        {
            try
            {
                if (student is null)
                    throw new ValidationException("Student is null.");

                if (string.IsNullOrWhiteSpace(student.FullName))
                    throw new ValidationException("FullName is required.");

                student.CreatedDate = dateTimeRepository.GetCurrentDateTimeOffset();

                return await studentRepository.AddStudentAsync(student);
            }
            catch(Exception exception)
            {
                logger.LogError(exception, "Something went wrong!");

                throw;
            }
        }

        public IQueryable<Student> RetrieveAllStudents()
        {
            throw new NotImplementedException();
        }
    }
}
