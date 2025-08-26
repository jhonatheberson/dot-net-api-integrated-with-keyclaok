using System;
using Domain.Exceptions;

namespace Domain.Entities
{
    public class Inference : BaseEntity
    {
        public new Guid Id { get; private set; }
        public string Field { get; private set; }
        public string Value { get; private set; }
        public Guid? UserId { get; private set; }
        public new DateTime CreatedAt { get; private set; }
        public new DateTime? UpdatedAt { get; private set; }

        // Navigation property
        public virtual User? User { get; private set; }

        // Constructor for EF Core
        private Inference()
        {
            Field = string.Empty;
            Value = string.Empty;
        }

        public Inference(string field, string value, Guid userId)
        {
            if (string.IsNullOrWhiteSpace(field))
                throw new DomainException("Field cannot be empty");

            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("Value cannot be empty");

            if (userId == Guid.Empty)
                throw new DomainException("User ID cannot be empty");

            Id = Guid.NewGuid();
            Field = field;
            Value = value;
            UserId = userId;
            CreatedAt = DateTime.UtcNow;
        }

        public void UpdateDetails(string field, string value)
        {
            if (string.IsNullOrWhiteSpace(field))
                throw new DomainException("Field cannot be empty");

            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("Value cannot be empty");

            Field = field;
            Value = value;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}