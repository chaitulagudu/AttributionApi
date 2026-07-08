namespace AttributionApi.Models
{
    public class GroupInput
    {
        public string GroupName { get; set; }
        public decimal WeightPct { get; set; }
        public decimal? ReturnPct { get; set; }
        public decimal? FallbackReturnPct { get; set; }
    }

    public class AttributionRequest
    {
        public string RequestId { get; set; }
        public string PortfolioId { get; set; }
        public DateTime ValuationDate { get; set; }
        public List<GroupInput> Groups { get; set; }
        public string Currency { get; set; }
        public string RequestedBy { get; set; }
    }
}
