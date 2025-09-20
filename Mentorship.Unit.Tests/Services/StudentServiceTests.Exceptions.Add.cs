using FluentAssertions;
using Mentorship.Models;
using Microsoft.Extensions.Logging;
using Moq;

namespace Mentorship.Unit.Tests.Services
{
    public partial class StudentServiceTests
    {
        [Fact]
        public async Task ShouldThrowExceptionOnAddIfExceptionErrorOccursAndLogItAsync()
        {
            // given
            Student someStudent = CreateRandomStudent(GetRandomDateTimeOffset());
            var serviceException = new Exception("Error occurs!");
            string expectedInputMessage = "Something went wrong!";

            this.dateTimeRepositoryMock.Setup(repository =>
                repository.GetCurrentDateTimeOffset())
                    .Throws(serviceException);

            // when
            Func<Task> addStudentTask = async () =>
                await this.studentService.AddStudentAsync(someStudent);

            Exception actualException =
                await Assert.ThrowsAsync<Exception>(addStudentTask);

            // then
            actualException.Message.Should().BeEquivalentTo(serviceException.Message);

            this.dateTimeRepositoryMock.Verify(repository =>
                repository.GetCurrentDateTimeOffset(),
                    Times.Once);

            this.loggerMock.Verify(loggerMock =>
                loggerMock.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains(expectedInputMessage)),
                    serviceException,
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                        Times.Once);

            this.studentRepositoryMock.Verify(repository =>
                repository.AddStudentAsync(It.IsAny<Student>()),
                    Times.Never);

            this.dateTimeRepositoryMock.VerifyNoOtherCalls();
            this.studentRepositoryMock.VerifyNoOtherCalls();
            this.loggerMock.VerifyNoOtherCalls();
        }
    }
}
