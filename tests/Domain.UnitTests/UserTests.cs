using System;
using Xunit;
using Domain.Entities;
using Domain.Exceptions;

namespace Domain.UnitTests
{
    public class UserTests
    {
        [Fact]
        public void Create_WithValidData_ShouldCreateUser()
        {
            // Arrange
            var keycloakId = "test-keycloak-id";
            var email = "test@example.com";
            var name = "Test User";

            // Act
            var user = new User(keycloakId, email, name);

            // Assert
            Assert.Equal(keycloakId, user.KeycloakId);
            Assert.Equal(email, user.Email);
            Assert.Equal(name, user.Name);
            Assert.NotEqual(Guid.Empty, user.Id);
            Assert.NotEqual(default, user.CreatedAt);
            Assert.Null(user.UpdatedAt);
        }

        [Fact]
        public void Create_WithEmptyKeycloakId_ShouldThrowException()
        {
            // Arrange
            var keycloakId = "";
            var email = "test@example.com";
            var name = "Test User";

            // Act & Assert
            Assert.Throws<DomainException>(() => new User(keycloakId, email, name));
        }

        [Fact]
        public void Create_WithEmptyEmail_ShouldThrowException()
        {
            // Arrange
            var keycloakId = "test-keycloak-id";
            var email = "";
            var name = "Test User";

            // Act & Assert
            Assert.Throws<DomainException>(() => new User(keycloakId, email, name));
        }

        [Fact]
        public void Create_WithEmptyName_ShouldThrowException()
        {
            // Arrange
            var keycloakId = "test-keycloak-id";
            var email = "test@example.com";
            var name = "";

            // Act & Assert
            Assert.Throws<DomainException>(() => new User(keycloakId, email, name));
        }

        [Fact]
        public void UpdateDetails_WithValidData_ShouldUpdateUser()
        {
            // Arrange
            var user = new User("test-keycloak-id", "test@example.com", "Test User");
            var newEmail = "updated@example.com";
            var newName = "Updated User";

            // Act
            user.UpdateDetails(newEmail, newName);

            // Assert
            Assert.Equal(newEmail, user.Email);
            Assert.Equal(newName, user.Name);
            Assert.NotEqual(default, user.UpdatedAt);
        }

        [Fact]
        public void UpdateDetails_WithEmptyEmail_ShouldThrowException()
        {
            // Arrange
            var user = new User("test-keycloak-id", "test@example.com", "Test User");
            var newEmail = "";
            var newName = "Updated User";

            // Act & Assert
            Assert.Throws<DomainException>(() => user.UpdateDetails(newEmail, newName));
        }

        [Fact]
        public void UpdateDetails_WithEmptyName_ShouldThrowException()
        {
            // Arrange
            var user = new User("test-keycloak-id", "test@example.com", "Test User");
            var newEmail = "updated@example.com";
            var newName = "";

            // Act & Assert
            Assert.Throws<DomainException>(() => user.UpdateDetails(newEmail, newName));
        }

        [Fact]
        public void AddProduct_WithValidProduct_ShouldAddToCollection()
        {
            // Arrange
            var user = new User("test-keycloak-id", "test@example.com", "Test User");
            var product = new Product("Test Product", "Description", "https://example.com/logo.png", "api-key", "assistant-id", "realm-id", user.Id);

            // Act
            user.AddProduct(product);

            // Assert
            Assert.Single(user.Products);
            Assert.Contains(product, user.Products);
        }

        [Fact]
        public void AddProduct_WithNullProduct_ShouldThrowException()
        {
            // Arrange
            var user = new User("test-keycloak-id", "test@example.com", "Test User");

            // Act & Assert
            Assert.Throws<DomainException>(() => user.AddProduct(null!));
        }

        [Fact]
        public void AddInference_WithValidInference_ShouldAddToCollection()
        {
            // Arrange
            var user = new User("test-keycloak-id", "test@example.com", "Test User");
            var inference = new Inference("field", "value", user.Id);

            // Act
            user.AddInference(inference);

            // Assert
            Assert.Single(user.Inferences);
            Assert.Contains(inference, user.Inferences);
        }

        [Fact]
        public void AddInference_WithNullInference_ShouldThrowException()
        {
            // Arrange
            var user = new User("test-keycloak-id", "test@example.com", "Test User");

            // Act & Assert
            Assert.Throws<DomainException>(() => user.AddInference(null!));
        }
    }
}
