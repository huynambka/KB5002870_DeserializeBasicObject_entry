using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Administration;

internal class QueryRuleDebuggabilityData
{
	public Guid? MatchingCondition { get; set; }

	public List<string> BoundVariables { get; set; }

	public Dictionary<Guid, string> ActionQueries { get; set; }

	public Dictionary<Guid, string> ActionTooltips { get; set; }

	public Dictionary<Guid, string> BlockTitles { get; set; }

	public bool ShouldDisableChangeQueryAction { get; set; }

	public QueryRuleDebuggabilityData()
	{
		BoundVariables = new List<string>();
	}
}
