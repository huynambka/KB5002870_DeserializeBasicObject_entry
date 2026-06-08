using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal static class QueryThrottlingDefaults
{
	internal const int LatencyGoalInSeconds = 2;

	internal const int CpuThreshold = 98;

	internal const int LoadThreshold = 50;

	internal static Dictionary<QueryThrottlingTier, int> LatencyMultipliers = new Dictionary<QueryThrottlingTier, int>
	{
		{
			QueryThrottlingTier.Top,
			5
		},
		{
			QueryThrottlingTier.Middle,
			8
		},
		{
			QueryThrottlingTier.Bottom,
			13
		}
	};
}
