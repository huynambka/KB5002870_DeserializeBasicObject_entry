using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.AnalysisServices.Common;

[Serializable]
public class FilterExpressionClause
{
	private LogicalOperator logicalOperator;

	private List<FilterExpressionPredicate> predicateList;

	public LogicalOperator Operator
	{
		get
		{
			return logicalOperator;
		}
		set
		{
			logicalOperator = value;
		}
	}

	public ReadOnlyCollection<FilterExpressionPredicate> Predicates => new ReadOnlyCollection<FilterExpressionPredicate>(predicateList);

	public bool IsBetween
	{
		get
		{
			if (Predicates.Count == 2 && ((predicateList[0].Operator == ConditionalOperator.GreaterThanEqualTo && predicateList[1].Operator == ConditionalOperator.LesserThanEqualTo) || (predicateList[0].Operator == ConditionalOperator.AfterOrEqual && predicateList[1].Operator == ConditionalOperator.BeforeOrEqual)))
			{
				return true;
			}
			return false;
		}
	}

	public FilterExpressionClause()
	{
		logicalOperator = LogicalOperator.None;
		predicateList = new List<FilterExpressionPredicate>();
	}

	public FilterExpressionClause(LogicalOperator logicalOperator, FilterExpressionPredicate predicate)
	{
		this.logicalOperator = logicalOperator;
		predicateList = new List<FilterExpressionPredicate>();
		predicateList.Add(predicate);
	}

	public FilterExpressionClause(LogicalOperator logicalOperator, FilterExpressionPredicate predicate1, FilterExpressionPredicate predicate2)
	{
		this.logicalOperator = logicalOperator;
		predicateList = new List<FilterExpressionPredicate>();
		predicateList.Add(predicate1);
		predicateList.Add(predicate2);
	}

	public void Clear()
	{
		predicateList = new List<FilterExpressionPredicate>();
	}

	public void AddPredicate(FilterExpressionPredicate predicate)
	{
		predicateList.Add(predicate);
	}
}
