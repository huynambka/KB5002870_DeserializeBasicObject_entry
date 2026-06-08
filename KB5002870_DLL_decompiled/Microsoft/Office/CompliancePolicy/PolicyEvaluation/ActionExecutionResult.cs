using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class ActionExecutionResult : PolicyHistoryResult
{
	public bool IsExecute { get; set; }

	public ActionExecutionResult()
	{
		IsExecute = true;
	}

	public ActionExecutionResult(Type actionType, bool isExecute, IEnumerable<string> matchingValues, int supplementalInfo, TimeSpan timeSpent, string name)
		: base(actionType, matchingValues, supplementalInfo, timeSpent, name)
	{
		IsExecute = isExecute;
	}
}
