using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class PredicateEvaluationResult : PolicyHistoryResult
{
	public bool IsMatch { get; set; }

	public string PropertyName { get; set; }

	public PredicateEvaluationResult()
	{
		IsMatch = false;
	}

	public PredicateEvaluationResult(Type predicateType, bool isMatch, IEnumerable<string> matchingValues, int supplementalInfo, TimeSpan timeSpent)
		: base(predicateType, matchingValues, supplementalInfo, timeSpent, null)
	{
		IsMatch = isMatch;
		PropertyName = string.Empty;
	}

	public PredicateEvaluationResult(Type predicateType, bool isMatch, IEnumerable<string> matchingValues, int supplementalInfo, TimeSpan timeSpent, string propertyName)
		: base(predicateType, matchingValues, supplementalInfo, timeSpent, null)
	{
		IsMatch = isMatch;
		PropertyName = propertyName;
	}
}
