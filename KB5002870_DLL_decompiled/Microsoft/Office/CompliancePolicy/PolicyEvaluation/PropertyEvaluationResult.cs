using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class PropertyEvaluationResult : PolicyHistoryResult
{
	public PropertyEvaluationResult(Type type, List<string> evaluationResult, TimeSpan timeSpent, string propertyId)
		: base(type, evaluationResult, 0, timeSpent, propertyId)
	{
	}
}
