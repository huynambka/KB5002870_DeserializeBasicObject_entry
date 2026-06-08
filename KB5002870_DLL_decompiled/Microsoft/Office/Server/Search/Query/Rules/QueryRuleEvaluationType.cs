using System;

namespace Microsoft.Office.Server.Search.Query.Rules;

[Flags]
internal enum QueryRuleEvaluationType
{
	None = 0,
	ContextCondition = 1,
	QueryCondition = 2
}
