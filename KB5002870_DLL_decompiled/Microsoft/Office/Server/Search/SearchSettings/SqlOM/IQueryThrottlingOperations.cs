using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Query.Throttling;

namespace Microsoft.Office.Server.Search.SearchSettings.SqlOM;

internal interface IQueryThrottlingOperations : IDisposable
{
	int GetQueryThrottlingLatencyGoal(Guid? tenant);

	int GetQueryThrottlingLatencyMultiplier(QueryThrottlingTier tier, Guid? tenant);

	int GetCPUQueryThrottlingThreshold();

	int GetLoadBasedQueryThrottlingThreshold();

	List<Guid> GetQueryThrottlingLatencyOverridenTenants();

	void SetQueryThrottlingLatencyGoal(int goal, Guid? tenant);

	void SetQueryThrottlingLatencyMultiplier(QueryThrottlingTier tier, int multiplier, Guid? tenant);

	void SetCPUQueryThrottlingThreshold(int threshold);

	void SetLoadBasedQueryThrottlingThreshold(int threshold);

	void ResetQueryThrottlingLatencyGoal(Guid tenant);

	void ResetQueryThrottlingLatencyMultipliers(Guid tenant);

	void AddExclusionRule(string property, string value);

	void AddExclusionRule(string property, string exclusionOperator, string value);

	void AddExclusionRule(string[] properties, string[] exclusionOperators, string[] values);

	void RemoveExclusionRule(string property, string value, bool partialMatch = false);

	void RemoveExclusionRule(string property, string exclusionOperator, string value, bool partialMatch = false);

	void RemoveExclusionRule(string[] properties, string[] exclusionOperators, string[] values, bool partialMatch = false);

	IEnumerable<string> GetQueryExclusionRules();
}
