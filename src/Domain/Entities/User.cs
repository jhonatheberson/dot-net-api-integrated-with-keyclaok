using System;
using Domain.Exceptions;

namespace Domain.Entities
{
    public class User : BaseEntity
    {
        public new Guid Id { get; private set; }
        public string KeycloakId { get; private set; }
        public string Email { get; private set; }
        public string Name { get; private set; }
        public new DateTime CreatedAt { get; private set; }
        public new DateTime? UpdatedAt { get; private set; }

        // Navigation properties
        public virtual ICollection<Product> Products { get; private set; } = new List<Product>();
        public virtual ICollection<Inference> Inferences { get; private set; } = new List<Inference>();

        // Constructor for EF Core
        private User()
        {
            KeycloakId = string.Empty;
            Email = string.Empty;
            Name = string.Empty;
        }

        public User(string keycloakId, string email, string name)
        {
            if (string.IsNullOrWhiteSpace(keycloakId))
                throw new DomainException("Keycloak ID cannot be empty");

            if (string.IsNullOrWhiteSpace(email))
                throw new DomainException("Email cannot be empty");

            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Name cannot be empty");

            Id = Guid.NewGuid();
            KeycloakId = keycloakId;
            Email = email;
            Name = name;
            CreatedAt = DateTime.UtcNow;
        }

        public void UpdateDetails(string email, string name)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new DomainException("Email cannot be empty");

            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Name cannot be empty");

            Email = email;
            Name = name;
            UpdatedAt = DateTime.UtcNow;
        }

        public void AddProduct(Product product)
        {
            if (product == null)
                throw new DomainException("Product cannot be null");

            Products.Add(product);
        }

        public void AddInference(Inference inference)
        {
            if (inference == null)
                throw new DomainException("Inference cannot be null");

            Inferences.Add(inference);
        }
    }
}
