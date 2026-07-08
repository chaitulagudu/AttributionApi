using AttributionApi.Models;

namespace AttributionApi.Agents
{
    public class ValidationAgent
    {
        public List<string> Validate(AttributionRequest request)
        {
            var errors = new List<string>();
            var totalWeight = request.Groups.Sum(g => g.WeightPct);

            if (totalWeight < 99 || totalWeight > 101)
                errors.Add("Total weight across groups must be between 99% and 101%.");

            if (string.IsNullOrWhiteSpace(request.Currency))
                errors.Add("Currency is required.");

            return errors;
        }
    }
}
