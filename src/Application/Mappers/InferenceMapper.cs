using Application.DTOs;
using Domain.Entities;

namespace Application.Mappers
{
    public static class InferenceMapper
    {
        public static InferenceDto ToDto(Inference inference)
        {
            return new InferenceDto
            {
                Id = inference.Id,
                Field = inference.Field,
                Value = inference.Value,
                UserId = inference.UserId ?? Guid.Empty,
                CreatedAt = inference.CreatedAt,
                UpdatedAt = inference.UpdatedAt
            };
        }

        public static IEnumerable<InferenceDto> ToDto(IEnumerable<Inference> inferences)
        {
            return inferences.Select(ToDto);
        }
    }
}