using System;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal class QueryThrottlingTrendCondition : QueryThrottlingCondition<QueryThrottlingInputTrendKey>
{
	internal QueryThrottlingTrendCondition(long threshold)
		: base(new QueryThrottlingInputTrendKey(), threshold)
	{
	}

	internal QueryThrottlingTrendCondition(Guid tenantId, long threshold)
		: base(new QueryThrottlingInputTrendKey(tenantId), threshold)
	{
	}

	internal QueryThrottlingTrendCondition(QueryThrottlingTier tier, long threshold)
		: base(new QueryThrottlingInputTrendKey(tier), threshold)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	internal QueryThrottlingTrendCondition(Guid tenantId, QueryThrottlingTier tier, long threshold)
		: base(new QueryThrottlingInputTrendKey(tenantId, tier), threshold)
	{
	}//IL_0002: Unknown result type (might be due to invalid IL or missing references)

}
