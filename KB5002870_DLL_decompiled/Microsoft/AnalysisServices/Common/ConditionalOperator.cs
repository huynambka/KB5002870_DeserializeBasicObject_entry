using System;

namespace Microsoft.AnalysisServices.Common;

[Serializable]
public enum ConditionalOperator
{
	None,
	EqualTo,
	NotEqualTo,
	Before,
	BeforeOrEqual,
	After,
	AfterOrEqual,
	BeginWith,
	NotBeginWith,
	EndWith,
	NotEndWith,
	Contains,
	NotContains,
	GreaterThan,
	GreaterThanEqualTo,
	LesserThan,
	LesserThanEqualTo
}
