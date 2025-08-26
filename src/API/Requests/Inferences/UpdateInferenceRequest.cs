namespace API.Requests.Inferences
{
    public class UpdateInferenceRequest
    {
        public required string Field { get; set; }
        public required string Value { get; set; }
    }
}