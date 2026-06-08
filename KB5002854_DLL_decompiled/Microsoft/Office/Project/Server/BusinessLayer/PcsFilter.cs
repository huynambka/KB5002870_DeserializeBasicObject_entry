using System;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class PcsFilter
{
	public string BuildFilterString(ViewFilter viewFilter)
	{
		if (viewFilter == null)
		{
			throw new ArgumentNullException("viewFilter");
		}
		StringBuilder stringBuilder = new StringBuilder();
		BuildFilterOperatorString(viewFilter.filterOperator, stringBuilder);
		stringBuilder.Append("\t");
		return stringBuilder.ToString();
	}

	private void BuildLogicalOperatorString(FilterLogicalOperator logicalOperator, StringBuilder filterStr)
	{
		for (int i = 0; i < logicalOperator.operands.Count; i++)
		{
			if (i > 0)
			{
				filterStr.Append((logicalOperator.operatorType == FilterLogicalOperatorType.And) ? "25" : "26");
				filterStr.Append("\t");
			}
			BuildFilterOperatorString(logicalOperator.operands.ElementAt(i), filterStr);
		}
	}

	private void BuildFilterOperatorString(FilterOperator filterOperator, StringBuilder filterStr)
	{
		if (filterOperator == null)
		{
			throw new ArgumentNullException("filterOperator");
		}
		if (filterOperator is FilterLogicalOperator)
		{
			FilterLogicalOperator logicalOperator = filterOperator as FilterLogicalOperator;
			BuildLogicalOperatorString(logicalOperator, filterStr);
			return;
		}
		if (filterOperator is FilterFieldOperator)
		{
			FilterFieldOperator fieldOperator = filterOperator as FilterFieldOperator;
			BuildFieldOperatorString(fieldOperator, filterStr);
			return;
		}
		throw new Filter.InvalidFilterException(string.Format(CultureInfo.InvariantCulture, "Unknown operator type {0}", new object[1] { filterOperator.GetType().FullName }));
	}

	private void BuildFieldOperatorString(FilterFieldOperator fieldOperator, StringBuilder filterStr)
	{
		filterStr.Append("MSPJ").Append(fieldOperator.PID).Append("\t");
		filterStr.Append(fieldOperator.operatorType switch
		{
			FilterFieldOperatorType.Contain => "Contains", 
			FilterFieldOperatorType.Equal => "==", 
			FilterFieldOperatorType.GreaterThan => ">", 
			FilterFieldOperatorType.GreaterThanEqual => ">=", 
			FilterFieldOperatorType.LessThan => "<", 
			FilterFieldOperatorType.LessThanEqual => "<=", 
			FilterFieldOperatorType.Like => "Contains", 
			FilterFieldOperatorType.NotContain => "DoesntContain", 
			FilterFieldOperatorType.NotEqual => "!=", 
			FilterFieldOperatorType.NotLike => "Contains", 
			FilterFieldOperatorType.NotWithin => "NotBetween", 
			FilterFieldOperatorType.Within => "Between", 
			_ => throw new Filter.InvalidFilterException(string.Format(CultureInfo.InvariantCulture, "Unknown comparison operator {0}", new object[1] { fieldOperator.operatorType })), 
		}).Append("\t");
		filterStr.Append(string.Join(",", fieldOperator.operands));
		filterStr.Append("\t");
	}
}
