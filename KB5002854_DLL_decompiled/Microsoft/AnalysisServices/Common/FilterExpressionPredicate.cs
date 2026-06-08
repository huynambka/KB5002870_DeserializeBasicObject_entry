using System;

namespace Microsoft.AnalysisServices.Common;

[Serializable]
public class FilterExpressionPredicate
{
	private ConditionalOperator conditionalOperator;

	private object conditionValue;

	public ConditionalOperator Operator
	{
		get
		{
			return conditionalOperator;
		}
		set
		{
			conditionalOperator = value;
		}
	}

	public object Value
	{
		get
		{
			return conditionValue;
		}
		set
		{
			conditionValue = value;
		}
	}

	public FilterExpressionPredicate()
	{
	}

	public FilterExpressionPredicate(ConditionalOperator op)
	{
		conditionalOperator = op;
	}

	public FilterExpressionPredicate(ConditionalOperator op, object value)
	{
		conditionalOperator = op;
		conditionValue = value;
	}
}
