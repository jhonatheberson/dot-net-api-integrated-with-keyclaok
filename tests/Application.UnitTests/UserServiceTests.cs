using System;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Domain.Interfaces;
using Moq;
using Xunit;

namespace Application.UnitTests
{
    public class UserServiceTests
    {
        private readonly Mock<IUserRepository> _mockRepository;
        private readonly Mock<IKeycloakService> _mockKeycloakService;
        private readonly UserService _service;

        public UserServiceTests()
        {
            _mockRepository = new Mock<IUserRepository>();
            _mockKeycloakService = new Mock<IKeycloakService>();
            _service = new UserService(_mockRepository.Object, _mockKeycloakService.Object);
        }

        [Fact]
        public async Task GetById_WhenUserExists_ShouldReturnUser()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User("test-keycloak-id", "test@example.com", "Test User");
            _mockRepository.Setup(r => r.GetByIdAsync(userId))
                .ReturnsAsync(user);

            // Act
            var result = await _service.GetByIdAsync(userId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(user.Id, result.Id);
            Assert.Equal(user.KeycloakId, result.KeycloakId);
            Assert.Equal(user.Email, result.Email);
            Assert.Equal(user.Name, result.Name);
        }

        [Fact]
        public async Task GetById_WhenUserDoesNotExist_ShouldReturnNull()
        {
            // Arrange
            var userId = Guid.NewGuid();
            _mockRepository.Setup(r => r.GetByIdAsync(userId))
                .ReturnsAsync((User?)null);

            // Act
            var result = await _service.GetByIdAsync(userId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetByKeycloakId_WhenUserExists_ShouldReturnUser()
        {
            // Arrange
            var keycloakId = "test-keycloak-id";
            var user = new User(keycloakId, "test@example.com", "Test User");
            _mockRepository.Setup(r => r.GetByKeycloakIdAsync(keycloakId))
                .ReturnsAsync(user);

            // Act
            var result = await _service.GetByKeycloakIdAsync(keycloakId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(user.KeycloakId, result.KeycloakId);
            Assert.Equal(user.Email, result.Email);
            Assert.Equal(user.Name, result.Name);
        }

        [Fact]
        public async Task GetByKeycloakId_WhenUserDoesNotExist_ShouldReturnNull()
        {
            // Arrange
            var keycloakId = "test-keycloak-id";
            _mockRepository.Setup(r => r.GetByKeycloakIdAsync(keycloakId))
                .ReturnsAsync((User?)null);

            // Act
            var result = await _service.GetByKeycloakIdAsync(keycloakId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task Create_ShouldCreateUser()
        {
            // Arrange
            var keycloakId = "test-keycloak-id";
            var email = "test@example.com";
            var name = "Test User";

            _mockRepository.Setup(r => r.AddAsync(It.IsAny<User>()))
                .ReturnsAsync((User u) => u);

            // Act
            var result = await _service.CreateAsync(keycloakId, email, name);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(keycloakId, result.KeycloakId);
            Assert.Equal(email, result.Email);
            Assert.Equal(name, result.Name);
            _mockRepository.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Once);
        }

        [Fact]
        public async Task Update_WhenUserExists_ShouldUpdateUser()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User("test-keycloak-id", "test@example.com", "Test User");
            _mockRepository.Setup(r => r.GetByIdAsync(userId))
                .ReturnsAsync(user);

            var newEmail = "updated@example.com";
            var newName = "Updated User";

            // Act
            await _service.UpdateAsync(userId, newEmail, newName);

            // Assert
            _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<User>()), Times.Once);
        }

        [Fact]
        public async Task Update_WhenUserDoesNotExist_ShouldThrowException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            _mockRepository.Setup(r => r.GetByIdAsync(userId))
                .ReturnsAsync((User?)null);

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() =>
                _service.UpdateAsync(userId, "updated@example.com", "Updated User"));
        }

        [Fact]
        public async Task GetOrCreateFromKeycloak_WhenUserExists_ShouldReturnExistingUser()
        {
            // Arrange
            var keycloakId = "test-keycloak-id";
            var email = "test@example.com";
            var name = "Test User";
            var user = new User(keycloakId, email, name);

            _mockRepository.Setup(r => r.GetByKeycloakIdAsync(keycloakId))
                .ReturnsAsync(user);

            // Act
            var result = await _service.GetOrCreateFromKeycloakAsync(keycloakId, email, name);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(user.Id, result.Id);
            Assert.Equal(user.KeycloakId, result.KeycloakId);
            _mockRepository.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task GetOrCreateFromKeycloak_WhenUserDoesNotExist_ShouldCreateNewUser()
        {
            // Arrange
            var keycloakId = "test-keycloak-id";
            var email = "test@example.com";
            var name = "Test User";

            _mockRepository.Setup(r => r.GetByKeycloakIdAsync(keycloakId))
                .ReturnsAsync((User?)null);
            _mockRepository.Setup(r => r.AddAsync(It.IsAny<User>()))
                .ReturnsAsync((User u) => u);

            // Act
            var result = await _service.GetOrCreateFromKeycloakAsync(keycloakId, email, name);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(keycloakId, result.KeycloakId);
            Assert.Equal(email, result.Email);
            Assert.Equal(name, result.Name);
            _mockRepository.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Once);
        }

        [Fact]
        public async Task SyncFromKeycloak_WhenUserExists_ShouldUpdateUser()
        {
            // Arrange
            var keycloakId = "test-keycloak-id";
            var email = "test@example.com";
            var name = "Test User";
            var user = new User(keycloakId, "old@example.com", "Old Name");

            _mockRepository.Setup(r => r.GetByKeycloakIdAsync(keycloakId))
                .ReturnsAsync(user);

            // Act
            var result = await _service.SyncFromKeycloakAsync(keycloakId, email, name);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(email, result.Email);
            Assert.Equal(name, result.Name);
            _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<User>()), Times.Once);
        }

        [Fact]
        public async Task SyncFromKeycloak_WhenUserDoesNotExist_ShouldCreateNewUser()
        {
            // Arrange
            var keycloakId = "test-keycloak-id";
            var email = "test@example.com";
            var name = "Test User";

            _mockRepository.Setup(r => r.GetByKeycloakIdAsync(keycloakId))
                .ReturnsAsync((User?)null);
            _mockRepository.Setup(r => r.AddAsync(It.IsAny<User>()))
                .ReturnsAsync((User u) => u);

            // Act
            var result = await _service.SyncFromKeycloakAsync(keycloakId, email, name);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(keycloakId, result.KeycloakId);
            Assert.Equal(email, result.Email);
            Assert.Equal(name, result.Name);
            _mockRepository.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Once);
        }
    }
}
