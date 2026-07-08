namespace AttributionApi
{
    public class Promts
    {
    }
}

Prompt: 1 for Request Model.

Create a C# model class called AttributionRequest
It should include RequestId, PortfolioId, ValuationDate, Currency, RequestedBy,
and a list of GroupInput objects with GroupName, WeightPct, ReturnPct, FallbackReturnPct.

// Prompt: 2 for Response Model

Generate a C# model class AttributionResponse
Include RequestId, PortfolioId, ValuationDate, TotalContributionPct, a list of GroupContribution objects (GroupName, ContributionPct, PricingMode),
plus Status, Degraded, Warnings, and ProcessedAt.

Prompt: 3 for Validation Agent
Write a ValidationAgent class that checks AttributionRequest.
Rules: total weight across groups must be between 99 and 101, and Currency must not be null or empty.
Return a list of error messages if validation fails.

Prompt: 4 for Resiliency Reviewer
Implement a ResiliencyReviewer class.It should inspect group contributions and decide status:
VALID if all groups have returns, DEGRADED if one group is missing without fallback,
REVIEW_REQUIRED if multiple groups are missing,
and add warnings if fallback pricing is used.

Prompt: 5 for Attribution Service

Build an AttributionService class with a Calculate method.
It should validate the request, compute group contributions,
sum TotalContributionPct, apply resiliency rules,
handle idempotency by ignoring duplicate RequestIds,
and return an AttributionResponse.





