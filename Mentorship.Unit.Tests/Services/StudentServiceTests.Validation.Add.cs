using FluentAssertions;
using Mentorship.Exceptions;
using Mentorship.Models;
using Moq;

namespace Mentorship.Unit.Tests.Services
{
    public partial class StudentServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfStudentIsNullAsync()
        {
            // Arrange
            Student nullStudent = null;

            var expectedValidationException =
                new ValidationException("Student is null.");

            // Act
            Func<Task> addStudentTask = async () =>
                await this.studentService.AddStudentAsync(nullStudent);

            ValidationException actualValidationException = 
                await Assert.ThrowsAsync<ValidationException>(
                    addStudentTask);

            // Assert
            actualValidationException.Message.Should()
                .BeEquivalentTo(expectedValidationException.Message);

            this.studentRepositoryMock.Verify(repository =>
                repository.AddStudentAsync(It.IsAny<Student>()),
                    Times.Never);

            this.studentRepositoryMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public async Task ShouldThrowValidationExceptionOnAddIfFullNameIsInvalidAsync(
            string invalidFullName)
        {
            // given 
            var invalidStudent = new Student
            {
                FullName = invalidFullName
            };

            var expectedValidationException =
                new ValidationException("FullName is required.");

            // when
            Func<Task> addStudentTask = async () =>
                await this.studentService.AddStudentAsync(invalidStudent);

            ValidationException actualValidationException =
                await Assert.ThrowsAsync<ValidationException>(
                    addStudentTask);

            // then
            actualValidationException.Message.Should().BeEquivalentTo(
                expectedValidationException.Message);

            this.studentRepositoryMock.Verify(repository =>
                repository.AddStudentAsync(It.IsAny<Student>()),
                    Times.Never);

            this.studentRepositoryMock.VerifyNoOtherCalls();
        }
    }
}
