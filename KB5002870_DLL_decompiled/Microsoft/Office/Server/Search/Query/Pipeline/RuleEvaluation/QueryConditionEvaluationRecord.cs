using System.Collections.Generic;
using Microsoft.Office.Server.Search.Query.Rules;

namespace Microsoft.Office.Server.Search.Query.Pipeline.RuleEvaluation;

internal sealed class QueryConditionEvaluationRecord
{
	public QueryCondition QueryCondition { get; set; }

	public QueryConditionConfidence Confidence { get; set; }

	public List<BoundVariable> BoundVariables { get; set; }
}
