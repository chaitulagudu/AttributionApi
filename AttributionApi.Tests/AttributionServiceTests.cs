using AttributionApi.Models;
using AttributionApi.Services;
using AttributionApi.Agents;
using Xunit;

namespace AttributionApi.Tests
{
    public class AttributionServiceTests
    {
        private AttributionService CreateService()
        {
            var validator = new ValidationAgent();
            var reviewer = new ResiliencyReviewer();
            return new AttributionService(validator, reviewer);
        }

        [Fact]
        public void ValidScenario_ReturnsValid()
        {
            var service = CreateService();
            var request = new AttributionRequest
            {
                RequestId = "ATTR-2001",
                PortfolioId = "PF-2201",
                ValuationDate = DateTime.Parse("2026-06-14"),
                Currency = "USD",
                RequestedBy = "advisor02",
                Groups = new List<GroupInput>
                {
                    new GroupInput { GroupName = "Equity", WeightPct = 60m, ReturnPct = 1.5m },
                    new GroupInput { GroupName = "FixedIncome", WeightPct = 30m, ReturnPct = 0.4m },
                    new GroupInput { GroupName = "Cash", WeightPct = 10m, ReturnPct = null, FallbackReturnPct = 0.05m }
                }
            };

            var response = service.Calculate(request);

            Assert.Equal("VALID", response.Status);
            Assert.Equal(1.035m, response.TotalContributionPct);
            Assert.Contains(response.GroupContributions, g => g.PricingMode == "FALLBACK_USED");
        }

        [Fact]
        public void InvalidWeight_ReturnsInvalidInput()
        {
            var service = CreateService();
            var request = new AttributionRequest
            {
                RequestId = "ATTR-2002",
                PortfolioId = "PF-2202",
                ValuationDate = DateTime.UtcNow,
                Currency = "USD",
                RequestedBy = "advisor02",
                Groups = new List<GroupInput>
                {
                    new GroupInput { GroupName = "Equity", WeightPct = 50m, ReturnPct = 1.5m },
                    new GroupInput { GroupName = "FixedIncome", WeightPct = 30m, ReturnPct = 0.4m }
                }
            };

            var response = service.Calculate(request);

            Assert.Equal("INVALID_INPUT", response.Status);
            Assert.Contains("Total weight across groups", response.Warnings[0]);
        }

        [Fact]
        public void MissingGroupWithoutFallback_ReturnsDegraded()
        {
            var service = CreateService();
            var request = new AttributionRequest
            {
                RequestId = "ATTR-2003",
                PortfolioId = "PF-2203",
                ValuationDate = DateTime.UtcNow,
                Currency = "USD",
                RequestedBy = "advisor02",
                Groups = new List<GroupInput>
                {
                    new GroupInput { GroupName = "Equity", WeightPct = 60m, ReturnPct = 1.5m },
                    new GroupInput { GroupName = "FixedIncome", WeightPct = 40m, ReturnPct = null }
                }
            };

            var response = service.Calculate(request);

            Assert.Equal("DEGRADED", response.Status);
            Assert.True(response.Degraded);
        }

        [Fact]
        public void MultipleMissingGroups_ReturnsReviewRequired()
        {
            var service = CreateService();
            var request = new AttributionRequest
            {
                RequestId = "ATTR-2004",
                PortfolioId = "PF-2204",
                ValuationDate = DateTime.UtcNow,
                Currency = "USD",
                RequestedBy = "advisor02",
                Groups = new List<GroupInput>
                {
                    new GroupInput { GroupName = "Equity", WeightPct = 50m, ReturnPct = null },
                    new GroupInput { GroupName = "FixedIncome", WeightPct = 50m, ReturnPct = null }
                }
            };

            var response = service.Calculate(request);

            Assert.Equal("REVIEW_REQUIRED", response.Status);
        }

        [Fact]
        public void DuplicateRequestId_ReturnsIdempotentResponse()
        {
            var service = CreateService();
            var request = new AttributionRequest
            {
                RequestId = "ATTR-2005",
                PortfolioId = "PF-2205",
                ValuationDate = DateTime.UtcNow,
                Currency = "USD",
                RequestedBy = "advisor02",
                Groups = new List<GroupInput>
                {
                    new GroupInput { GroupName = "Equity", WeightPct = 100m, ReturnPct = 1.0m }
                }
            };

            var firstResponse = service.Calculate(request);
            var secondResponse = service.Calculate(request);

            Assert.Contains("Duplicate request ignored", secondResponse.Warnings);
        }

        [Fact]
        public void MissingCurrency_ReturnsInvalidInput()
        {
            var service = CreateService();
            var request = new AttributionRequest
            {
                RequestId = "ATTR-2006",
                PortfolioId = "PF-2206",
                ValuationDate = DateTime.UtcNow,
                Currency = null, // ❌ Missing currency
                RequestedBy = "advisor02",
                Groups = new List<GroupInput>
                {
                    new GroupInput { GroupName = "Equity", WeightPct = 50m, ReturnPct = 1.0m },
                    new GroupInput { GroupName = "FixedIncome", WeightPct = 50m, ReturnPct = 0.5m }
                }
            };

            var response = service.Calculate(request);

            Assert.Equal("INVALID_INPUT", response.Status);
            Assert.Contains("Currency is required.", response.Warnings);
        }
    }
}
