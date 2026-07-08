using AttributionApi.Models;
using AttributionApi.Agents;

namespace AttributionApi.Services
{
    public class AttributionService
    {
        private readonly ValidationAgent _validator;
        private readonly ResiliencyReviewer _reviewer;
        private static readonly HashSet<string> _processedRequests = new();

        public AttributionService(ValidationAgent validator, ResiliencyReviewer reviewer)
        {
            _validator = validator;
            _reviewer = reviewer;
        }

        public AttributionResponse Calculate(AttributionRequest request)
        {
            var response = new AttributionResponse
            {
                RequestId = request.RequestId,
                PortfolioId = request.PortfolioId,
                ValuationDate = request.ValuationDate,
                ProcessedAt = DateTime.UtcNow
            };

            // Idempotency check
            if (_processedRequests.Contains(request.RequestId))
            {
                response.Status = StatusDecision.VALID.ToString();
                response.Warnings.Add("Duplicate request ignored due to idempotency.");
                return response;
            }
            _processedRequests.Add(request.RequestId);

            // Validation
            var errors = _validator.Validate(request);
            if (errors.Any())
            {
                response.Status = StatusDecision.INVALID_INPUT.ToString();
                response.Warnings.AddRange(errors);
                return response;
            }

            decimal totalContribution = 0;

            foreach (var g in request.Groups)
            {
                decimal? usedReturn = g.ReturnPct ?? g.FallbackReturnPct;

                if (usedReturn != null)
                {
                    var contribution = g.WeightPct * usedReturn.Value / 100;
                    response.GroupContributions.Add(new GroupContribution
                    {
                        GroupName = g.GroupName,
                        ContributionPct = Math.Round(contribution, 3),
                        PricingMode = g.ReturnPct != null ? "PRIMARY" : "FALLBACK_USED"
                    });

                    totalContribution += contribution;
                }
                else
                {
                    // No return and no fallback → group missing
                    response.GroupContributions.Add(new GroupContribution
                    {
                        GroupName = g.GroupName,
                        ContributionPct = 0,
                        PricingMode = "MISSING"
                    });
                }
            }

            response.TotalContributionPct = Math.Round(totalContribution, 3);

            // Apply resiliency rules
            var (status, degraded, warnings) = _reviewer.Review(response.GroupContributions, request.Groups);
            response.Status = status;
            response.Degraded = degraded;
            response.Warnings.AddRange(warnings);

            return response;
        }
    }
}
