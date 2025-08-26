using System;

namespace Application.DTOs
{
    public class InferenceDto
    {
        public Guid Id { get; set; }
        public required string Field { get; set; }
        public required string Value { get; set; }
        public Guid UserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}