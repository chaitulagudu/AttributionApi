namespace AttributionApi
{
    public class Readme
    {
    }
}

Features:
Attribution calculation: Computes contribution percentages for portfolio groups.

Fallback handling: Uses fallback returns when primary returns are missing.

Resiliency rules: Marks responses as VALID, DEGRADED, REVIEW_REQUIRED, or INVALID_INPUT.

Idempotency: Ignores duplicate requests by RequestId.

Validation: Ensures group weights sum to ~100% and currency is provided.

Swagger UI: Interactive API documentation

AttributionApi/
 ├── Controllers/
 │    └── AttributionController.cs
 ├── Services/
 │    └── AttributionService.cs
 ├── Agents/
 │    ├── ValidationAgent.cs
 │    └── ResiliencyReviewer.cs
 ├── Models/
 │    ├── AttributionRequest.cs
 │    ├── AttributionResponse.cs
 │    └── StatusDecision.cs
 ├── Tests/
 │    └── AttributionServiceTests.cs
 └── Program.cs


