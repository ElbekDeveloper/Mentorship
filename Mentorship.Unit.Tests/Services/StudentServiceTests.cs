using System.ComponentModel.DataAnnotations;
using Castle.Core.Logging;
using Mentorship.Models;
using Mentorship.Repositories;
using Mentorship.Services;
using Microsoft.Extensions.Logging;
using Moq;
using Tynamix.ObjectFiller;

namespace Mentorship.Unit.Tests.Services
{
    public partial class StudentServiceTests
    {
        private readonly Mock<IStudentRepository> studentRepositoryMock;
        private readonly Mock<IDateTimeRepository> dateTimeRepositoryMock;
        private readonly Mock<ILogger<StudentService>> loggerMock;
        private readonly StudentService studentService;

        public StudentServiceTests()
        {
            this.studentRepositoryMock = new Mock<IStudentRepository>();
            this.dateTimeRepositoryMock = new Mock<IDateTimeRepository>();
            this.loggerMock = new Mock<ILogger<StudentService>>();

            this.studentService = new StudentService(
                studentRepository: this.studentRepositoryMock.Object,
                dateTimeRepository: this.dateTimeRepositoryMock.Object,
                logger: this.loggerMock.Object);
        }

        private static int GetRandomNumber() =>
            new IntRange(min: 2, max: 9).GetValue();

        private static IQueryable<Student> CreateRandomStudents()
        {
            return CreateStudentFiller(dates: GetRandomDateTimeOffset())
                .Create(count: GetRandomNumber())
                    .AsQueryable();
        }

        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: DateTime.UnixEpoch).GetValue();

        private static Student CreateRandomStudent(DateTimeOffset dates) =>
            CreateStudentFiller(dates).Create();

        private static Filler<Student> CreateStudentFiller(DateTimeOffset dates)
        {
            var filler = new Filler<Student>();

            filler.Setup()
                .OnType<DateTimeOffset>().Use(dates);

            return filler;
        }
    }
}
