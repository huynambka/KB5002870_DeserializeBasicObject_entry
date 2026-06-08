using System.Collections.Generic;

namespace Microsoft.SharePoint.Diagnostics;

internal class SqlTraceFilter
{
	internal static List<SqlTraceFilter> None = InitEmptyFilters();

	public SqlTraceColumns ColumnId { get; set; }

	public int LogicalOperator { get; set; }

	public int ComparisonOperator { get; set; }

	public object Value { get; set; }

	private static List<SqlTraceFilter> InitEmptyFilters()
	{
		return new List<SqlTraceFilter>();
	}

	public SqlTraceFilter(SqlTraceColumns column, string comparisonOperator, object value)
	{
		ColumnId = column;
		ComparisonOperator = SqlTraceHelper.ParseComparisonOperator(comparisonOperator);
		Value = value;
		LogicalOperator = 0;
	}
}
