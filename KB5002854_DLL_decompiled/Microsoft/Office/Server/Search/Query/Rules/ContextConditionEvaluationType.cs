using System;

namespace Microsoft.Office.Server.Search.Query.Rules;

[Flags]
internal enum ContextConditionEvaluationType
{
	None = 0,
	Generic = 1,
	Source = 2,
	Category = 4,
	UserSegment = 8
}
