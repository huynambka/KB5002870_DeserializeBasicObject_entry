using System;
using System.Globalization;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class ColumnFilter : IDisposable
{
	private IDataModelingColumn column;

	private FilterExpression filterExpression;

	private SelectionFilter selectionFilter;

	private CommandParameters commandParameters;

	public IDataModelingColumn Column => column;

	public FilterExpression FilterExpression
	{
		get
		{
			return filterExpression;
		}
		set
		{
			filterExpression = value;
			selectionFilter = null;
		}
	}

	public SelectionFilter SelectionFilter
	{
		get
		{
			return selectionFilter;
		}
		set
		{
			selectionFilter = value;
			filterExpression = selectionFilter.GetFilterExpression();
		}
	}

	public CommandParameters CommandParameters => commandParameters;

	public ColumnFilter(IDataModelingColumn column, FilterExpression expression, CommandParameters parameters)
	{
		if (column == null)
		{
			throw new ArgumentNullException("column");
		}
		if (expression == null)
		{
			throw new ArgumentNullException("expression");
		}
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		this.column = column;
		filterExpression = expression;
		commandParameters = parameters;
	}

	public ColumnFilter(IDataModelingColumn column, SelectionFilter selectionFilter, CommandParameters parameters)
	{
		if (column == null)
		{
			throw new ArgumentNullException("column");
		}
		if (selectionFilter == null)
		{
			throw new ArgumentNullException("selectionFilter");
		}
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		this.column = column;
		SelectionFilter = selectionFilter;
		commandParameters = parameters;
	}

	public static FilterExpression CreateFilterExpression(LogicalOperator logicOp, ConditionalOperator op1, ConditionalOperator op2, object Value1, object Value2)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		FilterExpression result = null;
		if ((int)op1 == 0 && (int)op2 == 0)
		{
			result = null;
		}
		else if ((int)op1 != 0 && (int)op2 == 0)
		{
			result = new ConditionalExpression(op1, Value1);
		}
		else if ((int)op1 != 0 && (int)op2 != 0)
		{
			ConditionalExpression expression = new ConditionalExpression(op1, Value1);
			ConditionalExpression expression2 = new ConditionalExpression(op2, Value2);
			result = new LogicalExpression(logicOp, expression, expression2);
		}
		return result;
	}

	internal string GetMDXClause()
	{
		DataModelingColumn dataModelingColumn = column as DataModelingColumn;
		DataModelingTable table = dataModelingColumn.Table;
		string name = column.Name;
		string name2 = table.Name;
		string text = string.Format(CultureInfo.InvariantCulture, "[{0}].[{1}].[{1}].Members", name2, name);
		return string.Format(CultureInfo.InvariantCulture, "Filter({0}, {1})", text, FilterExpression.GetMDXClause(column));
	}

	internal string GetSQLClause(out CommandParameters parameters)
	{
		parameters = commandParameters;
		return FilterExpression.GetSQLClause(column, commandParameters);
	}

	internal string GetDAXClause()
	{
		return filterExpression.GetDAXClause(column);
	}

	public bool IsCompatibleWithColumnDataType()
	{
		if (column == null)
		{
			return true;
		}
		if (commandParameters != null && !commandParameters.IsCompatibleWithDataType(column.DataType))
		{
			return false;
		}
		if (selectionFilter != null && !selectionFilter.IsCompatibleWithDataType(column.DataType))
		{
			return false;
		}
		if (filterExpression != null && !filterExpression.IsCompatibleWithDataType(column.DataType))
		{
			return false;
		}
		return true;
	}

	public void Dispose()
	{
		column = null;
		filterExpression = null;
	}
}
