using FluentAssertions;
using Force.DeepCloner;
using Mentorship.Models;
using Moq;

namespace Mentorship.Unit.Tests.Services
{
    public partial class StudentServiceTests
    {
        [Fact]
        public async Task ShouldAddStudentAsync()
        {
            // Arrange
            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Student randomStudent = CreateRandomStudent(randomDateTimeOffset);
            Student inputStudent = randomStudent;
            Student storageStudent = inputStudent;
            Student expectedStudent = storageStudent.DeepClone();

            this.studentRepositoryMock.Setup(repository =>
                repository.AddStudentAsync(inputStudent))
                    .ReturnsAsync(storageStudent);

            this.dateTimeRepositoryMock.Setup(repository =>
                repository.GetCurrentDateTimeOffset())
                    .Returns(randomDateTimeOffset);

            // Act
            Student actualStudent = 
                await this.studentService.AddStudentAsync(inputStudent);

            // Assert
            actualStudent.Should().BeEquivalentTo(expectedStudent);

            this.studentRepositoryMock.Verify(repository =>
                repository.AddStudentAsync(inputStudent),
                    Times.Once);

            this.dateTimeRepositoryMock.Verify(repository =>
                repository.GetCurrentDateTimeOffset(),
                    Times.Once);

            this.studentRepositoryMock.VerifyNoOtherCalls();
            this.dateTimeRepositoryMock.VerifyNoOtherCalls();
        }
    }
}
