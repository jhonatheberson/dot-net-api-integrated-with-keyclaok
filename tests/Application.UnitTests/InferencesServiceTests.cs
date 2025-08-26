using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Services;
using Domain.Entities;
using Domain.Interfaces;
using Moq;
using Xunit;

namespace Application.UnitTests
{
    public class InferencesServiceTests
    {
        private readonly Mock<IInferenceRepository> _mockRepository;
        private readonly InferencesService _service;
        private readonly Guid _testUserId = Guid.NewGuid();

        public InferencesServiceTests()
        {
            _mockRepository = new Mock<IInferenceRepository>();
            _service = new InferencesService(_mockRepository.Object);
        }

        [Fact]
        public async Task GetById_WhenInferenceExists_ShouldReturnInference()
        {
            // Arrange
            var inferenceId = Guid.NewGuid();
            var inference = new Inference("test_field", "test_value", _testUserId);
            _mockRepository.Setup(r => r.GetByIdAsync(inferenceId))
                .ReturnsAsync(inference);

            // Act
            var result = await _service.GetByIdAsync(inferenceId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(inference.Id, result.Id);
            Assert.Equal(inference.Field, result.Field);
            Assert.Equal(inference.Value, result.Value);
        }

        [Fact]
        public async Task GetById_WhenInferenceDoesNotExist_ShouldReturnNull()
        {
            // Arrange
            var inferenceId = Guid.NewGuid();
            _mockRepository.Setup(r => r.GetByIdAsync(inferenceId))
                .ReturnsAsync((Inference?)null);

            // Act
            var result = await _service.GetByIdAsync(inferenceId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetAll_ShouldReturnAllInferences()
        {
            // Arrange
            var inferences = new List<Inference>
            {
                new Inference("field1", "value1", _testUserId),
                new Inference("field2", "value2", _testUserId)
            };
            _mockRepository.Setup(r => r.GetAllAsync())
                .ReturnsAsync(inferences);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task Create_ShouldCreateInference()
        {
            // Arrange
            var field = "test_field";
            var value = "test_value";

            _mockRepository.Setup(r => r.AddAsync(It.IsAny<Inference>()))
                .ReturnsAsync((Inference i) => i);

            // Act
            var result = await _service.CreateAsync(field, value, _testUserId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(field, result.Field);
            Assert.Equal(value, result.Value);
            Assert.Equal(_testUserId, result.UserId);
            _mockRepository.Verify(r => r.AddAsync(It.IsAny<Inference>()), Times.Once);
        }

        [Fact]
        public async Task Update_WhenInferenceExists_ShouldUpdateInference()
        {
            // Arrange
            var inferenceId = Guid.NewGuid();
            var inference = new Inference("test_field", "test_value", _testUserId);
            _mockRepository.Setup(r => r.GetByIdAndUserIdAsync(inferenceId, _testUserId))
                .ReturnsAsync(inference);

            // Act
            await _service.UpdateAsync(inferenceId, "updated_field", "updated_value", _testUserId);

            // Assert
            _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<Inference>()), Times.Once);
        }

        [Fact]
        public async Task Update_WhenInferenceDoesNotExist_ShouldThrowException()
        {
            // Arrange
            var inferenceId = Guid.NewGuid();
            _mockRepository.Setup(r => r.GetByIdAndUserIdAsync(inferenceId, _testUserId))
                .ReturnsAsync((Inference?)null);

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() =>
                _service.UpdateAsync(inferenceId, "updated_field", "updated_value", _testUserId));
        }

        [Fact]
        public async Task Delete_WhenInferenceExists_ShouldDeleteInference()
        {
            // Arrange
            var inferenceId = Guid.NewGuid();
            var inference = new Inference("test_field", "test_value", _testUserId);
            _mockRepository.Setup(r => r.GetByIdAndUserIdAsync(inferenceId, _testUserId))
                .ReturnsAsync(inference);

            // Act
            await _service.DeleteAsync(inferenceId, _testUserId);

            // Assert
            _mockRepository.Verify(r => r.DeleteAsync(inferenceId, _testUserId), Times.Once);
        }

        [Fact]
        public async Task Delete_WhenInferenceDoesNotExist_ShouldThrowException()
        {
            // Arrange
            var inferenceId = Guid.NewGuid();
            _mockRepository.Setup(r => r.GetByIdAsync(inferenceId))
                .ReturnsAsync((Inference?)null);

            // Act & Assert
            await Assert.ThrowsAsync<NotImplementedException>(() =>
                _service.DeleteAsync(inferenceId));
        }

        // Testes para os novos métodos com userId
        [Fact]
        public async Task GetByIdAndUserId_WhenInferenceExists_ShouldReturnInference()
        {
            // Arrange
            var inferenceId = Guid.NewGuid();
            var inference = new Inference("test_field", "test_value", _testUserId);
            _mockRepository.Setup(r => r.GetByIdAndUserIdAsync(inferenceId, _testUserId))
                .ReturnsAsync(inference);

            // Act
            var result = await _service.GetByIdAsync(inferenceId, _testUserId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(inference.Id, result.Id);
            Assert.Equal(inference.Field, result.Field);
        }

        [Fact]
        public async Task GetAllByUserId_ShouldReturnUserInferences()
        {
            // Arrange
            var inferences = new List<Inference>
            {
                new Inference("field1", "value1", _testUserId),
                new Inference("field2", "value2", _testUserId)
            };
            _mockRepository.Setup(r => r.GetAllByUserIdAsync(_testUserId))
                .ReturnsAsync(inferences);

            // Act
            var result = await _service.GetAllByUserIdAsync(_testUserId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task DeleteByUserId_WhenInferenceExists_ShouldDeleteInference()
        {
            // Arrange
            var inferenceId = Guid.NewGuid();
            var inference = new Inference("test_field", "test_value", _testUserId);
            _mockRepository.Setup(r => r.GetByIdAndUserIdAsync(inferenceId, _testUserId))
                .ReturnsAsync(inference);

            // Act
            await _service.DeleteAsync(inferenceId, _testUserId);

            // Assert
            _mockRepository.Verify(r => r.DeleteAsync(inferenceId, _testUserId), Times.Once);
        }
    }
}
