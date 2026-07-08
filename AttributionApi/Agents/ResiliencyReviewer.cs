using AttributionApi.Models;

namespace AttributionApi.Agents
{
    public class ResiliencyReviewer
    {
        public (string status, bool degraded, List<string> warnings) Review(List<GroupContribution> contributions, List<GroupInput> groups)
        {
            var warnings = new List<string>();
            bool degraded = false;
            int missingGroups = 0;

            foreach (var g in groups)
            {
                if (g.ReturnPct == null && g.FallbackReturnPct != null)
                    warnings.Add($"Fallback pricing used for {g.GroupName}");
                else if (g.ReturnPct == null && g.FallbackReturnPct == null)
                {
                    degraded = true;
                    missingGroups++;
                    warnings.Add($"Missing return for {g.GroupName}");
                }
            }

            if (missingGroups > 1)
                return ("REVIEW_REQUIRED", degraded, warnings);
            if (degraded)
                return ("DEGRADED", degraded, warnings);

            return ("VALID", false, warnings);
        }
    }
}
