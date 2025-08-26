using System;
using Xunit;
using Domain.Entities;
using Domain.Exceptions;

namespace Domain.UnitTests
{
    public class InferenceTests
    {
        private readonly Guid _testUserId = Guid.NewGuid();

        [Fact]
        public void Create_WithValidData_ShouldCreateInference()
        {
            // Arrange
            var field = "test_field";
            var value = "test_value";

            // Act
            var inference = new Inference(field, value, _testUserId);

            // Assert
            Assert.Equal(field, inference.Field);
            Assert.Equal(value, inference.Value);
            Assert.Equal(_testUserId, inference.UserId);
            Assert.NotEqual(Guid.Empty, inference.Id);
            Assert.NotEqual(default, inference.CreatedAt);
            Assert.Null(inference.UpdatedAt);
        }

        [Fact]
        public void Create_WithEmptyField_ShouldThrowException()
        {
            // Arrange
            var field = "";
            var value = "test_value";

            // Act & Assert
            Assert.Throws<DomainException>(() => new Inference(field, value, _testUserId));
        }

        [Fact]
        public void Create_WithEmptyValue_ShouldThrowException()
        {
            // Arrange
            var field = "test_field";
            var value = "";

            // Act & Assert
            Assert.Throws<DomainException>(() => new Inference(field, value, _testUserId));
        }

        [Fact]
        public void Create_WithEmptyUserId_ShouldThrowException()
        {
            // Arrange
            var field = "test_field";
            var value = "test_value";
            var emptyUserId = Guid.Empty;

            // Act & Assert
            Assert.Throws<DomainException>(() => new Inference(field, value, emptyUserId));
        }

        [Fact]
        public void UpdateDetails_WithValidData_ShouldUpdateInference()
        {
            // Arrange
            var inference = new Inference("original_field", "original_value", _testUserId);
            var newField = "updated_field";
            var newValue = "updated_value";

            // Act
            inference.UpdateDetails(newField, newValue);

            // Assert
            Assert.Equal(newField, inference.Field);
            Assert.Equal(newValue, inference.Value);
            Assert.NotEqual(default, inference.UpdatedAt);
        }

        [Fact]
        public void UpdateDetails_WithEmptyField_ShouldThrowException()
        {
            // Arrange
            var inference = new Inference("original_field", "original_value", _testUserId);
            var newField = "";
            var newValue = "updated_value";

            // Act & Assert
            Assert.Throws<DomainException>(() => inference.UpdateDetails(newField, newValue));
        }

        [Fact]
        public void UpdateDetails_WithEmptyValue_ShouldThrowException()
        {
            // Arrange
            var inference = new Inference("original_field", "original_value", _testUserId);
            var newField = "updated_field";
            var newValue = "";

            // Act & Assert
            Assert.Throws<DomainException>(() => inference.UpdateDetails(newField, newValue));
        }
    }
}
