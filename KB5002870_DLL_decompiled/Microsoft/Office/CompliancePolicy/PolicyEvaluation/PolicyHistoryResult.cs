using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class PolicyHistoryResult
{
	public string Name { get; private set; }

	public Type Type { get; private set; }

	public int SupplementalInfo { get; set; }

	public List<string> Results { get; private set; }

	public TimeSpan TimeSpent { get; set; }

	public string Error { get; private set; }

	public PolicyHistoryResult()
	{
		Type = typeof(object);
		SupplementalInfo = 0;
		Results = new List<string>(0);
		TimeSpent = default(TimeSpan);
		Error = string.Empty;
	}

	public PolicyHistoryResult(Type type, IEnumerable<string> results, int supplementalInfo, TimeSpan timeSpent, string name)
	{
		Type = type;
		Results = new List<string>(results);
		SupplementalInfo = supplementalInfo;
		TimeSpent = timeSpent;
		Error = string.Empty;
		Name = name ?? type.Name;
	}
}
