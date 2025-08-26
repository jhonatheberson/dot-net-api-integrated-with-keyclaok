namespace API.Requests.Inferences
{
    public class CreateInferenceRequest
    {
        public required string Field { get; set; }
        public required string Value { get; set; }
    }
}