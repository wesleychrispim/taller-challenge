using System.Text.Json.Serialization;

namespace TestSummaryApp.Models
{
    public class TestResult
    {
        [JsonPropertyName("runId")]
        public string? RunId { get; set; }

        [JsonPropertyName("testName")]
        public string? TestName { get; set; }

        [JsonPropertyName("status")]
        public string? Status { get; set; }

        [JsonPropertyName("durationMs")]
        public int? DurationMs { get; set; }

    }
}