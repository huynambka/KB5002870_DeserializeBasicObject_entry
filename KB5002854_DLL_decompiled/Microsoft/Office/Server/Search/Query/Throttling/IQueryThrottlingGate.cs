using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal interface IQueryThrottlingGate
{
	ThrottlingGateType Type { get; }

	QueryThrottlingComponent ThrottlingComponent { get; }

	void Initialize();

	bool ShouldThrottleQuery(Guid tenantId, QueryThrottlingTier tier);

	void UpdateRules(List<IQueryThrottlingRule> newRule);

	void UpdateConfiguration();

	void UpdateThrottleDecisions();

	void SetEventParser(TraceEventParser eventParser);

	IQueryThrottlingAggregator GetAggregator();
}
