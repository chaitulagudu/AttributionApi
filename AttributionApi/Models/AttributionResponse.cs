namespace AttributionApi.Models
{
    public class GroupContribution
    {
        public string GroupName { get; set; }
        public decimal ContributionPct { get; set; }
        public string PricingMode { get; set; }
    }

    public class AttributionResponse
    {
        public string RequestId { get; set; }
        public string PortfolioId { get; set; }
        public DateTime ValuationDate { get; set; }
        public decimal? TotalContributionPct { get; set; }
        public List<GroupContribution> GroupContributions { get; set; } = new();
        public string Status { get; set; }
        public bool Degraded { get; set; }
        public List<string> Warnings { get; set; } = new();
        public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
    }

    public enum StatusDecision
    {
        VALID,
        REVIEW_REQUIRED,
        INVALID_INPUT,
        DEGRADED
    }
}
